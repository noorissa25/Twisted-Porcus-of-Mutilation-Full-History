using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose, same as the monster scripts
    using MagiciansForHire.Combat;

    // Lets the player know they actually hit an enemy. Runs on EVERY hit:
    //   - Flash: the enemy's body flashes red for a split second
    //   - Splat: a small burst of blood (or goo) comes out where the bullet landed
    //   - Hurt sound: a grunt or squeal, so you can hear the hit too
    //   - Jolt: the upper body gets knocked back a little in the direction of the shot
    //
    // The jolt is separate from the monster's flinch (MonsterAI's Hurt state).
    // The flinch stops the monster for a moment and doesn't happen on every hit (the boss never flinches).
    // The jolt is just a quick twist of one bone on top of whatever animation is playing,
    // so the enemy keeps walking and attacking. That way even the boss reacts to every shot
    // without becoming easier to beat.
    //
    // Works on any enemy with a Health component (pigs, long neck pig, boss).

    [RequireComponent(typeof(Health))]
    public class EnemyHitFeedback : MonoBehaviour
    {
        [Header("Flash")]
        [Tooltip("Color the body flashes when hit. Values above 1 make it glow brighter.")]
        [SerializeField, ColorUsage(false, true)] private Color flashColor = new Color(2.5f, 0.3f, 0.3f);
        [Tooltip("How long the flash takes to fade back to normal (seconds).")]
        [SerializeField, Min(0.01f)] private float flashDuration = 0.15f;

        [Header("Splat")]
        [Tooltip("Effect spawned where the bullet hits (ParasiteSplat for blood, GoopSplat for goo). Optional.")]
        [SerializeField] private GameObject splatPrefab;
        [Tooltip("Seconds before the splat gets cleaned up.")]
        [SerializeField, Min(0.1f)] private float splatLifetime = 2f;
        [Tooltip("The shotgun fires several pellets at once. This caps how many splats one shot can make.")]
        [SerializeField, Min(1)] private int maxSplatsPerShot = 3;

        [Header("Hurt Sound")]
        [Tooltip("One of these plays (at random) on each hit. Leave empty for no sound.")]
        [SerializeField] private AudioClip[] hurtSounds;
        [SerializeField, Range(0f, 1f)] private float hurtVolume = 0.8f;
        [Tooltip("Random pitch range. Lower = deeper (good for the boss).")]
        [SerializeField] private Vector2 pitchRange = new Vector2(0.9f, 1.1f);
        [Tooltip("Stops the sound from stacking when a lot of pellets hit at once.")]
        [SerializeField, Min(0f)] private float minTimeBetweenSounds = 0.3f;

        [Header("Jolt")]
        [Tooltip("The bone that gets knocked back (usually the upper spine). Leave empty to find it automatically.")]
        [SerializeField] private Transform joltBone;
        [Tooltip("Or type the bone's exact name here instead (handy when the bone is inside the model). Used when Jolt Bone is empty.")]
        [SerializeField] private string joltBoneName;
        [Tooltip("How far the upper body tips back on a hit (degrees). 0 = no jolt.")]
        [SerializeField, Range(0f, 45f)] private float joltAngle = 12f;
        [Tooltip("How long the jolt takes to settle back (seconds).")]
        [SerializeField, Min(0.01f)] private float joltDuration = 0.25f;

        // The two names the main color can have. URP Lit uses _BaseColor, older shaders use _Color.
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        // Glow color. Only used on materials that already glow (like the boss's armour),
        // because it's what makes the flash easy to see in the dark rooms.
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private Health health;
        private Renderer[] bodyRenderers;
        private MaterialPropertyBlock propertyBlock;
        private AudioSource hitAudio;

        // Counting down to 0 while the flash / jolt are playing
        private float flashTimer;
        private float joltTimer;

        // Which way the jolt tips the body (world space)
        private Vector3 joltAxis;

        // Other scripts can make the body glow too:
        //   Resting glow: stays on (like the boss's red glow once he's enraged)
        //   Highlight: a temporary glow that fades in and out (like the boss's attack warning)
        // They all go through here so the hit flash doesn't wipe them out, or the other way around.
        private bool hasRestingGlow;
        private Color restingGlow;
        private Color highlightColor;
        private float highlightStrength;

        // True while the body has colors set by this script that need clearing
        private bool lookChanged;

        private float lastSoundTime = float.NegativeInfinity;

        // Splats made this frame (all pellets of one shotgun shot land on the same frame)
        private int splatsThisFrame;
        private int splatFrame = -1;

        private void Awake()
        {
            health = GetComponent<Health>();
            propertyBlock = new MaterialPropertyBlock();

            // Only the visible body, not particle effects like the goop splat
            bodyRenderers = GetBodyRenderers();

            if (joltBone == null)
            {
                joltBone = FindJoltBone();
            }

            hitAudio = CreateHitAudioSource();
        }

        private void OnEnable()
        {
            health.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            health.Damaged -= OnDamaged;

            // Don't leave the enemy stuck red if it gets turned off mid flash
            flashTimer = 0f;
            highlightStrength = 0f;
            ClearFlash();
            lookChanged = hasRestingGlow; // put the resting glow back when it's turned on again
        }

        // The bone the jolt moves. BossFightCues uses it for the roar too.
        public Transform JoltBone
        {
            get
            {
                return joltBone;
            }
        }

        // Keeps the glowing parts this color until changed again
        public void SetRestingGlow(Color color)
        {
            hasRestingGlow = true;
            restingGlow = color;
            lookChanged = true;
        }

        // A temporary glow on top. Strength 0 = off, 1 = fully this color.
        // Call it every frame while it's changing.
        public void SetHighlight(Color color, float strength)
        {
            highlightColor = color;
            highlightStrength = Mathf.Clamp01(strength);
            lookChanged = true;
        }

        // Tells PigMonsterAudio that the hurt sounds are handled here, so it doesn't play them twice
        public bool PlaysHurtSounds
        {
            get
            {
                return hurtSounds != null && hurtSounds.Length > 0;
            }
        }

        private void OnDamaged(DamageInfo damage)
        {
            flashTimer = flashDuration;
            SpawnSplat(damage);

            // The killing hit gets the death sound and death animation instead
            if (health.IsDead)
            {
                return;
            }

            PlayHurtSound();
            StartJolt(damage);
        }

        private void Update()
        {
            float flashStrength = 0f;

            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;

                // 1 right when hit, fading to 0
                flashStrength = Mathf.Clamp01(flashTimer / flashDuration);
            }

            if (flashStrength > 0f || highlightStrength > 0f)
            {
                ApplyLook(flashStrength);
            }
            else if (lookChanged)
            {
                // Nothing temporary is showing anymore, so go back to normal (plus the resting glow, if any).
                // This only runs once, then nothing until something changes again.
                if (hasRestingGlow)
                {
                    ApplyLook(0f);
                }
                else
                {
                    ClearFlash();
                }

                lookChanged = false;
            }
        }

        // LateUpdate runs after the Animator has posed the body,
        // so the jolt is added on top of whatever animation is playing.
        private void LateUpdate()
        {
            if (joltTimer <= 0f || joltBone == null)
            {
                return;
            }

            joltTimer -= Time.deltaTime;

            // Hits hardest right away, then eases back to normal
            float amount = Mathf.Clamp01(joltTimer / joltDuration);
            float angle = joltAngle * amount * amount;

            joltBone.rotation = Quaternion.AngleAxis(angle, joltAxis) * joltBone.rotation;
        }

        // ---------- Flash ----------

        private void ApplyLook(float flashStrength)
        {
            lookChanged = true;

            foreach (Renderer bodyRenderer in bodyRenderers)
            {
                if (bodyRenderer == null)
                {
                    continue;
                }

                // Each material on the renderer keeps its own color, so tint them one at a time
                Material[] materials = bodyRenderer.sharedMaterials;

                for (int i = 0; i < materials.Length; i++)
                {
                    Material material = materials[i];

                    if (material == null)
                    {
                        continue;
                    }

                    bodyRenderer.GetPropertyBlock(propertyBlock, i);

                    if (material.HasProperty(BaseColorId))
                    {
                        propertyBlock.SetColor(BaseColorId, Color.Lerp(material.GetColor(BaseColorId), flashColor, flashStrength));
                    }

                    if (material.HasProperty(ColorId))
                    {
                        propertyBlock.SetColor(ColorId, Color.Lerp(material.GetColor(ColorId), flashColor, flashStrength));
                    }

                    if (material.HasProperty(EmissionColorId) && material.IsKeywordEnabled("_EMISSION"))
                    {
                        // Normal glow -> resting glow -> highlight -> hit flash, each one on top of the last
                        Color glow = hasRestingGlow ? restingGlow : material.GetColor(EmissionColorId);
                        glow = Color.Lerp(glow, highlightColor, highlightStrength);
                        glow = Color.Lerp(glow, flashColor, flashStrength);
                        propertyBlock.SetColor(EmissionColorId, glow);
                    }

                    bodyRenderer.SetPropertyBlock(propertyBlock, i);
                }
            }
        }

        // Back to the material's own colors (removes everything this script set)
        private void ClearFlash()
        {
            if (bodyRenderers == null)
            {
                return;
            }

            propertyBlock.Clear();

            foreach (Renderer bodyRenderer in bodyRenderers)
            {
                if (bodyRenderer == null)
                {
                    continue;
                }

                for (int i = 0; i < bodyRenderer.sharedMaterials.Length; i++)
                {
                    bodyRenderer.SetPropertyBlock(propertyBlock, i);
                }
            }
        }

        private Renderer[] GetBodyRenderers()
        {
            System.Collections.Generic.List<Renderer> found = new System.Collections.Generic.List<Renderer>();

            foreach (Renderer childRenderer in GetComponentsInChildren<Renderer>(true))
            {
                if (childRenderer is SkinnedMeshRenderer || childRenderer is MeshRenderer)
                {
                    found.Add(childRenderer);
                }
            }

            return found.ToArray();
        }

        // ---------- Splat ----------

        private void SpawnSplat(DamageInfo damage)
        {
            if (splatPrefab == null)
            {
                return;
            }

            if (Time.frameCount != splatFrame)
            {
                splatFrame = Time.frameCount;
                splatsThisFrame = 0;
            }

            if (splatsThisFrame >= maxSplatsPerShot)
            {
                return;
            }

            splatsThisFrame++;

            // If the hit didn't say where it landed, use the middle of the body
            Vector3 position = damage.HitPoint;
            if (position == Vector3.zero)
            {
                position = transform.position + Vector3.up;
            }

            // Spray back out towards whoever shot it
            Quaternion rotation = Quaternion.identity;
            if (damage.Direction != Vector3.zero)
            {
                rotation = Quaternion.LookRotation(-damage.Direction);
            }

            GameObject splat = Instantiate(splatPrefab, position, rotation);
            Destroy(splat, splatLifetime);
        }

        // ---------- Hurt sound ----------

        private void PlayHurtSound()
        {
            if (!PlaysHurtSounds || hitAudio == null)
            {
                return;
            }

            if (Time.time - lastSoundTime < minTimeBetweenSounds)
            {
                return;
            }

            AudioClip clip = hurtSounds[Random.Range(0, hurtSounds.Length)];
            if (clip == null)
            {
                return;
            }

            lastSoundTime = Time.time;
            hitAudio.pitch = Random.Range(Mathf.Min(pitchRange.x, pitchRange.y), Mathf.Max(pitchRange.x, pitchRange.y));
            hitAudio.PlayOneShot(clip, hurtVolume);
        }

        // Hit sounds get their own AudioSource, so changing the pitch here
        // doesn't change the pitch of the monster's other sounds.
        private AudioSource CreateHitAudioSource()
        {
            GameObject audioObject = new GameObject("HitAudio");
            audioObject.transform.SetParent(transform, false);
            audioObject.transform.localPosition = Vector3.up;

            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f; // 3D, so it's louder when you're close
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 2f;
            source.maxDistance = 30f;

            // Use the same mixer group as the monster's other sounds, if it has any
            AudioSource existing = GetComponent<AudioSource>();
            if (existing != null)
            {
                source.outputAudioMixerGroup = existing.outputAudioMixerGroup;
            }

            return source;
        }

        // ---------- Jolt ----------

        private void StartJolt(DamageInfo damage)
        {
            if (joltBone == null || joltAngle <= 0f)
            {
                return;
            }

            // Flatten the shot direction so the body tips back, not sideways into the floor
            Vector3 direction = damage.Direction;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                // Unknown direction, so just push it backwards
                direction = -transform.forward;
            }

            // Turning around this axis tips the top of the body along the shot direction
            joltAxis = Vector3.Cross(Vector3.up, direction.normalized);
            joltTimer = joltDuration;
        }

        // Upper spine works best. For humanoid rigs Unity knows which bone that is,
        // otherwise look for a bone with "Spine" in its name and take the last (highest) one.
        private Transform FindJoltBone()
        {
            // A bone name typed in the Inspector wins
            if (!string.IsNullOrEmpty(joltBoneName))
            {
                foreach (Transform bone in GetComponentsInChildren<Transform>(true))
                {
                    if (bone.name == joltBoneName)
                    {
                        return bone;
                    }
                }

                Debug.LogWarning($"{name}: EnemyHitFeedback couldn't find a bone called \"{joltBoneName}\". Looking for one automatically instead.", this);
            }

            Animator animator = GetComponentInChildren<Animator>();

            if (animator != null && animator.isHuman)
            {
                Transform humanChest = animator.GetBoneTransform(HumanBodyBones.Chest);
                if (humanChest != null)
                {
                    return humanChest;
                }

                Transform humanSpine = animator.GetBoneTransform(HumanBodyBones.Spine);
                if (humanSpine != null)
                {
                    return humanSpine;
                }
            }

            // Different models name their bones differently (the pigs have "Chest" and "Torso",
            // the boss has "Spine", "Spine1", "Spine2"), so try a few names, best first.
            Transform chest = null;
            Transform spine = null;
            Transform torso = null;

            foreach (Transform bone in GetComponentsInChildren<Transform>(true))
            {
                string boneName = bone.name.ToLower();

                // Skip end markers and rig control helpers, they aren't real bones
                if (boneName.Contains("nub") || boneName.Contains("ctrl") || boneName.Contains("effector"))
                {
                    continue;
                }

                if (chest == null && boneName.Contains("chest"))
                {
                    chest = bone;
                }
                else if (boneName.Contains("spine"))
                {
                    // Keep the last one, which is the highest up the back
                    spine = bone;
                }
                else if (torso == null && boneName.Contains("torso"))
                {
                    torso = bone;
                }
            }

            Transform found = chest != null ? chest : (spine != null ? spine : torso);

            if (found == null)
            {
                Debug.LogWarning($"{name}: EnemyHitFeedback couldn't find a spine bone for the jolt. Drag one into Jolt Bone.", this);
            }

            return found;
        }
    }
}
