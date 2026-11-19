using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MagiciansForHire.UI
{
    // YP: Small helpers to build simple UI from code, so that nothing has to be set up by hand in the scene
    public static class HudBuilder
    {
        // YP: Makes a canvas that draws on top of the game. A higher sorting order draws on top of lower ones.
        public static Canvas MakeCanvas(Transform parent, string name, int sortingOrder)
        {
            GameObject canvasObject = new GameObject(name);
            canvasObject.transform.SetParent(parent, false);

            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            // YP: Same settings as the main HUD canvas, so sizes look the same on any screen
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            return canvas;
        }

        // YP: Makes a text object. It ignores the mouse so it never blocks clicks on the inventory.
        public static TextMeshProUGUI MakeText(Transform parent, string name, TMP_FontAsset font, float fontSize, Color color)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                text.font = font;
            }
            text.fontSize = fontSize;
            text.color = color;
            text.raycastTarget = false;

            return text;
        }
    }
}
