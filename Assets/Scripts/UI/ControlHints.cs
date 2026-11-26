using MagiciansForHire.Items;
using TMPro;
using UnityEngine;

namespace MagiciansForHire.UI
{
    // Short tips that pop up the FIRST time the player does something that needs an extra step,
    // so they learn the controls right when they need them:
    //   - picks up a gun:   how to equip it (I, then drag it into the Weapon slot)
    //   - equips a gun:     how to shoot and reload
    //   - picks up a herb:  how to use it (I, then drag it into the Healing Item slot)
    //   - picks up a key:   how to unlock a door (K at the lock)
    // Each tip only shows once per playthrough.
    //
    // Built in code when the game starts, so it only needs to be on the Player.

    public class ControlHints : MonoBehaviour
    {
        [Tooltip("The player. Found automatically if left empty.")]
        [SerializeField] private PlayerControl player;

        [Header("Look")]
        [Tooltip("Font for the tips. Uses the game's typewriter font if it can find it, otherwise the TextMeshPro default.")]
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private float fontSize = 40f;
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);
        [Tooltip("Color of the key names in the tip.")]
        [SerializeField] private Color keyColor = new Color(1f, 0.92f, 0.75f, 1f);

        [Header("Timing")]
        [Tooltip("Seconds each tip stays on screen (it fades out over the last second).")]
        [SerializeField, Min(1f)] private float tipDuration = 8f;

        private const string TypewriterFontPath = "Fonts & Materials/SpecialElite-Regular SDF";

        private TextMeshProUGUI tipText;
        private float tipTimer;

        // Which tips have already been shown this playthrough
        private bool shownWeaponTip;
        private bool shownShootTip;
        private bool shownHerbTip;
        private bool shownKeyTip;

        private void Start()
        {
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerControl>();
            }

            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>(TypewriterFontPath);
            }

            BuildTipText();
        }

        private void OnEnable()
        {
            ItemInteract.ItemPickedUp += OnItemPickedUp;
            KeyPickup.KeyCollected += OnKeyCollected;
        }

        private void OnDisable()
        {
            ItemInteract.ItemPickedUp -= OnItemPickedUp;
            KeyPickup.KeyCollected -= OnKeyCollected;
        }

        private void Update()
        {
            // Once they've equipped a gun for the first time, explain shooting
            if (!shownShootTip && player != null && player.HasEquippedWeapon)
            {
                shownShootTip = true;
                ShowTip("<k>Left Click</k> to shoot.   Tap <k>R</k> to reload.");
            }

            if (tipText == null || tipTimer <= 0f)
            {
                return;
            }

            // Real time, so tips don't freeze while the inventory has the game paused
            tipTimer -= Time.unscaledDeltaTime;

            // Fades out over the last second
            float alpha = Mathf.Clamp01(tipTimer);
            tipText.alpha = alpha;
            tipText.gameObject.SetActive(alpha > 0f);
        }

        private void OnItemPickedUp(string itemName)
        {
            if (string.IsNullOrEmpty(itemName))
            {
                return;
            }

            if (IsWeapon(itemName))
            {
                if (!shownWeaponTip)
                {
                    shownWeaponTip = true;
                    ShowTip("Press <k>I</k> to open your inventory, then drag the " + itemName + " into the <k>Weapon</k> slot to equip it.");
                }
            }
            else if (IsHealingItem(itemName))
            {
                if (!shownHerbTip)
                {
                    shownHerbTip = true;
                    ShowTip("Press <k>I</k> to open your inventory, then drag the " + itemName + " into the <k>Healing Item</k> slot to use it.");
                }
            }
        }

        private void OnKeyCollected(string keyName)
        {
            if (shownKeyTip)
            {
                return;
            }

            shownKeyTip = true;
            ShowTip("Walk up to a locked door's lock and press <k>K</k> to use your key.");
        }

        // Item names come from the ItemBase assets (Shotgun, Revolver, Green/Red/Blue Healing Item, First Aid)
        private static bool IsWeapon(string itemName)
        {
            return itemName.Contains("Shotgun") || itemName.Contains("Revolver") || itemName.Contains("Gun");
        }

        private static bool IsHealingItem(string itemName)
        {
            return itemName.Contains("Healing") || itemName.Contains("Herb") || itemName.Contains("First Aid");
        }

        // <k>...</k> in the message = a key name, shown in the key color
        private void ShowTip(string message)
        {
            if (tipText == null)
            {
                return;
            }

            string keyHex = ColorUtility.ToHtmlStringRGB(keyColor);
            tipText.text = message.Replace("<k>", "<color=#" + keyHex + ">").Replace("</k>", "</color>");
            tipText.alpha = 1f;
            tipText.gameObject.SetActive(true);
            tipTimer = tipDuration;
        }

        private void BuildTipText()
        {
            Canvas canvas = HudBuilder.MakeCanvas(transform, "ControlHintsCanvas", 7);
            tipText = HudBuilder.MakeText(canvas.transform, "ControlHint", font, fontSize, textColor);
            tipText.alignment = TextAlignmentOptions.Bottom;
            tipText.textWrappingMode = TextWrappingModes.Normal;

            // Bottom middle of the screen, above the health bar
            // YP: Moved up and made bigger after playtesting, players said the tips were too low and small.
            // It sits just above the door/key notification panel.
            RectTransform rect = tipText.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 340f);
            rect.sizeDelta = new Vector2(1500f, 180f);

            tipText.gameObject.SetActive(false);
        }
    }
}
