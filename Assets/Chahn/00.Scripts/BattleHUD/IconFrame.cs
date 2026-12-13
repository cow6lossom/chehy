using UnityEngine;
using UnityEngine.UI;

namespace Chahn._00.Scripts.BattleHUD
{
    internal static class IconFrame
    {
        public static void Update(Image icon, Sprite sprite, ref Image frame)
        {
            bool visible = icon.sprite != null && sprite != null;
            if (visible && frame == null)
            {
                var frameObject = new GameObject("Icon Frame", typeof(RectTransform), typeof(Image));
                frame = frameObject.GetComponent<Image>();
                RectTransform rect = frame.rectTransform;
                rect.SetParent(icon.rectTransform, false);
                // Give the circular rim clearance around the icon artwork.
                rect.anchorMin = new Vector2(-0.2f, -0.2f);
                rect.anchorMax = new Vector2(1.2f, 1.2f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                frame.raycastTarget = false;
                frame.preserveAspect = true;
            }

            if (frame != null)
            {
                frame.sprite = sprite;
                frame.enabled = visible;
            }
        }
    }
}
