using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MagiciansForHire.UI
{
    // A Game Over screen that matches the start screen, instead of the plain black "Game Over" panel.
    //
    // When the player dies:
    //   1. The title art from the start screen fades in behind a dark red haze
    //   2. "YOU DIED" fades in and settles into place, with a short line underneath
    //   3. Then the buttons appear: Try Again, Main Menu, Quit (styled like the start screen's Start button)
    // The buttons only show up after a moment, so a panicked click right as you die doesn't restart by accident.
    //
    // Everything is built in code when the game starts (like ControlsScreen), so nothing has to be set up
    // in the scene. Just put this on the Player. PlayerHealth still decides WHEN it shows:
    // this hands PlayerHealth our screen to turn on, in place of the old one.

    public class GameOverScreen : MonoBehaviour
    {
        [Tooltip("The player's health. Found automatically if left empty.")]
        [SerializeField] private PlayerHealth playerHealth;

        [Header("Look")]
        [Tooltip("Picture behind everything. Use the start screen's title art so the two screens match.")]
        [SerializeField] private Sprite backgroundArt;
        [Tooltip("Tints the picture. Dark red makes it feel like the hospital won.")]
        [SerializeField] private Color artTint = new Color(0.55f, 0.18f, 0.18f, 1f);
        [Tooltip("Font for the text. Uses the game's typewriter font if it can find it, otherwise the TextMeshPro default.")]
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Color titleColor = new Color(0.75f, 0.05f, 0.05f, 1f);
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);
        [SerializeField] private string title = "YOU DIED";
        [SerializeField] private string subtitle = "The hospital claims another patient...";

        [Header("Buttons (same colors as the start screen)")]
        [SerializeField] private Color buttonColor = new Color(0.08235294f, 0.14117648f, 0.18039216f, 0.95f);
        [SerializeField] private Color buttonHoverColor = new Color(0.2f, 0.32f, 0.4f, 1f);
        [SerializeField] private Color buttonTextColor = new Color(0.8862745f, 0.9098039f, 0.92941177f, 1f);
        [Tooltip("Scene the Main Menu button goes to.")]
        [SerializeField] private string mainMenuScene = "StartMenu";

        [Header("Timing (real seconds, the game is paused)")]
        [SerializeField, Min(0.1f)] private float fadeInDuration = 1.2f;
        [Tooltip("When the buttons show up, counted from the moment the screen appears.")]
        [SerializeField, Min(0f)] private float buttonsDelay = 1.6f;

        [Header("Sound")]
        [Tooltip("Optional sting that plays when the screen appears.")]
        [SerializeField] private AudioClip stingSound;
        [SerializeField, Range(0f, 1f)] private float stingVolume = 0.8f;
        [SerializeField, Range(0.3f, 1.5f)] private float stingPitch = 0.5f;

        private const string TypewriterFontPath = "Fonts & Materials/SpecialElite-Regular SDF";

        private GameObject screen;
        private Image art;
        private Image haze;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI subtitleText;
        private CanvasGroup buttons;
        private AudioSource stingAudio;

        private bool showing;
        private float showTimer;

        // So other menus (pause, controls) don't open on top of it and unpause the game
        public static bool IsShowing { get; private set; }

        private void Start()
        {
            if (playerHealth == null)
            {
                playerHealth = GetComponentInParent<PlayerHealth>();
            }
            if (playerHealth == null)
            {
                playerHealth = FindFirstObjectByType<PlayerHealth>();
            }

            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>(TypewriterFontPath);
            }

            BuildScreen();

            if (playerHealth != null)
            {
                // PlayerHealth turns this on when the player dies (after the death animation)
                playerHealth.gameOverScreen = screen;
            }
            else
            {
                Debug.LogWarning($"{name}: GameOverScreen couldn't find PlayerHealth, so it will never show.", this);
            }
        }

        private void OnDestroy()
        {
            // Static, so reset it when the scene reloads after Try Again
            IsShowing = false;
        }

        private void Update()
        {
            if (screen == null)
            {
                return;
            }

            if (!showing && screen.activeSelf)
            {
                BeginShowing();
            }

            if (showing)
            {
                Animate();
            }
        }

        private void BeginShowing()
        {
            showing = true;
            IsShowing = true;
            showTimer = 0f;

            // Make sure the mouse can click the buttons
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (stingSound != null)
            {
                stingAudio.pitch = stingPitch;
                stingAudio.PlayOneShot(stingSound, stingVolume);
            }
        }

        // Runs on real time, because the game is paused (timeScale 0) behind this screen
        private void Animate()
        {
            showTimer += Time.unscaledDeltaTime;

            float fade = Smooth(showTimer / fadeInDuration);
            art.color = new Color(artTint.r, artTint.g, artTint.b, fade);
            haze.color = new Color(0f, 0f, 0f, 0.55f * fade);

            // The title starts a little big and settles into place
            float titleFade = Smooth((showTimer - 0.2f) / fadeInDuration);
            titleText.alpha = titleFade;
            titleText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.15f, 1f, titleFade);

            subtitleText.alpha = Smooth((showTimer - 0.8f) / 0.8f);

            float buttonsFade = Smooth((showTimer - buttonsDelay) / 0.5f);
            buttons.alpha = buttonsFade;
            buttons.interactable = buttonsFade > 0.5f;
            buttons.blocksRaycasts = buttons.interactable;
        }

        private static float Smooth(float t)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
        }

        // ---------- Buttons ----------

        private void TryAgain()
        {
            IsShowing = false;
            if (playerHealth != null)
            {
                playerHealth.RestartGame();
            }
            else
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void MainMenu()
        {
            IsShowing = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuScene);
        }

        private void Quit()
        {
            Application.Quit();
        }

        // ---------- Building the UI ----------

        private void BuildScreen()
        {
            // Sorting order 60 so it draws on top of everything else, the controls screen included
            Canvas canvas = HudBuilder.MakeCanvas(transform, "GameOverCanvas", 60);

            // HudBuilder's canvases are display only. The buttons need this to be clickable.
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            screen = new GameObject("GameOverScreen");
            screen.transform.SetParent(canvas.transform, false);
            Image blackout = screen.AddComponent<Image>();
            blackout.color = Color.black;
            Stretch(blackout.rectTransform);

            art = MakeImage(screen.transform, "Art", backgroundArt);
            art.preserveAspect = false;
            haze = MakeImage(screen.transform, "Haze", null);

            titleText = HudBuilder.MakeText(screen.transform, "Title", font, 150f, titleColor);
            titleText.text = title;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.characterSpacing = 12f;
            titleText.fontStyle = FontStyles.Bold;
            Place(titleText.rectTransform, new Vector2(0f, 170f), new Vector2(1600f, 220f));

            subtitleText = HudBuilder.MakeText(screen.transform, "Subtitle", font, 40f, textColor);
            subtitleText.text = subtitle;
            subtitleText.alignment = TextAlignmentOptions.Center;
            Place(subtitleText.rectTransform, new Vector2(0f, 40f), new Vector2(1600f, 70f));

            GameObject buttonRow = new GameObject("Buttons", typeof(RectTransform));
            buttonRow.transform.SetParent(screen.transform, false);
            Place((RectTransform)buttonRow.transform, new Vector2(0f, -200f), new Vector2(500f, 330f));
            buttons = buttonRow.AddComponent<CanvasGroup>();

            MakeButton(buttonRow.transform, "Try Again", new Vector2(0f, 110f), TryAgain);
            MakeButton(buttonRow.transform, "Main Menu", new Vector2(0f, 0f), MainMenu);
            MakeButton(buttonRow.transform, "Quit", new Vector2(0f, -110f), Quit);

            // Plays even while the game is paused
            stingAudio = canvas.gameObject.AddComponent<AudioSource>();
            stingAudio.playOnAwake = false;
            stingAudio.spatialBlend = 0f;
            stingAudio.ignoreListenerPause = true;

            screen.SetActive(false);
        }

        private Image MakeImage(Transform parent, string objectName, Sprite sprite)
        {
            GameObject imageObject = new GameObject(objectName);
            imageObject.transform.SetParent(parent, false);
            Image image = imageObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = new Color(0f, 0f, 0f, 0f);
            image.raycastTarget = false;
            Stretch(image.rectTransform);
            return image;
        }

        private void MakeButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = new GameObject(label + " Button");
            buttonObject.transform.SetParent(parent, false);

            Image background = buttonObject.AddComponent<Image>();
            background.color = Color.white;
            Place(background.rectTransform, position, new Vector2(500f, 90f));

            Button button = buttonObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = buttonColor;
            colors.highlightedColor = buttonHoverColor;
            colors.selectedColor = buttonColor;
            colors.pressedColor = buttonHoverColor * 0.8f;
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            button.onClick.AddListener(onClick);

            TextMeshProUGUI text = HudBuilder.MakeText(buttonObject.transform, "Label", font, 38f, buttonTextColor);
            text.text = label;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            Stretch(text.rectTransform);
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
