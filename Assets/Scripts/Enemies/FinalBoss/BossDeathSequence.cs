using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose, same as the monster scripts
    using MagiciansForHire.Combat;

    // Gives Dr. Halloway a big, dramatic death so the player knows they beat him.
    // Before, he just played his collapse clip the instant his health hit zero.
    //
    //   1. Death throes: he freezes mid-move, shakes violently, screams, and his armour flares white-hot.
    //                    The game drops into slow motion for a moment, so the kill feels huge.
    //   2. Burn out:     his armour glow dies out (his enrage red goes too), and the slow motion ends.
    //   3. Collapse:     his death clip plays and he crashes to the floor with a heavy thud.
    //
    // Setup: put this on Dr. Halloway next to DrHallowayAI and EnemyHitFeedback (it uses EnemyHitFeedback
    // for the glow and to find his spine bone). Drag in the scream and thud sounds.

    [RequireComponent(typeof(Health))]
    public class BossDeathSequence : MonoBehaviour
    {
        [Header("Death Throes")]
        [Tooltip("Seconds he shakes and screams before he collapses.")]
        [SerializeField, Min(0f)] private float throesDuration = 1.6f;
        [Tooltip("How hard his upper body shakes (degrees).")]
        [SerializeField, Range(0f, 30f)] private float shakeAngle = 9f;
        [Tooltip("How far he arches back while screaming (degrees).")]
        [SerializeField, Range(0f, 45f)] private float archAngle = 18f;
        [Tooltip("These all play at the same time (layering them sounds bigger).")]
        [SerializeField] private AudioClip[] screamSounds;
        [SerializeField, Range(0f, 1f)] private float screamVolume = 1f;
        [Tooltip("Lower = deeper.")]
        [SerializeField, Range(0.3f, 1.5f)] private float screamPitch = 0.45f;
        [Tooltip("His armour flares this color while dying.")]
        [SerializeField, ColorUsage(false, true)] private Color flareColor = new Color(10f, 6f, 4f);

        [Header("Slow Motion")]
        [Tooltip("Game speed during the death throes. 1 = no slow motion.")]
        [SerializeField, Range(0.1f, 1f)] private float slowMotionSpeed = 0.4f;
        [Tooltip("Real-time seconds the slow motion lasts.")]
        [SerializeField, Min(0f)] private float slowMotionDuration = 1.2f;

        [Header("Collapse")]
        [Tooltip("Seconds his glow takes to fade out completely.")]
        [SerializeField, Min(0.1f)] private float glowFadeDuration = 1.5f;
        [Tooltip("Seconds after the collapse starts that he hits the floor (when the thud plays). Match it to his death clip.")]
        [SerializeField, Min(0f)] private float thudTime = 1.3f;
        [Tooltip("One of these plays when he hits the floor.")]
        [SerializeField] private AudioClip[] thudSounds;
        [SerializeField, Range(0f, 1f)] private float thudVolume = 1f;
        [SerializeField, Range(0.3f, 1.5f)] private float thudPitch = 0.5f;

        private enum Phase { Alive, Throes, Collapse, Done }

        private Health health;
        private EnemyHitFeedback looks;
        private Animator animator;
        private Transform spineBone;
        private AudioSource screamAudio;
        private AudioSource thudAudio;

        private Phase phase = Phase.Alive;
        private float phaseTimer;
        private bool thudPlayed;

        // Slow motion is timed in real seconds, so it ends on time no matter how slow the game is
        private float slowMotionTimer;
        private bool slowMotionOn;

        private void Awake()
        {
            health = GetComponent<Health>();
            looks = GetComponent<EnemyHitFeedback>();
            animator = GetComponentInChildren<Animator>();

            screamAudio = CreateAudioSource("DeathScreamAudio", 45f);
            thudAudio = CreateAudioSource("DeathThudAudio", 30f);
        }

        private void Start()
        {
            // EnemyHitFeedback finds the spine bone in its Awake, so ask for it here (after every Awake has run)
            if (looks != null)
            {
                spineBone = looks.JoltBone;
            }
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;

            // Never leave the whole game in slow motion
            EndSlowMotion();
        }

        private void OnDied(DamageInfo damage)
        {
            if (phase != Phase.Alive)
            {
                return;
            }

            phase = Phase.Throes;
            phaseTimer = 0f;

            // Freeze him in the pose he died in. His death clip waits until the throes are over.
            if (animator != null)
            {
                animator.speed = 0f;
            }

            screamAudio.pitch = screamPitch;
            if (screamSounds != null)
            {
                foreach (AudioClip clip in screamSounds)
                {
                    if (clip != null)
                    {
                        screamAudio.PlayOneShot(clip, screamVolume);
                    }
                }
            }

            StartSlowMotion();
        }

        private void Update()
        {
            UpdateSlowMotion();

            if (phase == Phase.Alive || phase == Phase.Done)
            {
                return;
            }

            phaseTimer += Time.deltaTime;

            if (phase == Phase.Throes)
            {
                // Flares up fast, then flickers at full strength
                float flare = Mathf.Clamp01(phaseTimer / 0.2f) * (0.8f + 0.2f * Mathf.Sin(Time.time * 40f));
                SetGlow(flareColor, flare);

                if (phaseTimer >= throesDuration)
                {
                    StartCollapse();
                }
            }
            else if (phase == Phase.Collapse)
            {
                // His armour burns out
                float fade = 1f - Mathf.Clamp01(phaseTimer / glowFadeDuration);
                SetGlow(flareColor, fade * fade);

                if (!thudPlayed && phaseTimer >= thudTime)
                {
                    thudPlayed = true;
                    PlayThud();
                }

                if (thudPlayed && fade <= 0f)
                {
                    phase = Phase.Done;
                }
            }
        }

        // LateUpdate runs after the Animator, so the shake goes on top of the frozen pose
        private void LateUpdate()
        {
            if (phase != Phase.Throes || spineBone == null)
            {
                return;
            }

            // Arches back as the scream builds, shaking harder and harder
            float build = Mathf.Clamp01(phaseTimer / throesDuration);
            float arch = archAngle * Mathf.Sin(build * Mathf.PI * 0.5f);
            float shake = shakeAngle * (0.4f + 0.6f * build);

            Quaternion tremble =
                Quaternion.AngleAxis(Random.Range(-shake, shake), transform.right) *
                Quaternion.AngleAxis(Random.Range(-shake, shake), transform.forward) *
                Quaternion.AngleAxis(-arch, transform.right);

            spineBone.rotation = tremble * spineBone.rotation;
        }

        private void StartCollapse()
        {
            phase = Phase.Collapse;
            phaseTimer = 0f;

            // His enrage glow goes out with him
            if (looks != null)
            {
                looks.SetRestingGlow(Color.black);
            }

            // Let his death clip play now
            if (animator != null)
            {
                animator.speed = 1f;
            }

            EndSlowMotion();
        }

        private void SetGlow(Color color, float strength)
        {
            if (looks != null)
            {
                looks.SetHighlight(color, strength);
            }
        }

        // ---------- Slow motion ----------

        private void StartSlowMotion()
        {
            if (slowMotionSpeed >= 1f || slowMotionDuration <= 0f || Time.timeScale <= 0f)
            {
                return;
            }

            Time.timeScale = slowMotionSpeed;
            slowMotionTimer = slowMotionDuration;
            slowMotionOn = true;
        }

        private void UpdateSlowMotion()
        {
            if (!slowMotionOn)
            {
                return;
            }

            slowMotionTimer -= Time.unscaledDeltaTime;
            if (slowMotionTimer <= 0f)
            {
                EndSlowMotion();
            }
        }

        private void EndSlowMotion()
        {
            if (!slowMotionOn)
            {
                return;
            }

            slowMotionOn = false;

            // Only put the speed back if it's still ours. If a menu paused the game (0) in the
            // meantime, leave it paused, the menu puts it back to 1 when it closes.
            if (Mathf.Approximately(Time.timeScale, slowMotionSpeed))
            {
                Time.timeScale = 1f;
            }
        }

        // ---------- Sound ----------

        private void PlayThud()
        {
            if (thudSounds == null || thudSounds.Length == 0)
            {
                return;
            }

            AudioClip clip = thudSounds[Random.Range(0, thudSounds.Length)];
            if (clip != null)
            {
                thudAudio.pitch = thudPitch;
                thudAudio.PlayOneShot(clip, thudVolume);
            }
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
