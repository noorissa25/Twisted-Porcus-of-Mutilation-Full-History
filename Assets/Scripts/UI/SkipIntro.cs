using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace MagiciansForHire.UI
{
    // YP: Lets the player skip the intro video by holding Escape (or B / Circle on a controller) for a few seconds.
    // YP: Shows "Hold ESC to skip" in the corner with a bar that fills up while the key is held.
    // YP: Holding instead of tapping means nobody skips it by accident.
    // YP: Built in code when the scene starts (like AmmoUI). Put this on the same object as the Video Player.

    public class SkipIntro : MonoBehaviour
    {
        [Tooltip("SkipIntro::videoPlayer: The intro video. Found on this object if left empty.")]
        [SerializeField] private VideoPlayer videoPlayer;

        [Tooltip("SkipIntro::sceneToLoad: The scene to go to when the intro is skipped. Should match the one in Timer.")]
        [SerializeField] private string sceneToLoad = "LockerRoom";

        [Tooltip("SkipIntro::holdDuration: Seconds the player has to hold Escape to skip.")]
        [SerializeField, Min(0.1f)] private float holdDuration = 3f;

        [Header("Look")]
        [Tooltip("SkipIntro::font: Font for the prompt. Uses the game's typewriter font if it can find it, otherwise the TextMeshPro default.")]
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private float fontSize = 30f;
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);
        [SerializeField] private Color keyColor = new Color(1f, 0.92f, 0.75f, 1f);
        [SerializeField] private Color barColor = new Color(1f, 0.92f, 0.75f, 1f);
        [SerializeField] private Color barBackgroundColor = new Color(0f, 0f, 0f, 0.6f);

        private const string TypewriterFontPath = "Fonts & Materials/SpecialElite-Regular SDF";
        private const float BarWidth = 300f;
        private const float BarHeight = 8f;

        private RectTransform barFill;
        private float holdTimer;
        private bool skipped;

        private void Start()
        {
            if (videoPlayer == null)
            {
                videoPlayer = GetComponent<VideoPlayer>();
            }

            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>(TypewriterFontPath);
            }

            BuildPrompt();
        }

        private void Update()
        {
            if (skipped)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            bool holding =
                (keyboard != null && keyboard.escapeKey.isPressed) ||
                (gamepad != null && gamepad.buttonEast.isPressed);

            // YP: Count up while held. Letting go starts it over.
            if (holding)
            {
                holdTimer += Time.unscaledDeltaTime;
            }
            else
            {
                holdTimer = 0f;
            }

            UpdateBar();

            if (holdTimer >= holdDuration)
            {
                Skip();
            }
        }

        private void Skip()
        {
            skipped = true;

            // YP: The video plays its own sound, so stopping the video stops the audio too
            if (videoPlayer != null)
            {
                videoPlayer.Stop();
            }

            SceneManager.LoadScene(sceneToLoad);
        }

        private void UpdateBar()
        {
            if (barFill == null)
            {
                return;
            }

            float progress = Mathf.Clamp01(holdTimer / holdDuration);
            barFill.anchorMax = new Vector2(progress, 1f);
        }

        // ---------- Building the UI ----------

        private void BuildPrompt()
        {
            Canvas canvas = HudBuilder.MakeCanvas(transform, "SkipIntroCanvas", 20);

            TextMeshProUGUI prompt = HudBuilder.MakeText(canvas.transform, "SkipPrompt", font, fontSize, textColor);
            prompt.text = "Hold <color=#" + ColorUtility.ToHtmlStringRGB(keyColor) + ">ESC</color> to skip";
            prompt.alignment = TextAlignmentOptions.BottomRight;
            prompt.textWrappingMode = TextWrappingModes.NoWrap;

            // YP: Bottom right corner, with the bar just under the text
            RectTransform promptRect = prompt.rectTransform;
            promptRect.anchorMin = new Vector2(1f, 0f);
            promptRect.anchorMax = new Vector2(1f, 0f);
            promptRect.pivot = new Vector2(1f, 0f);
            promptRect.anchoredPosition = new Vector2(-40f, 60f);
            promptRect.sizeDelta = new Vector2(BarWidth + 200f, 50f);

            RectTransform barBackground = CreateImage("SkipBar", canvas.transform, barBackgroundColor);
            barBackground.anchorMin = new Vector2(1f, 0f);
            barBackground.anchorMax = new Vector2(1f, 0f);
            barBackground.pivot = new Vector2(1f, 0f);
            barBackground.anchoredPosition = new Vector2(-40f, 40f);
            barBackground.sizeDelta = new Vector2(BarWidth, BarHeight);

            // YP: The fill grows from the left as Escape is held
            barFill = CreateImage("Fill", barBackground, barColor);
            barFill.anchorMin = Vector2.zero;
            barFill.anchorMax = new Vector2(0f, 1f);
            barFill.pivot = new Vector2(0f, 0.5f);
            barFill.offsetMin = Vector2.zero;
            barFill.offsetMax = Vector2.zero;
        }

        // YP: makes a plain colored rectangle under parent
        private RectTransform CreateImage(string objectName, Transform parent, Color color)
        {
            GameObject imageObject = new GameObject(objectName, typeof(RectTransform));
            imageObject.transform.SetParent(parent, false);

            Image image = imageObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;

            return (RectTransform)imageObject.transform;
        }
    }
}
