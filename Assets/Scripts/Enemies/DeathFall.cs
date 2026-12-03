using UnityEngine;

namespace MagiciansForHire.Enemies
{
    // Inside the namespace on purpose, same as the monster scripts
    using MagiciansForHire.Combat;

    // Makes a monster clearly fall over when it dies, so the player knows it's dead right away.
    //
    // Playtesters couldn't tell if the long neck pig was dead until it sank into the floor:
    // its borrowed "falling back" clip doesn't read on its hunched body. So this does the fall in code:
    //   1. The body stiffens (the Animator is frozen on the pose it died in)
    //   2. It tips over, slowly at first and then faster, like a real fall
    //   3. It hits the floor with a thud and a small bounce
    // It falls away from the shot that killed it, so a shot to the face knocks it onto its back.
    //
    // Works on any monster: put it on the same object as Health (the monster's root).
    // MonsterAI still sinks the body into the floor later (corpseLifetime), after the fall.

    [RequireComponent(typeof(Health))]
    public class DeathFall : MonoBehaviour
    {
        [Header("Body")]
        [Tooltip("The part that tips over (the model with the Animator). Found automatically if left empty.")]
        [SerializeField] private Transform model;
        [Tooltip("Freeze the animation the moment it dies, so the body falls stiff instead of playing its death clip.")]
        [SerializeField] private bool freezeAnimation = true;

        [Header("Fall")]
        [Tooltip("Seconds to wait after the killing blow before it starts to fall.")]
        [SerializeField, Min(0f)] private float delay = 0.15f;
        [Tooltip("How far it tips over (degrees). 90 = flat on the floor.")]
        [SerializeField, Range(30f, 100f)] private float fallAngle = 85f;
        [Tooltip("Seconds from standing to hitting the floor.")]
        [SerializeField, Min(0.1f)] private float fallDuration = 0.7f;
        [Tooltip("How much it bounces back up after hitting the floor (degrees).")]
        [SerializeField, Range(0f, 20f)] private float bounceAngle = 7f;
        [Tooltip("Seconds the bounce lasts.")]
        [SerializeField, Min(0.05f)] private float bounceDuration = 0.35f;
        [Tooltip("Fall away from the shot that killed it. Off = always fall backwards.")]
        [SerializeField] private bool fallAwayFromShot = true;

        [Header("Sound")]
        [Tooltip("One of these plays when the body hits the floor.")]
        [SerializeField] private AudioClip[] thudSounds;
        [SerializeField, Range(0f, 1f)] private float thudVolume = 1f;
        [Tooltip("Lower = heavier.")]
        [SerializeField, Range(0.3f, 1.5f)] private float thudPitch = 0.6f;

        private Health health;
        private Animator animator;
        private AudioSource thudAudio;

        private bool falling;
        private bool landed;
        private float fallTimer;
        private Vector3 fallAxis;
        private Quaternion standingRotation;

        private void Awake()
        {
            health = GetComponent<Health>();
            animator = GetComponentInChildren<Animator>();

            if (model == null)
            {
                model = animator != null ? animator.transform : transform;
            }

            thudAudio = CreateAudioSource();
        }

        private void OnEnable()
        {
            health.Died += OnDied;
        }

        private void OnDisable()
        {
            health.Died -= OnDied;
        }

        private void OnDied(DamageInfo damage)
        {
            if (falling)
            {
                return;
            }

            // Which way to fall: along the bullet's path, or backwards if we don't know where it came from
            Vector3 direction = fallAwayFromShot ? damage.Direction : Vector3.zero;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = -model.forward;
                direction.y = 0f;
            }
            direction.Normalize();

            // Turning "up" around this axis tips the top of the body toward the fall direction
            fallAxis = Vector3.Cross(Vector3.up, direction);

            if (freezeAnimation && animator != null)
            {
                animator.speed = 0f;
            }

            standingRotation = model.rotation;
            fallTimer = -delay;
            falling = true;
        }

        // LateUpdate runs after the Animator, so the fall goes on top of whatever pose it died in
        private void LateUpdate()
        {
            if (!falling)
            {
                return;
            }

            fallTimer += Time.deltaTime;
            if (fallTimer <= 0f)
            {
                return;
            }

            float angle;
            if (fallTimer < fallDuration)
            {
                // Speeds up as it goes (like gravity): slow lean, then it drops
                float progress = fallTimer / fallDuration;
                angle = fallAngle * progress * progress;
            }
            else
            {
                if (!landed)
                {
                    landed = true;
                    PlayThud();
                }

                // Small bounce off the floor that dies away
                float bounceProgress = Mathf.Clamp01((fallTimer - fallDuration) / bounceDuration);
                angle = fallAngle - bounceAngle * Mathf.Sin(bounceProgress * Mathf.PI) * (1f - bounceProgress);
            }

            model.rotation = Quaternion.AngleAxis(angle, fallAxis) * standingRotation;
        }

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

        private AudioSource CreateAudioSource()
        {
            GameObject audioObject = new GameObject("ThudAudio");
            audioObject.transform.SetParent(transform, false);

            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 2f;
            source.maxDistance = 25f;
            return source;
        }
    }
}
