using UnityEngine;
using UnityEngine.UI;

namespace MagiciansForHire.UI
{
    // YP: Tints the edges of the screen. Red when the player gets hurt, green while the player is healing.
    // YP: It only watches the player's health, so PlayerHealth doesn't need to change.

    public class ScreenEdgeFlash : MonoBehaviour
    {
        [Tooltip("ScreenEdgeFlash::playerHealth: The player's health. Found automatically if left empty.")]
        [SerializeField] private PlayerHealth playerHealth;

        [Header("Damage (red)")]
        [SerializeField] private Color damageColor = new Color(0.75f, 0f, 0f, 1f);

        [Tooltip("ScreenEdgeFlash::damageStrength: How strong the red gets right after a hit (0 to 1).")]
        [SerializeField, Range(0f, 1f)] private float damageStrength = 0.6f;

        [Tooltip("ScreenEdgeFlash::damageFadeTime: Seconds for the red to fade away.")]
        [SerializeField, Min(0.05f)] private float damageFadeTime = 0.8f;

        [Header("Healing (green)")]
        [SerializeField] private Color healColor = new Color(0.1f, 0.75f, 0.2f, 1f);

        [Tooltip("ScreenEdgeFlash::healStrength: How strong the green gets while healing (0 to 1).")]
        [SerializeField, Range(0f, 1f)] private float healStrength = 0.3f;

        [Tooltip("ScreenEdgeFlash::healFadeTime: Seconds for the green to fade in and out.")]
        [SerializeField, Min(0.05f)] private float healFadeTime = 0.75f;

        [Header("Look")]
        [Tooltip("ScreenEdgeFlash::edgeSize: How far in from the edges the tint reaches. Bigger = more of the screen.")]
        [SerializeField, Range(0.1f, 0.9f)] private float edgeSize = 0.45f;

        private Image damageImage;
        private Image healImage;
        private float damageAmount;
        private float healAmount;
        private float lastHealth;

        private void Start()
        {
            if (playerHealth == null)
            {
                playerHealth = FindFirstObjectByType<PlayerHealth>();
            }

            if (playerHealth != null)
            {
                lastHealth = playerHealth.CurrentHealth;
            }

            // YP: Sorting order -1 keeps the tint behind the health bar and the inventory
            Canvas canvas = HudBuilder.MakeCanvas(transform, "ScreenEdgeCanvas", -1);
            Sprite edgeSprite = MakeEdgeSprite();
            damageImage = MakeEdgeImage(canvas.transform, "DamageEdges", edgeSprite);
            healImage = MakeEdgeImage(canvas.transform, "HealEdges", edgeSprite);

            SetTint(damageImage, damageColor, 0f);
            SetTint(healImage, healColor, 0f);
        }

        private void Update()
        {
            if (playerHealth == null)
            {
                return;
            }

            // YP: Compare the health to last frame to see if the player got hurt or is healing
            float health = playerHealth.CurrentHealth;
            bool isHealing = false;

            if (health < lastHealth)
            {
                damageAmount = 1f;
            }
            else if (health > lastHealth)
            {
                isHealing = true;
            }

            lastHealth = health;

            // YP: Red pops in right away and fades out. Green fades in while healing and fades out after.
            damageAmount = Mathf.MoveTowards(damageAmount, 0f, Time.deltaTime / damageFadeTime);

            float healTarget = 0f;
            if (isHealing)
            {
                healTarget = 1f;
            }
            healAmount = Mathf.MoveTowards(healAmount, healTarget, Time.deltaTime / healFadeTime);

            SetTint(damageImage, damageColor, damageAmount * damageStrength);
            SetTint(healImage, healColor, healAmount * healStrength);
        }

        private Image MakeEdgeImage(Transform parent, string name, Sprite sprite)
        {
            GameObject imageObject = new GameObject(name);
            imageObject.transform.SetParent(parent, false);

            Image image = imageObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;

            // YP: Stretch it over the whole screen
            RectTransform rect = image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            return image;
        }

        private void SetTint(Image image, Color color, float alpha)
        {
            color.a = alpha;
            image.color = color;
            image.enabled = alpha > 0.001f;
        }

        // YP: Builds a white picture that is see-through in the middle and solid at the edges
        private Sprite MakeEdgeSprite()
        {
            int size = 128;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // YP: u and v go from -1 to 1, so (0, 0) is the middle of the screen
                    float u = (x / (size - 1f)) * 2f - 1f;
                    float v = (y / (size - 1f)) * 2f - 1f;
                    float distance = Mathf.Sqrt(u * u + v * v);

                    float alpha = Mathf.InverseLerp(1f - edgeSize, 1f, distance);
                    alpha = alpha * alpha;

                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}
