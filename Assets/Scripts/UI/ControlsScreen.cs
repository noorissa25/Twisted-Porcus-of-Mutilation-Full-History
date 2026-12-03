using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MagiciansForHire.UI
{
    // A screen that lists every control, so the player never has to guess what a button does.
    // Press H (or Select / View on a controller) to open or close it. The game pauses while it's open.
    //
    // It also shows a small "Press H for controls" reminder in the corner, so players know the screen exists.
    // YP: Playtesters missed the reminder when it faded out, so by default it now stays on screen the whole game.
    //
    // Everything is built in code when the game starts (like AmmoUI), so nothing has to be set up
    // in the scene. Just put this on the Player.

    public class ControlsScreen : MonoBehaviour
    {
        [Header("Look")]
        [Tooltip("Font for the text. Uses the game's typewriter font if it can find it, otherwise the TextMeshPro default.")]
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);
        [Tooltip("Color of the key names, so they stand out from the actions.")]
        [SerializeField] private Color keyColor = new Color(1f, 0.92f, 0.75f, 1f);
        [SerializeField] private Color backgroundColor = new Color(0f, 0f, 0f, 0.88f);

        [Header("Start Reminder")]
        [Tooltip("Seconds the \"Press H for controls\" reminder stays on screen at the start. 0 = don't show it.")]
        [SerializeField, Min(0f)] private float reminderDuration = 10f;
        [Tooltip("YP: Keep the reminder on screen all the time instead of fading it out after reminderDuration.")]
        [SerializeField] private bool alwaysShowReminder = true;

        // Action on the left, key on the right. Keep this in sync with PlayerControl if the keys change.
        private static readonly string[,] Controls =
        {
            { "Move", "W A S D" },
            { "Run", "Hold Left Shift" },
            { "Sneak (crouch)", "Hold R" },
            { "Reload", "Tap R" },
            { "Shoot", "Left Click" },
            { "Pick up / open doors / read notes", "E" },
            { "Unlock a door (with its key)", "K at the lock" },
            { "Inventory (pauses the game)", "I  (Esc to close)" },
            { "Equip a weapon or herb", "I, then drag it to its slot" },
            { "Pause menu", "Esc or P" },
            { "Show / hide this screen", "H" },
        };

        // Where the game's typewriter font lives (inside a Resources folder, so it can be loaded by name)
        private const string TypewriterFontPath = "Fonts & Materials/SpecialElite-Regular SDF";

        private GameObject screen;
        private TextMeshProUGUI reminderText;
        private float reminderTimer;

        private bool isOpen;
        private float timeScaleBeforeOpening = 1f;
        private CursorLockMode cursorLockBeforeOpening;
        private bool cursorVisibleBeforeOpening;

        public static bool IsOpen { get; private set; }

        // YP: The frame the screen was last closed on. The pause menu checks this so the same
        // Escape press that closes this screen doesn't also open the pause menu.
        public static int LastClosedFrame { get; private set; } = -1;

        private void Start()
        {
            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>(TypewriterFontPath);
            }

            BuildScreen();
            BuildReminder();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            bool togglePressed =
                (keyboard != null && keyboard.hKey.wasPressedThisFrame) ||
                (gamepad != null && gamepad.selectButton.wasPressedThisFrame);

            // Escape also closes it, since that's what most players try first
            bool closePressed = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;

            // Not on top of the Game Over screen (closing it would put the game's speed back)
            if (togglePressed && !isOpen && GameOverScreen.IsShowing)
            {
                togglePressed = false;
            }

            if (togglePressed)
            {
                SetOpen(!isOpen);
            }
            else if (isOpen && closePressed)
            {
                SetOpen(false);
            }

            UpdateReminder();
        }

        private void OnDisable()
        {
            // Never leave the game paused if this gets turned off while open
            if (isOpen)
            {
                SetOpen(false);
            }
        }

        private void SetOpen(bool open)
        {
            if (open == isOpen || screen == null)
            {
                return;
            }

            isOpen = open;
            IsOpen = open;
            screen.SetActive(open);

            if (open)
            {
                // Remember how things were (the inventory might already be open and paused) so we can put them back
                timeScaleBeforeOpening = Time.timeScale;
                cursorLockBeforeOpening = Cursor.lockState;
                cursorVisibleBeforeOpening = Cursor.visible;
                Time.timeScale = 0f;

                // Once they've found the screen, they don't need the reminder anymore
                reminderTimer = 0f;
            }
            else
            {
                LastClosedFrame = Time.frameCount;
                Time.timeScale = timeScaleBeforeOpening;
                Cursor.lockState = cursorLockBeforeOpening;
                Cursor.visible = cursorVisibleBeforeOpening;
            }
        }

        // ---------- Building the UI ----------

        private void BuildScreen()
        {
            // Sorting order 50 so it draws on top of the HUD and the inventory
            Canvas canvas = HudBuilder.MakeCanvas(transform, "ControlsCanvas", 50);

            // Dark background over the whole screen
            screen = new GameObject("ControlsScreen");
            screen.transform.SetParent(canvas.transform, false);
            Image background = screen.AddComponent<Image>();
            background.color = backgroundColor;
            Stretch(background.rectTransform);

            TextMeshProUGUI title = HudBuilder.MakeText(screen.transform, "Title", font, 64f, keyColor);
            title.text = "CONTROLS";
            title.alignment = TextAlignmentOptions.Center;
            Place(title.rectTransform, new Vector2(0f, 400f), new Vector2(1400f, 100f));

            TextMeshProUGUI list = HudBuilder.MakeText(screen.transform, "List", font, 34f, textColor);
            list.text = BuildControlsList();
            list.alignment = TextAlignmentOptions.TopLeft;
            list.lineSpacing = 25f;

            // Each control stays on one line, so a long one can't break the two columns
            list.textWrappingMode = TextWrappingModes.NoWrap;
            Place(list.rectTransform, new Vector2(0f, -30f), new Vector2(1500f, 700f));

            TextMeshProUGUI footer = HudBuilder.MakeText(screen.transform, "Footer", font, 28f, textColor);
            footer.text = "Press <color=#" + ColorUtility.ToHtmlStringRGB(keyColor) + ">H</color> to go back to the game";
            footer.alignment = TextAlignmentOptions.Center;
            Place(footer.rectTransform, new Vector2(0f, -440f), new Vector2(1400f, 60f));

            screen.SetActive(false);
        }

        // Two columns: the action, then the key (lined up with <pos>)
        private string BuildControlsList()
        {
            string keyHex = ColorUtility.ToHtmlStringRGB(keyColor);
            System.Text.StringBuilder builder = new System.Text.StringBuilder();

            for (int i = 0; i < Controls.GetLength(0); i++)
            {
                builder.Append(Controls[i, 0]);
                builder.Append("<pos=48%><color=#").Append(keyHex).Append(">");
                builder.Append(Controls[i, 1]);
                builder.Append("</color>\n");
            }

            return builder.ToString();
        }

        private void BuildReminder()
        {
            if (reminderDuration <= 0f)
            {
                return;
            }

            Canvas canvas = HudBuilder.MakeCanvas(transform, "ControlsReminderCanvas", 6);
            reminderText = HudBuilder.MakeText(canvas.transform, "ControlsReminder", font, 30f, textColor);
            reminderText.text = "Press <color=#" + ColorUtility.ToHtmlStringRGB(keyColor) + ">H</color> for controls";
            reminderText.alignment = TextAlignmentOptions.TopRight;

            // Top right corner
            RectTransform rect = reminderText.rectTransform;
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-40f, -40f);
            rect.sizeDelta = new Vector2(600f, 60f);

            reminderTimer = reminderDuration;
        }

        private void UpdateReminder()
        {
            if (reminderText == null)
            {
                return;
            }

            // YP: Always on, so just make sure it is fully visible
            if (alwaysShowReminder)
            {
                reminderText.alpha = 1f;
                reminderText.gameObject.SetActive(true);
                return;
            }

            // Real time, so it still counts down if the game is paused
            reminderTimer -= Time.unscaledDeltaTime;

            // Fades out over the last second
            float alpha = Mathf.Clamp01(reminderTimer);
            reminderText.alpha = alpha;
            reminderText.gameObject.SetActive(alpha > 0f);
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // Centered on the screen, moved by offset
        private static void Place(RectTransform rect, Vector2 offset, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = offset;
            rect.sizeDelta = size;
        }
    }
}
