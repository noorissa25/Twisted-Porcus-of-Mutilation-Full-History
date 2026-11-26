using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MagiciansForHire.Enemies
{
    // YP: Added this within the namespace so if someone adds a global class called "Health", this will still resolve to our class
    // instead of switching silently.
    using MagiciansForHire.Combat;

    // YP: A red banner that floats over a boss's head with its name (like "Dr. Halloway"), and a thin health bar under the name.
    // Added to the bosses root object. Also used on the Long Neck Monster so players can see its health.

    [DisallowMultipleComponent]
    public class BossNameBanner : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] private string bossName = "Dr. Halloway";
        [SerializeField] private Color textColor = Color.white;

        [Header("Banner")]
        [SerializeField] private Color bannerColor = new Color(0.62f, 0.02f, 0.02f, 0.92f);
        [SerializeField] private Color borderColor = new Color(0.12f, 0f, 0f, 1f);
        [Tooltip("How high above the boss's feet the banner floats (meters).")]
        [SerializeField, Min(0f)] private float height = 2.7f;
        [Tooltip("Width of the banner (meters).")]
        [SerializeField, Min(0.1f)] private float width = 1.8f;

        [Header("Health bar")]
        [SerializeField] private bool showHealthBar = true;
        [SerializeField] private Color healthColor = new Color(1f, 0.82f, 0.2f, 1f);
        [SerializeField] private Color missingHealthColor = new Color(0.08f, 0f, 0f, 1f);

        [Header("Follow the head")]
        [Tooltip("YP: Float the banner above the head bone instead of at a fixed height. Good for monsters with long necks (like the Long Neck Monster), since the head moves around.")]
        [SerializeField] private bool followHead = false;
        [Tooltip("YP: How far above the head bone the banner floats (meters). Only used when followHead is on.")]
        [SerializeField, Min(0f)] private float heightAboveHead = 0.6f;

        // The canvas is laid out in "pixels" and then scaled down, 100 pixels = 1 meter.
        // Building it at a bigger size and shrinking it keeps the text sharp.
        private const float PixelsPerMeter = 100f;
        private const float NameHeight = 34f;
        private const float HealthBarHeight = 7f;
        private const float Border = 3f;
        private const float FontSize = 24f;

        private Health health;
        private Transform banner;
        private RectTransform healthFill;
        private Camera viewCamera;
        private Transform headBone;

        private void Awake()
        {
            health = GetComponentInParent<Health>();
            BuildBanner();

            if (followHead)
            {
                headBone = FindHeadBone();
            }
        }

        private void LateUpdate()
        {
            // YP: Once the boss is dead we do not need the banner anymroe
            if (health != null && health.IsDead)
            {
                banner.gameObject.SetActive(false);
                return;
            }

            FollowHead();
            FaceCamera();
            UpdateHealthBar();
        }

        // YP: Keep the banner above the head. If there is no head bone it just stays at the fixed height.
        private void FollowHead()
        {
            if (headBone == null)
            {
                return;
            }

            banner.position = headBone.position + Vector3.up * heightAboveHead;
        }

        // YP: Humanoid rigs can just ask the Animator for the head. Otherwise look for a bone that ends with "Head".
        private Transform FindHeadBone()
        {
            Animator animator = GetComponentInChildren<Animator>();
            if (animator != null && animator.isHuman)
            {
                Transform bone = animator.GetBoneTransform(HumanBodyBones.Head);
                if (bone != null)
                {
                    return bone;
                }
            }

            foreach (Transform child in GetComponentsInChildren<Transform>())
            {
                if (child.name.EndsWith("Head"))
                {
                    return child;
                }
            }

            Debug.LogWarning("BossNameBanner: could not find a head bone on " + gameObject.name + ", using the fixed height instead.");
            return null;
        }

        
        // YP: The world space canvas has to point away from the camera since it is read from the backside
        private void FaceCamera()
        {
            if (viewCamera == null || !viewCamera.isActiveAndEnabled)
            {
                viewCamera = Camera.main;
            }

            if (viewCamera == null)
            {
                return;
            }

            Vector3 awayFromCamera = banner.position - viewCamera.transform.position;
            if (awayFromCamera.sqrMagnitude < 0.0001f)
            {
                return;
            }

            banner.rotation = Quaternion.LookRotation(awayFromCamera, Vector3.up);
        }

        private void UpdateHealthBar()
        {
            if (healthFill == null || health == null)
            {
                return;
            }

            // YP: Shrink the fill from the right side as the boss loses health
            healthFill.anchorMax = new Vector2(health.Normalized, 1f);
        }

        // YP: building the banner in the order of NameBanner, Border, Background & Healthbar, Name & Fill
        private void BuildBanner()
        {
            float pixelWidth = width * PixelsPerMeter;
            float pixelHeight = NameHeight + Border * 2f;
            if (showHealthBar)
            {
                pixelHeight = pixelHeight + HealthBarHeight + Border;
            }

            // YP: The canvas, floating above the head of the boss
            GameObject canvasObject = new GameObject("NameBanner", typeof(RectTransform));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = Vector3.up * height;
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform canvasRect = (RectTransform)canvasObject.transform;
            canvasRect.sizeDelta = new Vector2(pixelWidth, pixelHeight);
            canvasRect.localScale = Vector3.one / PixelsPerMeter;
            banner = canvasObject.transform;

            // YP: Add a dark border around the whole banner
            RectTransform borderRect = CreateImage("Border", canvasRect, borderColor);
            Stretch(borderRect, 0f, 0f, 0f, 0f);

            // YP: Add a red background behind the name
            RectTransform background = CreateImage("Background", borderRect, bannerColor);
            float nameBottom = Border;
            if (showHealthBar)
            {
                nameBottom = Border + HealthBarHeight + Border;
            }
            Stretch(background, Border, Border, Border, nameBottom);

            // YP: boss name
            GameObject nameObject = new GameObject("Name", typeof(RectTransform));
            nameObject.transform.SetParent(background, false);
            TextMeshProUGUI nameText = nameObject.AddComponent<TextMeshProUGUI>();
            nameText.text = bossName;
            nameText.color = textColor;
            nameText.fontSize = FontSize;
            nameText.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            nameText.characterSpacing = 6f;
            nameText.alignment = TextAlignmentOptions.Center;
            nameText.textWrappingMode = TextWrappingModes.NoWrap;
            nameText.raycastTarget = false;
            Stretch((RectTransform)nameObject.transform, 0f, 0f, 0f, 0f);

            if (showHealthBar)
            {
                RectTransform healthBar = CreateImage("HealthBar", borderRect, missingHealthColor);
                Stretch(healthBar, Border, Border, Border, Border);
                // YP: Pin it to the bottom of the border. Need to be HealthBarHeight tall
                healthBar.anchorMax = new Vector2(1f, 0f);
                healthBar.sizeDelta = new Vector2(-Border * 2f, HealthBarHeight);
                healthBar.pivot = new Vector2(0.5f, 0f);
                healthBar.anchoredPosition = new Vector2(0f, Border);

                healthFill = CreateImage("Fill", healthBar, healthColor);
                Stretch(healthFill, 0f, 0f, 0f, 0f);
            }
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

        // YP: Fills the parent, leaving a gap on each side
        private static void Stretch(RectTransform rect, float left, float right, float top, float bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }
    }
}
