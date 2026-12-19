// Paints wall textures on the CPU (pattern per material, cosmetic decor, holes cut in the alpha channel).
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public static class WallPainter
    {
        public const int PPU = 64;
        const int COLS = GameData.COLS, WH = GameData.WH;
        public const int W = COLS * PPU, H = WH * PPU;

        class Canvas
        {
            public Color32[] px = new Color32[W * H];
            int Idx(int x, int y) => (H - 1 - y) * W + x; // y measured from the top, like wall units

            public void Blend(int x, int y, Color c)
            {
                if (x < 0 || y < 0 || x >= W || y >= H) return;
                int i = Idx(x, y); Color d = px[i];
                float a = c.a;
                px[i] = new Color(d.r + (c.r - d.r) * a, d.g + (c.g - d.g) * a, d.b + (c.b - d.b) * a, d.a);
            }
            public void Alpha(int x, int y, byte a)
            {
                if (x < 0 || y < 0 || x >= W || y >= H) return;
                int i = Idx(x, y); var p = px[i]; p.a = a; px[i] = p;
            }
            // Rect in wall units
            public void Rect(float x, float y, float w, float h, Color c)
            {
                int x0 = Mathf.FloorToInt(x * PPU), y0 = Mathf.FloorToInt(y * PPU), x1 = Mathf.CeilToInt((x + w) * PPU), y1 = Mathf.CeilToInt((y + h) * PPU);
                x0 = Mathf.Max(0, x0); y0 = Mathf.Max(0, y0); x1 = Mathf.Min(W, x1); y1 = Mathf.Min(H, y1);
                for (int yy = y0; yy < y1; yy++) for (int xx = x0; xx < x1; xx++) Blend(xx, yy, c);
            }
            public void Disc(float cx, float cy, float r, Color c, float soft = 0)
            {
                int x0 = Mathf.FloorToInt((cx - r) * PPU), x1 = Mathf.CeilToInt((cx + r) * PPU);
                int y0 = Mathf.FloorToInt((cy - r) * PPU), y1 = Mathf.CeilToInt((cy + r) * PPU);
                for (int yy = y0; yy <= y1; yy++)
                    for (int xx = x0; xx <= x1; xx++)
                    {
                        float dx = (xx + .5f) / PPU - cx, dy = (yy + .5f) / PPU - cy, d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d > r) continue;
                        float k = soft > 0 ? Mathf.Clamp01((r - d) / (r * soft)) : 1;
                        Blend(xx, yy, new Color(c.r, c.g, c.b, c.a * k));
                    }
            }
            public void Line(float ax, float ay, float bx, float by, float width, Color c)
            {
                float len = Geo.Hyp(bx - ax, by - ay); int n = Mathf.Max(2, Mathf.CeilToInt(len * PPU));
                for (int i = 0; i <= n; i++) { float t = i / (float)n; Disc(ax + (bx - ax) * t, ay + (by - ay) * t, width / 2, c); }
            }
        }

        static Color HSL(float h, float s, float l, float sb)
        {
            // CSS-like hsl(h, s%, l%), l scaled by sb (back face darker)
            l = l / 100f * sb; s /= 100f; h = (h % 360 + 360) % 360 / 360f;
            float q = l < .5f ? l * (1 + s) : l + s - l * s, p = 2 * l - q;
            float Hue(float t) { if (t < 0) t += 1; if (t > 1) t -= 1; if (t < 1 / 6f) return p + (q - p) * 6 * t; if (t < .5f) return q; if (t < 2 / 3f) return p + (q - p) * (2 / 3f - t) * 6; return p; }
            return new Color(Hue(h + 1 / 3f), Hue(h), Hue(h - 1 / 3f), 1);
        }

        static System.Random Rng(int seed) => new System.Random(seed);
        static float R(System.Random r) => (float)r.NextDouble();

        static readonly Dictionary<string, Color32[]> baseCache = new Dictionary<string, Color32[]>();

        static Color32[] Base(string style, bool back, string decor)
        {
            string key = style + "|" + back + "|" + decor;
            if (baseCache.TryGetValue(key, out var cached)) return cached;
            var c = new Canvas();
            var rng = Rng(style.Length * 31 + (back ? 7 : 3));
            float sb = back ? .78f : 1f;
            Color Hs(float h, float s, float l) => HSL(h, s, l, sb);
            if (style == "metal")
            {
                for (int i = 0; i < COLS * 4; i++) c.Rect(i * .25f, 0, .25f, WH, i % 2 == 1 ? Hs(4, 55, 38) : Hs(4, 52, 30));
                c.Rect(0, 0, COLS, .14f, new Color(0, 0, 0, .25f)); c.Rect(0, WH - .14f, COLS, .14f, new Color(0, 0, 0, .25f));
                // ribs
                for (int i = 0; i < COLS * 4; i += 2) c.Rect(i * .25f + .02f, 0, .03f, WH, new Color(1, 1, 1, .08f));
            }
            else if (style == "ice")
            {
                for (int y = 0; y < H; y++)
                {
                    float t = y / (float)H;
                    Color a = back ? Pal.C("#8fb9d6") : Pal.C("#c9ecff"), b = back ? Pal.C("#6c98b9") : Pal.C("#93cdf0");
                    var col = Color.Lerp(a, b, t);
                    for (int x = 0; x < W; x++) c.px[(H - 1 - y) * W + x] = col;
                }
                for (int r = 0; r < 5; r++) for (int i = 0; i < 5; i++) c.Rect(i * 1.45f + (r % 2) * .7f - .3f, r * .8f + .04f, 1.38f, .74f, new Color(1, 1, 1, .08f + R(rng) * .14f));
                for (int i = 0; i < 9; i++) { float sx = R(rng) * COLS; c.Line(sx, 0, sx + R(rng) - .5f, 1 + R(rng) * 2, .02f, new Color(1, 1, 1, .5f)); }
            }
            else
            {
                System.Func<Color> pal;
                switch (style)
                {
                    case "concrete": pal = () => Hs(40, 8, 52 + R(rng) * 10); break;
                    case "reinforced": pal = () => Hs(210, 6, 46 + R(rng) * 8); break;
                    case "neon": pal = () => Hs(255, 22, 16 + R(rng) * 7); break;
                    default: pal = () => Hs(14 + R(rng) * 8, 48, 38 + R(rng) * 10); break; // brick
                }
                c.Rect(0, 0, COLS, WH, style == "concrete" ? Hs(40, 6, 38) : style == "neon" ? Pal.C("#0c0a14") : Hs(18, 20, 22));
                bool big = style == "concrete" || style == "reinforced";
                float bw = big ? 1.4f : .875f, bh = big ? .7f : .4f;
                for (int r = 0; r * bh < WH; r++)
                {
                    float off = (r % 2 == 1) ? bw / 2 : 0;
                    for (int i = -1; i * bw < COLS + bw; i++)
                    {
                        c.Rect(i * bw + off + .025f, r * bh + .025f, bw - .05f, bh - .05f, pal());
                        c.Rect(i * bw + off + .025f, r * bh + .025f, bw - .05f, .05f, new Color(1, 1, 1, .05f));
                    }
                }
                if (style == "concrete" && !back)
                    for (int i = 0; i < 16; i++) for (int k = 0; k < 14; k++)
                        c.Rect(i * .5f + (14 - k) * .8f * .22f / 14f, k * .22f / 14f, .5f, .22f / 14f + .002f, i % 2 == 1 ? new Color(1, .8f, .2f, .95f) : new Color(.1f, .1f, .1f, .95f));
                if (style == "reinforced")
                    foreach (var yy in new[] { .9f, 2.3f, 3.5f })
                    {
                        c.Rect(0, yy, COLS, .22f, Hs(210, 10, 26));
                        for (float i = .3f; i < COLS; i += .7f) c.Disc(i, yy + .11f, .04f, new Color(1, 1, 1, .35f));
                    }
                if (style == "neon")
                {
                    var pink = back ? Pal.C("#5a2a66") : Pal.C("#ff6af5"); var cyan = back ? Pal.C("#245a66") : Pal.C("#7ff6ff");
                    if (!back) { c.Line(.2f, .5f, COLS - .2f, .5f, .3f, new Color(1, .24f, .95f, .18f)); c.Line(.2f, 3.3f, COLS - .2f, 3.3f, .3f, new Color(.24f, .95f, 1, .18f)); }
                    c.Line(.2f, .5f, COLS - .2f, .5f, .06f, pink); c.Line(.2f, 3.3f, COLS - .2f, 3.3f, .06f, cyan);
                }
            }
            PaintDecor(c, decor, back);
            c.Rect(0, 0, COLS, .1f, new Color(0, 0, 0, .28f));
            if (back) c.Rect(0, 0, COLS, WH, new Color(0, 0, 0, .18f));
            baseCache[key] = c.px;
            return c.px;
        }

        static void PaintDecor(Canvas c, string decor, bool back)
        {
            if (string.IsNullOrEmpty(decor) || decor == "decor_none") return;
            float a = back ? .45f : .95f;
            Color A(string hex) { var k = Pal.C(hex); k.a = a; return k; }
            void Poly(string col, float[] pts, float w) { for (int i = 2; i < pts.Length; i += 2) c.Line(pts[i - 2], pts[i - 1], pts[i], pts[i + 1], w, A(col)); }
            if (decor == "decor_tag")
            {
                Poly("#ff4fa3", new[] { .5f, 2.6f, 1.1f, 1.5f, 1.6f, 2.7f, 2.2f, 1.6f }, .14f);
                Poly("#3cf2ff", new[] { 4.6f, 2.9f, 5.1f, 1.7f, 5.7f, 2.8f, 6.3f, 1.8f }, .14f);
            }
            else if (decor == "decor_flag")
            {
                float fx = 2.9f, fy = .5f; var cols = new[] { "#2f74e8", "#f1f3f8", "#ffc83d" };
                for (int i = 0; i < 3; i++) c.Rect(fx + i * .45f, fy, .45f, .9f, A(cols[i]));
            }
            else if (decor == "decor_neon")
            {
                var k = A("#ff6af5");
                c.Line(.25f, .3f, COLS - .25f, .3f, .07f, k); c.Line(.25f, WH - .3f, COLS - .25f, WH - .3f, .07f, k);
                c.Line(.25f, .3f, .25f, WH - .3f, .07f, k); c.Line(COLS - .25f, .3f, COLS - .25f, WH - .3f, .07f, k);
            }
            else if (decor == "decor_flames")
            {
                for (int i = 0; i < 10; i++)
                {
                    float bx = .2f + i * .7f, top = WH - 1.2f - (i % 3) * .2f;
                    var k = A(i % 2 == 1 ? "#ff6b2c" : "#ffb02c");
                    for (float t = 0; t <= 1; t += .02f)
                    {
                        float y = WH - (WH - top) * t, half = .33f * (1 - t * t);
                        c.Rect(bx + .33f - half, y - .02f, half * 2, .03f, k);
                    }
                }
            }
        }

        // Builds the texture for one wall face. holes cut through alpha; cracks and soot around them.
        public static void Paint(Texture2D tex, List<Hole> holes, string style, bool back, string decor, float depthDarken = 0)
        {
            var src = Base(style, back, decor);
            var c = new Canvas(); System.Array.Copy(src, c.px, src.Length);
            if (depthDarken > 0) c.Rect(0, 0, COLS, WH, new Color(0, 0, 0, depthDarken));
            bool ice = style == "ice";
            foreach (var h in holes)
            {
                var hr = Rng(h.seed);
                c.Disc(h.x, h.y, h.r * 2.6f, ice ? new Color(1, 1, 1, .7f) : new Color(.06f, .04f, .02f, .75f), 1f);
                var crack = ice ? new Color(1, 1, 1, .85f) : new Color(.08f, .05f, .03f, .7f);
                int n = 3 + (int)(R(hr) * (ice ? 6 : 4));
                for (int i = 0; i < n; i++)
                {
                    float a = R(hr) * Mathf.PI * 2, L = h.r * (1.6f + R(hr) * (ice ? 3.5f : 2.2f)), a2 = a + (R(hr) - .5f) * .8f;
                    float mx = h.x + Mathf.Cos(a) * L * .6f, my = h.y + Mathf.Sin(a) * L * .6f;
                    c.Line(h.x + Mathf.Cos(a) * h.r, h.y + Mathf.Sin(a) * h.r, mx, my, .02f, crack);
                    c.Line(mx, my, h.x + Mathf.Cos(a2) * L, h.y + Mathf.Sin(a2) * L, .02f, crack);
                }
                if (style == "metal") c.Disc(h.x, h.y, h.r * 1.15f, new Color(1, .78f, .59f, .5f));
                // jagged cut-out
                var radii = new float[12];
                for (int i = 0; i < 12; i++) radii[i] = h.r * (.85f + R(hr) * .3f);
                int x0 = Mathf.FloorToInt((h.x - h.r * 1.2f) * PPU), x1 = Mathf.CeilToInt((h.x + h.r * 1.2f) * PPU);
                int y0 = Mathf.FloorToInt((h.y - h.r * 1.2f) * PPU), y1 = Mathf.CeilToInt((h.y + h.r * 1.2f) * PPU);
                for (int yy = y0; yy <= y1; yy++)
                    for (int xx = x0; xx <= x1; xx++)
                    {
                        float dx = (xx + .5f) / PPU - h.x, dy = (yy + .5f) / PPU - h.y, d = Mathf.Sqrt(dx * dx + dy * dy);
                        float ang = Mathf.Atan2(dy, dx); if (ang < 0) ang += Mathf.PI * 2;
                        float f = ang / (Mathf.PI * 2) * 12; int i0 = (int)f % 12, i1 = (i0 + 1) % 12;
                        float rr = Mathf.Lerp(radii[i0], radii[i1], f - Mathf.Floor(f));
                        if (d <= rr) c.Alpha(xx, yy, 0);
                    }
            }
            tex.SetPixels32(c.px); tex.Apply(false);
        }

        public static Texture2D NewTexture()
        {
            return new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        }
    }
}
