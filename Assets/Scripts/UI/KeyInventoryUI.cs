using System.Collections.Generic;
using MagiciansForHire.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MagiciansForHire.UI
{
    // YP: A "Keys" box that shows up with the inventory and lists every key the player has picked up.
    // YP: Keys don't go in the inventory grid, so playtesters couldn't remember which keys they had.
    // YP: Built in code when the game starts (like AmmoUI), so it only needs to be on the Player.

    public class KeyInventoryUI : MonoBehaviour
    {
        [Tooltip("KeyInventoryUI::player: The player. Found automatically if left empty.")]
        [SerializeField] private PlayerControl player;

        [Header("Look")]
        [Tooltip("KeyInventoryUI::font: Font for the box. Uses the game's typewriter font if it can find it, otherwise the TextMeshPro default.")]
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private float titleFontSize = 34f;
        [SerializeField] private float fontSize = 28f;
        [SerializeField] private Color titleColor = new Color(1f, 0.92f, 0.75f, 1f);
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);
        [SerializeField] private Color backgroundColor = new Color(0.05f, 0.04f, 0.04f, 0.9f);

        [Header("Position")]
        [Tooltip("KeyInventoryUI::boxPosition: Where the top left corner of the box goes, measured from the top left of the screen (1920 x 1080). By default it sits under the item grid.")]
        [SerializeField] private Vector2 boxPosition = new Vector2(32f, -420f);
        [SerializeField] private Vector2 boxSize = new Vector2(875f, 320f);

        private const string TypewriterFontPath = "Fonts & Materials/SpecialElite-Regular SDF";
        private const float Padding = 20f;
        private const float TitleHeight = 50f;

        private GameObject box;
        private TextMeshProUGUI listText;

        // YP: How many keys the list was last built with, so we only rebuild it when a new key is picked up
        private int shownKeyCount = -1;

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

            BuildBox();
        }

        private void Update()
        {
            if (box == null)
            {
                return;
            }

            // YP: Only show the box while the inventory is open
            bool inventoryOpen = player != null && player.IsInventoryOpen;
            if (box.activeSelf != inventoryOpen)
            {
                box.SetActive(inventoryOpen);
            }

            if (inventoryOpen)
            {
                RefreshList();
            }
        }

        private void RefreshList()
        {
            if (KeyPickup.CollectedKeyCount == shownKeyCount)
            {
                return;
            }

            shownKeyCount = KeyPickup.CollectedKeyCount;

            if (shownKeyCount == 0)
            {
                listText.text = "No keys yet.";
                return;
            }

            List<string> keyNames = KeyPickup.GetCollectedKeyNames();
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            foreach (string keyName in keyNames)
            {
                builder.Append("- ").Append(keyName).Append("\n");
            }

            listText.text = builder.ToString();
        }

        // ---------- Building the UI ----------

        private void BuildBox()
        {
            // YP: Sorting order 8 draws it on top of the inventory (0) and the control tips (7)
            Canvas canvas = HudBuilder.MakeCanvas(transform, "KeyInventoryCanvas", 8);

            // YP: Dark background box, pinned to the top left of the screen
            box = new GameObject("KeysBox");
            box.transform.SetParent(canvas.transform, false);
            Image background = box.AddComponent<Image>();
            background.color = backgroundColor;

            // YP: It doesn't block clicks, so dragging items in the inventory still works
            background.raycastTarget = false;

            RectTransform boxRect = background.rectTransform;
            boxRect.anchorMin = new Vector2(0f, 1f);
            boxRect.anchorMax = new Vector2(0f, 1f);
            boxRect.pivot = new Vector2(0f, 1f);
            boxRect.anchoredPosition = boxPosition;
            boxRect.sizeDelta = boxSize;

            TextMeshProUGUI title = HudBuilder.MakeText(box.transform, "Title", font, titleFontSize, titleColor);
            title.text = "KEYS";
            title.alignment = TextAlignmentOptions.TopLeft;
            PlaceInBox(title.rectTransform, Padding, TitleHeight);

            listText = HudBuilder.MakeText(box.transform, "KeyList", font, fontSize, textColor);
            listText.alignment = TextAlignmentOptions.TopLeft;
            listText.textWrappingMode = TextWrappingModes.Normal;

            // YP: Shrinks the text if the player has a lot of keys, so the list never spills out of the box
            listText.enableAutoSizing = true;
            listText.fontSizeMin = 16f;
            listText.fontSizeMax = fontSize;
            PlaceInBox(listText.rectTransform, Padding + TitleHeight, boxSize.y - TitleHeight - Padding * 2f);

            box.SetActive(false);
        }

        // YP: Stretches across the box (minus padding), starting "top" pixels down from the top of the box
        private void PlaceInBox(RectTransform rect, float top, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -top);
            rect.sizeDelta = new Vector2(-Padding * 2f, height);
        }
    }
}
