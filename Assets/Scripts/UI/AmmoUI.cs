using TMPro;
using UnityEngine;

namespace MagiciansForHire.UI
{
    // YP: Shows the ammo in the gun and the ammo in reserve while the player is holding a weapon.
    // YP: The text is made in the bottom right corner when the game starts.

    public class AmmoUI : MonoBehaviour
    {
        [Tooltip("AmmoUI::player: The player. Found automatically if left empty.")]
        [SerializeField] private PlayerControl player;

        [Tooltip("AmmoUI::font: Font for the ammo text. Uses the TextMeshPro default if left empty.")]
        [SerializeField] private TMP_FontAsset font;

        [SerializeField] private float fontSize = 34f;
        [SerializeField] private Color textColor = new Color(0.84f, 0.72f, 0.55f, 1f);

        [Tooltip("AmmoUI::emptyColor: Text color when the gun is empty.")]
        [SerializeField] private Color emptyColor = new Color(0.8f, 0.1f, 0.1f, 1f);

        [Tooltip("AmmoUI::screenOffset: How far (in pixels) the text is from the bottom right corner.")]
        [SerializeField] private Vector2 screenOffset = new Vector2(40f, 40f);

        private TextMeshProUGUI ammoText;

        private void Start()
        {
            if (player == null)
            {
                player = FindFirstObjectByType<PlayerControl>();
            }

            Canvas canvas = HudBuilder.MakeCanvas(transform, "AmmoCanvas", 5);
            ammoText = HudBuilder.MakeText(canvas.transform, "AmmoText", font, fontSize, textColor);
            ammoText.alignment = TextAlignmentOptions.BottomRight;

            // YP: Pin the text to the bottom right corner of the screen
            RectTransform rect = ammoText.rectTransform;
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-screenOffset.x, screenOffset.y);
            rect.sizeDelta = new Vector2(500f, 150f);

            ammoText.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (player == null || ammoText == null)
            {
                return;
            }

            bool hasWeapon = HasWeapon();
            ammoText.gameObject.SetActive(hasWeapon);

            if (!hasWeapon)
            {
                return;
            }

            string message = "Ammo  " + player.totalAmmo + " / " + player.magazineCapacity;
            message += "\nReserve  " + player.totalReserves;

            if (player.totalAmmo > 0)
            {
                ammoText.color = textColor;
            }
            else
            {
                ammoText.color = emptyColor;

                if (player.totalReserves > 0)
                {
                    message += "\nPress R to reload";
                }
            }

            ammoText.text = message;
        }

        // YP: The equipped gun gets parented to the weapon hold point, so anything there means we have a weapon
        private bool HasWeapon()
        {
            if (player.weaponHoldPoint == null)
            {
                return false;
            }

            return player.weaponHoldPoint.childCount > 0;
        }
    }
}
