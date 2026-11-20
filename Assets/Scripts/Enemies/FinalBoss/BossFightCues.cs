using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // What the player sees and hears so they can read the boss fight.
    // DrHallowayAI decides WHEN things happen, this script makes them show:
    //
    //   Intro roar: the first time Dr. Halloway sees the player he rears back and roars
    //               (and doesn't attack yet), so the player has a moment to get ready.
    //   Rage roar:  at half health he stops, roars again and his glow turns red,
    //               so the player knows the fight just got harder (he's faster after this).
    //   Attack warning: right before every slash or shot his armour lights up and he grunts,
    //               so the player has a chance to dodge instead of just losing health.
    //
    // The roar is done in code by leaning his upper body back and shaking it, because the
    // boss model doesn't come with a roar animation. If someone adds a "Roar" state to his
    // animator later, that gets played instead.
    //
    // Needs EnemyHitFeedback on the boss too (it handles the glow and knows his spine bone).

    [RequireComponent(typeof(DrHallowayAI))]
    public class BossFightCues : MonoBehaviour
    {
        [Header("Roar")]
        [Tooltip("These all play at the same time when he roars (layering them sounds bigger).")]
        [SerializeField] private AudioClip[] roarSounds;
        [SerializeField, Range(0f, 1f)] private float roarVolume = 1f;
        [Tooltip("Lower = deeper.")]
        [SerializeField, Range(0.3f, 1.5f)] private float roarPitch = 0.55f;
        [Tooltip("How far he leans back while roaring (degrees).")]
        [SerializeField, Range(0f, 45f)] private float roarLeanAngle = 22f;
        [Tooltip("How much his body shakes while roaring (degrees).")]
        [SerializeField, Range(0f, 10f)] private float roarShakeAngle = 3f;
        [Tooltip("His armour glows this color while roaring.")]
        [SerializeField, ColorUsage(false, true)] private Color roarGlowColor = new Color(8f, 1.2f, 0.4f);
        [Tooltip("If his animator has a state with this name, it plays instead of the code lean.")]
        [SerializeField] private string roarStateName = "Roar";

        [Header("Attack Warning")]
        [Tooltip("One of these plays right before he attacks.")]
        [SerializeField] private AudioClip[] warningSounds;
        [SerializeField, Range(0f, 1f)] private float warningVolume = 0.9f;
        [SerializeField, Range(0.3f, 1.5f)] private float warningPitch = 0.7f;
        [Tooltip("Glow color before a slash (close range).")]
        [SerializeField, ColorUsage(false, true)] private Color slashWarningColor = new Color(6f, 4f, 0.5f);
        [Tooltip("Glow color before a shot (long range).")]
        [SerializeField, ColorUsage(false, true)] private Color shotWarningColor = new Color(0.5f, 3f, 6f);

        private DrHallowayAI boss;
        private EnemyHitFeedback looks;
        private Animator animator;
        private Transform leanBone;

        // Separate sources so the roar and the warning can have different pitches
        private AudioSource roarAudio;
        private AudioSource warningAudio;

        // Counting down while a roar / warning is playing
        private float roarTimer;
        private float roarLength;
        private bool roarUsesAnimation;
        private float warningTimer;
        private float warningLength;
        private Color warningColor;

        // So we only tell EnemyHitFeedback to switch the glow off once
        private bool highlightOn;

        private void Awake()
        {
            boss = GetComponent<DrHallowayAI>();
            looks = GetComponent<EnemyHitFeedback>();
            animator = GetComponentInChildren<Animator>();

            if (looks == null)
            {
                Debug.LogWarning($"{name}: BossFightCues works best with EnemyHitFeedback on the same object (for the glow and the roar lean).", this);
            }

            roarAudio = CreateAudioSource("RoarAudio", 40f);
            warningAudio = CreateAudioSource("WarningAudio", 25f);
        }

        private void Start()
        {
            // EnemyHitFeedback finds the spine bone in its Awake, so ask for it here (after every Awake has run)
            if (looks != null)
            {
                leanBone = looks.JoltBone;
            }
        }

        private void OnEnable()
        {
            boss.Roared += OnRoared;
            boss.AttackWarned += OnAttackWarned;
        }

        private void OnDisable()
        {
            boss.Roared -= OnRoared;
            boss.AttackWarned -= OnAttackWarned;
        }

        private void OnRoared(bool isRageRoar)
        {
            roarLength = isRageRoar ? boss.RageRoarDuration : boss.IntroRoarDuration;
            roarTimer = roarLength;

            // Use a real roar animation if one has been added to his animator
            roarUsesAnimation = false;
            if (animator != null && !string.IsNullOrEmpty(roarStateName) && animator.HasState(0, Animator.StringToHash(roarStateName)))
            {
                animator.CrossFade(roarStateName, 0.15f);
                roarUsesAnimation = true;
            }

            roarAudio.pitch = roarPitch;
            if (roarSounds != null)
            {
                foreach (AudioClip clip in roarSounds)
                {
                    if (clip != null)
                    {
                        roarAudio.PlayOneShot(clip, roarVolume);
                    }
                }
            }
        }

        private void OnAttackWarned(bool isSlash)
        {
            warningLength = Mathf.Max(0.05f, boss.AttackWarningTime);
            warningTimer = warningLength;
            warningColor = isSlash ? slashWarningColor : shotWarningColor;

            if (warningSounds != null && warningSounds.Length > 0)
            {
                AudioClip clip = warningSounds[Random.Range(0, warningSounds.Length)];
                if (clip != null)
                {
                    warningAudio.pitch = warningPitch;
                    warningAudio.PlayOneShot(clip, warningVolume);
                }
            }
        }

        private void Update()
        {
            // Stop everything once he's dead
            if (boss.IsDead)
            {
                roarTimer = 0f;
                warningTimer = 0f;
            }

            float roarGlow = 0f;
            if (roarTimer > 0f)
            {
                roarTimer -= Time.deltaTime;

                // Fades in and out over the roar, with a fast flicker on top
                float progress = 1f - Mathf.Clamp01(roarTimer / roarLength);
                float flicker = 0.75f + 0.25f * Mathf.Sin(Time.time * 30f);
                roarGlow = Mathf.Sin(progress * Mathf.PI) * flicker;
            }

            float warningGlow = 0f;
            if (warningTimer > 0f)
            {
                warningTimer -= Time.deltaTime;

                // Builds up until the moment he attacks
                warningGlow = 1f - Mathf.Clamp01(warningTimer / warningLength);
            }

            UpdateGlow(roarGlow, warningGlow);
        }

        // LateUpdate runs after the Animator, so the lean goes on top of his idle animation
        private void LateUpdate()
        {
            if (roarTimer <= 0f || roarUsesAnimation || leanBone == null)
            {
                return;
            }

            float progress = 1f - Mathf.Clamp01(roarTimer / roarLength);

            // Leans back quickly, holds, then comes back forward at the end
            float lean = Mathf.Clamp01(progress * 4f) * Mathf.Clamp01((1f - progress) * 4f);
            float shake = Mathf.Sin(Time.time * 45f) * roarShakeAngle * lean;
            float angle = roarLeanAngle * lean + shake;

            // Negative around his right side = top of the body tips backwards
            leanBone.rotation = Quaternion.AngleAxis(-angle, transform.right) * leanBone.rotation;
        }

        private void UpdateGlow(float roarGlow, float warningGlow)
        {
            if (looks == null)
            {
                return;
            }

            if (roarGlow <= 0f && warningGlow <= 0f)
            {
                if (highlightOn)
                {
                    looks.SetHighlight(Color.black, 0f);
                    highlightOn = false;
                }
                return;
            }

            // Whichever one is stronger right now wins
            if (warningGlow >= roarGlow)
            {
                looks.SetHighlight(warningColor, warningGlow);
            }
            else
            {
                looks.SetHighlight(roarGlowColor, roarGlow);
            }

            highlightOn = true;
        }

        private AudioSource CreateAudioSource(string objectName, float maxDistance)
        {
            GameObject audioObject = new GameObject(objectName);
            audioObject.transform.SetParent(transform, false);
            audioObject.transform.localPosition = Vector3.up * 1.5f;

            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 3f;
            source.maxDistance = maxDistance;
            return source;
        }
    }
}
