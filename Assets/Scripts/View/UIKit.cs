// Small helpers to build the uGUI interface from code (no prefabs, no hand-made scene).
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Wall1v1
{
    public static class Pal
    {
        public static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
        public static readonly Color Bg = C("#0f1117"), Panel = C("#191c26"), Panel2 = C("#222634"), Line = C("#2d3243"),
            Text = C("#f1f3f8"), Muted = C("#97a0b3"), Me = C("#2f7cf6"), Bot = C("#ef4d43"), Gold = C("#ffc83d"),
            Ok = C("#35d08a"), Gem = C("#7fd8ff"), Bad = C("#ff8a80");
    }

    public static class UIKit
    {
        static Font font;
        static Sprite round, circle;

        public static Font Font
        {
            get
            {
                if (font == null)
                {
                    try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch (Exception) { }
                    if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 32);
                }
                return font;
            }
        }

        // 9-sliced rounded rectangle, generated once.
        public static Sprite Round
        {
            get
            {
                if (round == null)
                {
                    const int S = 64, R = 24;
                    var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                    var px = new Color32[S * S];
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            float cx = Mathf.Clamp(x + .5f, R, S - R), cy = Mathf.Clamp(y + .5f, R, S - R);
                            float d = Mathf.Sqrt((x + .5f - cx) * (x + .5f - cx) + (y + .5f - cy) * (y + .5f - cy));
                            byte a = (byte)(Mathf.Clamp01(R - d + .5f) * 255);
                            px[y * S + x] = new Color32(255, 255, 255, a);
                        }
                    t.SetPixels32(px); t.Apply();
                    round = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(R, R, R, R));
                }
                return round;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (circle == null)
                {
                    const int S = 128; float R = S / 2f;
                    var t = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                    var px = new Color32[S * S];
                    for (int y = 0; y < S; y++)
                        for (int x = 0; x < S; x++)
                        {
                            float d = Mathf.Sqrt((x + .5f - R) * (x + .5f - R) + (y + .5f - R) * (y + .5f - R));
                            px[y * S + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(R - d) * 255));
                        }
                    t.SetPixels32(px); t.Apply();
                    circle = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(.5f, .5f));
                }
                return circle;
            }
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform Stretch(this RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        // Anchor to a point of the parent (ax, ay in 0..1), placed at pos with a size.
        public static RectTransform At(this RectTransform rt, float ax, float ay, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay);
            rt.pivot = new Vector2(ax, ay);
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static Image Box(Transform parent, Color c, string name = "Box", bool rounded = true)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = c;
            if (rounded) { img.sprite = Round; img.type = Image.Type.Sliced; }
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color c, TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = false)
        {
            var rt = Rect("Text", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font; t.text = text; t.fontSize = size; t.color = c; t.alignment = anchor;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true; t.raycastTarget = false;
            return t;
        }

        public static Button Button(Transform parent, string text, Color bg, UnityAction onClick, int size = 40, Color? fg = null)
        {
            var img = Box(parent, bg, "Button");
            var b = img.gameObject.AddComponent<Button>();
            var cb = b.colors; cb.normalColor = Color.white; cb.highlightedColor = Color.white;
            cb.pressedColor = new Color(.8f, .8f, .8f); cb.disabledColor = new Color(1, 1, 1, .35f); b.colors = cb;
            b.targetGraphic = img;
            var t = Label(img.transform, text, size, fg ?? Pal.Text, TextAnchor.MiddleCenter, true);
            t.rectTransform.Stretch(10, 4, 10, 4);
            if (onClick != null) b.onClick.AddListener(onClick);
            return b;
        }

        public static Text Caption(this Button b) => b.GetComponentInChildren<Text>();

        public static LayoutElement Size(this Component c, float h = -1, float w = -1, float flexW = -1)
        {
            var le = c.GetComponent<LayoutElement>() ?? c.gameObject.AddComponent<LayoutElement>();
            if (h >= 0) le.preferredHeight = h;
            if (w >= 0) le.preferredWidth = w;
            if (flexW >= 0) le.flexibleWidth = flexW;
            return le;
        }

        public static HorizontalLayoutGroup HRow(Transform parent, float spacing = 16, float height = 100)
        {
            var rt = Rect("Row", parent);
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing; h.childForceExpandWidth = true; h.childForceExpandHeight = true;
            h.childControlWidth = true; h.childControlHeight = true;
            rt.Size(height);
            return h;
        }

        public static VerticalLayoutGroup VCol(RectTransform rt, float spacing = 16, int pad = 0)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing; v.padding = new RectOffset(pad, pad, pad, pad);
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            v.childControlWidth = true; v.childControlHeight = true;
            return v;
        }

        // A vertical scroll list; returns its content transform.
        public static RectTransform ScrollList(RectTransform parent, float spacing = 18, int pad = 30)
        {
            var sr = parent.gameObject.AddComponent<ScrollRect>();
            var vp = Rect("Viewport", parent).Stretch();
            vp.gameObject.AddComponent<RectMask2D>();
            var vpImg = vp.gameObject.AddComponent<Image>(); vpImg.color = new Color(0, 0, 0, 0);
            var content = Rect("Content", vp);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;
            VCol(content, spacing, pad);
            var fit = content.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.viewport = vp; sr.content = content; sr.horizontal = false; sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic; sr.scrollSensitivity = 30;
            return content;
        }

        public static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
        }
    }
}
