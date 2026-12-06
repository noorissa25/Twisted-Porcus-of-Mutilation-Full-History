using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MagiciansForHire.Items
{
    // A key the player picks up by walking into it (like the master key the final boss drops).
    // It spins and bobs up and down so it's easy to spot.
    // Picked up keys are remembered, so other scripts (doors, the hospital exit) can just ask:
    //   if (KeyPickup.HasKey("MasterKey")) { ... open the exit ... }
    // Or subscribe to KeyPickup.KeyCollected, or hook something up to onPickedUp in the Inspector (sound, UI...)

    [RequireComponent(typeof(Collider))]
    [DisallowMultipleComponent]
    public class KeyPickup : MonoBehaviour
    {
        [Tooltip("KeyPickup::keyName: Name other scripts use to check for this key, like \"MasterKey\".")]
        [SerializeField] private string keyName = "MasterKey";
        [SerializeField] private string displayName = "";

        [Tooltip("KeyPickup::spinSpeed: Degrees per second it spins.")]
        [SerializeField] private float spinSpeed = 90f;

        [Tooltip("KeyPickup::bobHeight: How far (meters) it floats up and down.")]
        [SerializeField, Min(0f)] private float bobHeight = 0.1f;

        [Tooltip("KeyPickup::bobSpeed: How fast it floats up and down.")]
        [SerializeField, Min(0f)] private float bobSpeed = 2f;

        [Header("Inspector hooks for things like (sounds, VFX, UI)")]
        public UnityEvent onPickedUp = new UnityEvent();

        [Header("Key Pickup Notification")]
        public NotificationUI notificationUI; //reference to the notification panel
        [Header("Interaction Prompt")]
        [SerializeField] private GameObject interactionPrompt; //World-space [E] interact popup
        // Raised whenever any key is picked up. The string is the key's name
        public static event Action<string> KeyCollected;

        // Every key the player has picked up so far
        private static readonly HashSet<string> CollectedKeys = new HashSet<string>();

        // YP: The display names of the picked up keys, in the order they were picked up.
        // Used by the Keys box in the inventory (KeyInventoryUI).
        private static readonly List<string> CollectedKeyDisplayNames = new List<string>();

        private Vector3 startPosition;
        private bool collected;
        private bool playerInRange = false;

        Gamepad gamepad = Gamepad.current;

        public string KeyName
        {
            get
            {
                return keyName;
            }
        }

        // Has the player picked up a key with this name?
        public static bool HasKey(string name)
        {
            return CollectedKeys.Contains(name);
        }

        // YP: How many keys the player has picked up
        public static int CollectedKeyCount
        {
            get
            {
                return CollectedKeyDisplayNames.Count;
            }
        }

        // YP: A copy of the names of every key picked up so far (like "Cafeteria Key"), for showing in the UI
        public static List<string> GetCollectedKeyNames()
        {
            return new List<string>(CollectedKeyDisplayNames);
        }

        private void Start()
        {
            startPosition = transform.position;

            // Make sure the collider is a trigger so the player walks into it instead of bumping into it
            GetComponent<Collider>().isTrigger = true;

            // YP: Keys dropped by monsters are spawned at runtime, so find the notification UI in the scene
            if (notificationUI == null)
            {
                notificationUI = FindFirstObjectByType<NotificationUI>();
            }
            if (interactionPrompt != null) //keep the interaction prompt hidden until the player approaches.
            {
                interactionPrompt.SetActive(false);
            }
        }

        private void Update()
        {
            // Spin around and float up and down
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            float bob = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = startPosition + Vector3.up * bob;
            if (playerInRange && !collected && (Keyboard.current != null || gamepad != null) &&
                (Keyboard.current.eKey.wasPressedThisFrame || gamepad.buttonSouth.wasPressedThisFrame)) //collect the key only when the player is nearby and presses E
                {
                    Collect();
                }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !IsPlayer(other))
            {
                return;
            }

            //Collect();
            playerInRange = true;
            if (interactionPrompt != null) //show [E] Interact when the player enters the key's trigger
            {
                interactionPrompt.SetActive(true);
            }
            else if (notificationUI != null)
            {
                // YP: Dropped keys have no [E] prompt, so tell the player with a notification instead
                notificationUI.ShowNotification("Press [E] to pick up the " + GetDisplayName());
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other))
            {
                playerInRange = false;
                if (interactionPrompt != null) //hide the prompt when the player leaves the interaction range.
                {
                    interactionPrompt.SetActive(false);
                }
            }
        }

        private void Collect()
        {
            collected = true;
             if (interactionPrompt != null) //hide the interaction prompt after collecting the key
            {
                interactionPrompt.SetActive(false);
            }
            CollectedKeys.Add(keyName);

            // YP: Remember the name to show in the inventory's Keys box
            string shownName = GetDisplayName();
            if (!CollectedKeyDisplayNames.Contains(shownName))
            {
                CollectedKeyDisplayNames.Add(shownName);
            }

            if (KeyCollected != null)
            {
                KeyCollected.Invoke(keyName);
            }

            if (onPickedUp != null)
            {
                onPickedUp.Invoke();
            }
            if (notificationUI != null)
            {
                notificationUI.ShowNotification("Picked up " + GetDisplayName() + "!");
            }
            Debug.Log($"Picked up the {keyName}");
            Destroy(gameObject);
        }

        // YP: Turns "LockerRoomKey" into "LockerRoom Key" for messages
        private string GetDisplayName()
        {
            // return keyName.Replace("Key", " Key");
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                return displayName;
            }
            return keyName.Replace("Key", " Key");
        }

        // The player's collider might be on a child object, so check the parents for the "Player" tag too
        private static bool IsPlayer(Collider other)
        {
            Transform t = other.transform;
            while (t != null)
            {
                if (t.CompareTag("Player"))
                {
                    return true;
                }

                t = t.parent;
            }

            return false;
        }

        // Same fix as the NoiseSystem: static variables need to be reset when we press Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            CollectedKeys.Clear();
            CollectedKeyDisplayNames.Clear();
            KeyCollected = null;
        }
    }
}
