using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MagiciansForHire.Items
{
    // A patient file, note, or chart the player can pick up and read (E on keyboard, A / Cross on a controller).
    // These are the clues in the patient rooms. They tell the story of the Surgeon's pig experiments
    // and can hint at where the key is or how to get past the pigs.
    // Setup:
    //   - Put this on the note with a trigger collider around it (how close the player has to be)
    //   - Drag in the shared reading panel and its title/body texts (one panel for every chart in the scene)
    //   - Optional: a "Press E to read" prompt object
    [RequireComponent(typeof(Collider))]
    public class PatientChart : MonoBehaviour
    {
        [Header("Contents")]
        [SerializeField] private string title = "Patient File #017";
        [SerializeField, TextArea(6, 20)] private string body = "Write the note here.";

        [Header("UI")]
        [Tooltip("The panel that shows the note. Shared by all charts, so it's hidden when the scene starts.")]
        [SerializeField] private GameObject readingPanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [Tooltip("Optional. Shown while the player is close enough to read.")]
        [SerializeField] private GameObject readPrompt;

        [Header("Reading")]
        [Tooltip("Freeze the game while reading, so a monster can't attack the player mid-sentence.")]
        [SerializeField] private bool pauseWhileReading = true;
        [Tooltip("Optional page-turn / paper sound.")]
        [SerializeField] private AudioClip openSound;

        [Header("Inspector hooks for things like (marking the clue as found, a quest update...)")]
        public UnityEvent onFirstRead = new UnityEvent();

        private bool playerInRange;
        private bool isReading;
        private bool hasBeenRead;
        private float timeScaleBeforeReading = 1f;

        // The note that's open right now (shared by every chart), so only one can be open at a time
        private static PatientChart openChart;
        private static int lastClosedFrame = -1;

        public bool HasBeenRead
        {
            get
            {
                return hasBeenRead;
            }
        }

        private void Start()
        {
            GetComponent<Collider>().isTrigger = true;
            SetPromptVisible(false);
        }

        private void Update()
        {
            if (!playerInRange && !isReading)
            {
                return;
            }

            if (isReading)
            {
                if (ClosePressed())
                {
                    Close();
                }
            }
            // Only one note open at a time. When two charts are close together the player is in range of both,
            // and one E press used to open both. The second one then remembered "paused" as the speed to go back to,
            // so the game stayed frozen after closing. Also skip the frame a note was closed, or the same E
            // that closed one note would open the one next to it.
            else if (openChart == null && Time.frameCount != lastClosedFrame && InteractPressed())
            {
                Open();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsPlayer(other))
            {
                playerInRange = true;
                SetPromptVisible(true);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (IsPlayer(other))
            {
                playerInRange = false;
                SetPromptVisible(false);
            }
        }

        private void OnDisable()
        {
            // Never leave the game frozen if this object gets turned off while open
            if (isReading)
            {
                Close();
            }
        }

        private void Open()
        {
            if (readingPanel == null)
            {
                Debug.LogWarning($"{name} has no reading panel set, so the note can't be shown.", this);
                return;
            }

            isReading = true;
            openChart = this;
            SetPromptVisible(false);

            if (titleText != null)
            {
                titleText.text = title;
            }

            if (bodyText != null)
            {
                bodyText.text = body;
            }

            readingPanel.SetActive(true);

            if (openSound != null)
            {
                // The game can be paused, so play it as a 2D sound at the camera instead of in the world
                AudioSource.PlayClipAtPoint(openSound, Camera.main != null ? Camera.main.transform.position : transform.position);
            }

            if (pauseWhileReading)
            {
                timeScaleBeforeReading = Time.timeScale;
                Time.timeScale = 0f;
            }

            if (!hasBeenRead)
            {
                hasBeenRead = true;
                onFirstRead.Invoke();
            }
        }

        private void Close()
        {
            isReading = false;
            if (openChart == this)
            {
                openChart = null;
            }
            lastClosedFrame = Time.frameCount;

            if (readingPanel != null)
            {
                readingPanel.SetActive(false);
            }

            if (pauseWhileReading)
            {
                Time.timeScale = timeScaleBeforeReading;
            }

            SetPromptVisible(playerInRange);
        }

        private void SetPromptVisible(bool visible)
        {
            if (readPrompt != null)
            {
                readPrompt.SetActive(visible);
            }
        }

        // Same buttons the player uses for everything else (E / south button)
        private static bool InteractPressed()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            return (keyboard != null && keyboard.eKey.wasPressedThisFrame) ||
                   (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);
        }

        // E again, Escape, or B / Circle on a controller puts the note down
        private static bool ClosePressed()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            return (keyboard != null && (keyboard.eKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame)) ||
                   (gamepad != null && (gamepad.buttonSouth.wasPressedThisFrame || gamepad.buttonEast.wasPressedThisFrame));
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

        // Same fix as KeyPickup: static variables need to be reset when we press Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            openChart = null;
            lastClosedFrame = -1;
        }
    }
}
