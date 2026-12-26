// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Piezas sueltas de uGUI (objetos VFXF_…) que arma la vista. Sin estado.</summary>
    internal static class OptionsUi
    {
        public static RectTransform MakeRect(string name, Transform parent)
        {
            var go = new GameObject("VFXF_" + name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static void Stretch(RectTransform rt, float left = 0f, float bottom = 0f, float right = 0f, float top = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static Image MakeImage(string name, Transform parent, Color color, Sprite sprite, bool raycast)
        {
            RectTransform rt = MakeRect(name, parent);
            Image image = rt.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycast;
            if (sprite != null)
            {
                image.sprite = sprite;
                image.type = UnityEngine.UI.Image.Type.Sliced;
            }

            return image;
        }

        public static Text MakeText(string name, Transform parent, OptionsStyle style, string text, int size, TextAnchor anchor, Color color,
            bool bold = false, bool bestFit = false)
        {
            RectTransform rt = MakeRect(name, parent);
            Text label = rt.gameObject.AddComponent<Text>();
            label.font = style.Font;
            label.text = text;
            label.fontSize = size;
            label.alignment = anchor;
            label.color = color;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.raycastTarget = false;
            if (bestFit)
            {
                label.resizeTextForBestFit = true;
                label.resizeTextMinSize = Mathf.Max(9, size - 5);
                label.resizeTextMaxSize = size;
            }

            return label;
        }

        public static LayoutElement Size(GameObject go, float minWidth = -1f, float preferredWidth = -1f, float flexibleWidth = -1f,
            float minHeight = -1f, float preferredHeight = -1f)
        {
            LayoutElement element = go.GetComponent<LayoutElement>();
            if (element == null)
            {
                element = go.AddComponent<LayoutElement>();
            }

            element.minWidth = minWidth;
            element.preferredWidth = preferredWidth;
            element.flexibleWidth = flexibleWidth;
            element.minHeight = minHeight;
            element.preferredHeight = preferredHeight;
            return element;
        }

        public static HorizontalLayoutGroup Horizontal(RectTransform rt, float spacing, int padLeft, int padRight, TextAnchor anchor)
        {
            HorizontalLayoutGroup group = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.padding = new RectOffset(padLeft, padRight, 0, 0);
            group.childAlignment = anchor;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = false;
            return group;
        }

        public static VerticalLayoutGroup Vertical(RectTransform rt, float spacing, int pad)
        {
            VerticalLayoutGroup group = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            group.spacing = spacing;
            group.padding = new RectOffset(pad, pad, pad, pad);
            group.childAlignment = TextAnchor.UpperLeft;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            return group;
        }

        /// <summary>Botón con texto. El aspecto de reposo lo da <paramref name="back"/>; el resalte, un tinte.</summary>
        public static Button MakeButton(string name, Transform parent, OptionsStyle style, string text, int size, Color back, out Text label)
        {
            Image image = MakeImage(name, parent, back, style.Rounded, true);
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.22f, 1.22f, 1.22f, 1f);
            colors.selectedColor = new Color(1.3f, 1.3f, 1.05f, 1f);
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;
            label = MakeText(name + "_Text", image.transform, style, text, size, TextAnchor.MiddleCenter, style.Label, true, true);
            Stretch(label.rectTransform, 4f, 2f, 4f, 2f);
            return button;
        }
    }
}
