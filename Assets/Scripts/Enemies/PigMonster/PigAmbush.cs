using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace MagiciansForHire.Enemies
{
    using MagiciansForHire.Items;
    using MagiciansForHire.Systems;

    // Grabbing the key in the patient rooms comes with a cost: a group of pigs climbs out of the floor
    // and comes straight for the player. The room is quiet until the player takes the key,
    // so they have to decide when they're ready (healed up, ammo loaded, escape route in mind).
    // Setup:
    //   - Place the pigs in the room and turn them OFF in the Hierarchy. They turn on when the key is taken
    //   - Set keyName to the same name as the KeyPickup in the room
    //   - The pigs should have "Emerge On Spawn" ticked so they rise out of the floor
    public class PigAmbush : MonoBehaviour
    {
        [Header("Trigger")]
        [Tooltip("The ambush starts when a key with this name is picked up (same as the KeyPickup's Key Name).")]
        [SerializeField] private string keyName = "PatientWardKey";

        [Header("Pigs")]
        [Tooltip("The pigs in this ambush. Leave them turned off in the scene.")]
        [SerializeField] private MonsterAI[] pigs;
        [Tooltip("Seconds between each pig appearing, so they don't all pop up on the same frame.")]
        [SerializeField, Min(0f)] private float delayBetweenPigs = 0.4f;

        [Header("Alert")]
        [Tooltip("How far (meters) the ambush noise reaches. The pigs run to where the player was when they took the key.")]
        [SerializeField, Min(0f)] private float alertRadius = 30f;
        [Tooltip("Optional sound when the ambush starts (squeals, a door slamming, an alarm...).")]
        [SerializeField] private AudioClip ambushSound;
        [SerializeField] private AudioSource audioSource;

        [Header("Inspector hooks for things like (flickering lights, locking the door, music...)")]
        public UnityEvent onAmbushStarted = new UnityEvent();

        private bool triggered;

        private void OnEnable()
        {
            KeyPickup.KeyCollected += OnKeyCollected;
        }

        private void OnDisable()
        {
            KeyPickup.KeyCollected -= OnKeyCollected;
        }

        private void OnKeyCollected(string collectedKey)
        {
            if (triggered || collectedKey != keyName)
            {
                return;
            }

            triggered = true;
            StartCoroutine(RunAmbush());
        }

        // Can also be called from a trigger zone or another script to start the ambush without the key
        public void StartAmbush()
        {
            if (triggered)
            {
                return;
            }

            triggered = true;
            StartCoroutine(RunAmbush());
        }

        private IEnumerator RunAmbush()
        {
            if (audioSource != null && ambushSound != null)
            {
                audioSource.PlayOneShot(ambushSound);
            }

            onAmbushStarted.Invoke();

            // Remember where the player was when they took the key. That's where the pigs head for
            GameObject player = GameObject.FindWithTag("Player");
            Vector3 alertPosition = player != null ? player.transform.position : transform.position;

            foreach (MonsterAI pig in pigs)
            {
                if (pig == null)
                {
                    continue;
                }

                pig.gameObject.SetActive(true);

                if (delayBetweenPigs > 0f)
                {
                    yield return new WaitForSeconds(delayBetweenPigs);
                }
            }

            // Wait one frame so every pig has run Start() and is in its emerge animation.
            // A monster that hears a noise while emerging remembers it and goes there once it's out of the floor.
            yield return null;

            NoiseSystem.Emit(alertPosition, alertRadius, gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            // Show how far the ambush noise reaches
            Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, alertRadius);
        }
    }
}
