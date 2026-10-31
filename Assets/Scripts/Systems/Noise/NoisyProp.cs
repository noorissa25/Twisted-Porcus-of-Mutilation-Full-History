using UnityEngine;

namespace MagiciansForHire.Systems
{
    // A physics prop that makes noise when it gets knocked over or hit (boxes, cans, chairs, wheelchairs, etc.)
    // The harder it hits something, the louder it is and the farther monsters can hear it.
    // Setup: put this on a prop that has a Rigidbody and a Collider, and give it one or more impact sounds.
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(AudioSource))]
    public class NoisyProp : MonoBehaviour
    {
        [Header("Impact")]
        [Tooltip("Hits slower than this (m/s) are ignored, so the prop doesn't make noise just by rolling or settling.")]
        [SerializeField, Min(0f)] private float minImpactSpeed = 1.5f;
        [Tooltip("Hits at this speed (m/s) or faster are as loud as it gets.")]
        [SerializeField, Min(0.1f)] private float maxImpactSpeed = 8f;
        [Tooltip("Seconds before this prop can make another noise. Stops one tumble from spamming noises.")]
        [SerializeField, Min(0f)] private float cooldown = 0.4f;

        [Header("Noise")]
        [Tooltip("How far (meters) monsters can hear the softest hit.")]
        [SerializeField, Min(0f)] private float minNoiseRadius = 4f;
        [Tooltip("How far (meters) monsters can hear the hardest hit.")]
        [SerializeField, Min(0f)] private float maxNoiseRadius = 14f;

        [Header("Audio")]
        [Tooltip("One of these is picked at random for each hit.")]
        [SerializeField] private AudioClip[] impactSounds;
        [Tooltip("Random pitch change for each hit so repeated hits don't sound identical.")]
        [SerializeField, Range(0f, 0.5f)] private float pitchVariation = 0.1f;

        [Header("Debug")]
        [Tooltip("Print every noise this prop makes and how far it carries.")]
        [SerializeField] private bool logNoises = false;

        // Props settle onto the floor when the scene starts. Ignore those first hits.
        private const float StartupGracePeriod = 1f;

        private AudioSource audioSource;
        private float nextNoiseTime;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            // 3D sound, so the player can tell where it came from
            audioSource.spatialBlend = 1f;

            nextNoiseTime = Time.time + StartupGracePeriod;
        }

        // The prop slammed into something (a wall, the floor after falling, another prop)
        private void OnCollisionEnter(Collision collision)
        {
            MakeNoise(collision.relativeVelocity.magnitude, collision.GetContact(0).point, collision.collider.name);
        }

        // Something hit this prop that doesn't show up as a physics collision.
        // The player bumping into it is the main one: the player's CharacterController doesn't
        // trigger OnCollisionEnter, and a shoved prop just slides along the floor without a new hit.
        // PropPusher calls this when the player shoves the prop.
        public void Bump(float impactSpeed, Vector3 point)
        {
            MakeNoise(impactSpeed, point, "the player");
        }

        private void MakeNoise(float impactSpeed, Vector3 point, string hitBy)
        {
            if (impactSpeed < minImpactSpeed || Time.time < nextNoiseTime)
            {
                return;
            }

            nextNoiseTime = Time.time + cooldown;

            // 0 for the softest hit that counts, 1 for the hardest
            float strength = Mathf.InverseLerp(minImpactSpeed, maxImpactSpeed, impactSpeed);

            float radius = Mathf.Lerp(minNoiseRadius, maxNoiseRadius, strength);
            NoiseSystem.Emit(point, radius, gameObject);
            PlayImpactSound(strength);

            if (logNoises)
            {
                Debug.Log($"NoisyProp: {name} hit by {hitBy} at {impactSpeed:F1} m/s, noise heard up to {radius:F1} m", this);
            }
        }

        private void PlayImpactSound(float strength)
        {
            if (impactSounds == null || impactSounds.Length == 0)
            {
                return;
            }

            AudioClip clip = impactSounds[Random.Range(0, impactSounds.Length)];
            if (clip == null)
            {
                return;
            }

            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            // Soft hits are still audible, hard hits are full volume
            audioSource.PlayOneShot(clip, Mathf.Lerp(0.3f, 1f, strength));
        }
    }
}
