using UnityEngine;

namespace MagiciansForHire.Systems
{
    // A patch of broken glass on the floor. Walking over it crunches and lets nearby monsters hear the player.
    // Running is loud, walking is quieter, and crouching is quietest, so the player can sneak across carefully.
    // Setup: put this on an object with a trigger collider covering the glass. The player must be tagged "Player".
    // Note: the player needs a CharacterController or Rigidbody for the trigger to fire (ours has a CharacterController).
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(AudioSource))]
    public class GlassShards : MonoBehaviour
    {
        [Header("Steps")]
        [Tooltip("Meters the player has to move on the glass between crunches.")]
        [SerializeField, Min(0.1f)] private float stepDistance = 0.8f;
        [Tooltip("Player speed (m/s) that counts as sneaking. Matches the crouch speed in PlayerControl.")]
        [SerializeField, Min(0f)] private float sneakSpeed = 3f;
        [Tooltip("Player speed (m/s) that counts as running. Matches the run speed in PlayerControl.")]
        [SerializeField, Min(0.1f)] private float runSpeed = 12f;

        [Header("Noise")]
        [Tooltip("How far (meters) monsters can hear a crunch while sneaking.")]
        [SerializeField, Min(0f)] private float sneakNoiseRadius = 3f;
        [Tooltip("How far (meters) monsters can hear a crunch while running.")]
        [SerializeField, Min(0f)] private float runNoiseRadius = 16f;

        [Header("Audio")]
        [Tooltip("One of these is picked at random for each crunch.")]
        [SerializeField] private AudioClip[] crunchSounds;
        [SerializeField, Range(0f, 0.5f)] private float pitchVariation = 0.15f;

        [Header("Debug")]
        [Tooltip("Print every crunch and how far it carries.")]
        [SerializeField] private bool logNoises = false;

        private AudioSource audioSource;

        // The player while they are standing on the glass, null otherwise
        private Transform player;
        private CharacterController playerController;
        private Vector3 lastPlayerPosition;
        private float distanceSinceLastStep;

        // The player has more than one collider (body, weapon...), and each one enters and leaves
        // the glass on its own. Count them so we only treat the player as "off the glass" when all of them have left.
        private int playerCollidersOnGlass;

        // Below this speed (m/s) the player is standing still, so no crunch
        private const float StandingStillSpeed = 0.1f;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;

            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        private void OnTriggerEnter(Collider other)
        {
            Transform playerRoot = FindPlayer(other);
            if (playerRoot == null)
            {
                return;
            }

            playerCollidersOnGlass++;

            // Already on the glass with another collider, nothing new happened
            if (player != null)
            {
                return;
            }

            player = playerRoot;
            playerController = player.GetComponent<CharacterController>();
            lastPlayerPosition = player.position;
            // Crunch on the very first step onto the glass
            distanceSinceLastStep = stepDistance;
        }

        private void OnTriggerExit(Collider other)
        {
            if (player == null || FindPlayer(other) != player)
            {
                return;
            }

            playerCollidersOnGlass--;
            if (playerCollidersOnGlass <= 0)
            {
                playerCollidersOnGlass = 0;
                player = null;
                playerController = null;
            }
        }

        // The player's collider might be on a child object, so check the parents for the "Player" tag too
        private static Transform FindPlayer(Collider other)
        {
            Transform t = other.transform;
            while (t != null)
            {
                if (t.CompareTag("Player"))
                {
                    return t;
                }

                t = t.parent;
            }

            return null;
        }

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            // Only count movement along the floor, so jumping or the crouch height change doesn't crunch
            Vector3 moved = player.position - lastPlayerPosition;
            moved.y = 0f;
            lastPlayerPosition = player.position;

            float distance = moved.magnitude;
            distanceSinceLastStep += distance;
            if (distanceSinceLastStep < stepDistance || Time.deltaTime <= 0f)
            {
                return;
            }

            // Use the controller's speed when we have it. Working it out from one frame's movement
            // is unreliable (some frames the player barely moves) and made every crunch sound like sneaking.
            float playerSpeed;
            if (playerController != null)
            {
                Vector3 velocity = playerController.velocity;
                velocity.y = 0f;
                playerSpeed = velocity.magnitude;
            }
            else
            {
                playerSpeed = distance / Time.deltaTime;
            }

            // Standing on the glass doesn't crunch, only stepping on it does
            if (playerSpeed < StandingStillSpeed)
            {
                return;
            }

            distanceSinceLastStep = 0f;

            // 0 when sneaking, 1 when running
            float loudness = Mathf.InverseLerp(sneakSpeed, runSpeed, playerSpeed);

            float radius = Mathf.Lerp(sneakNoiseRadius, runNoiseRadius, loudness);
            NoiseSystem.Emit(player.position, radius, player.gameObject);
            PlayCrunch(loudness);

            if (logNoises)
            {
                Debug.Log($"GlassShards: crunch at {playerSpeed:F1} m/s, noise heard up to {radius:F1} m", this);
            }
        }

        private void PlayCrunch(float loudness)
        {
            if (crunchSounds == null || crunchSounds.Length == 0)
            {
                return;
            }

            AudioClip clip = crunchSounds[Random.Range(0, crunchSounds.Length)];
            if (clip == null)
            {
                return;
            }

            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            audioSource.PlayOneShot(clip, Mathf.Lerp(0.4f, 1f, loudness));
        }
    }
}
