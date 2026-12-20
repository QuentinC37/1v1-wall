// MeshKit: a tiny low-poly mesh builder. Every model of 1V1 WALL (soldiers, weapons, pickups, props, decor)
// is assembled from bevelled boxes, cylinders, cones and spheres (smooth-shaded when round), one submesh per colour.
// The geometry part is plain C# (no engine call), so the models can also be exported for previews.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    // 3x3 rotation, built like Unity's Euler angles (Z, then X, then Y).
    public struct Rot
    {
        public Vector3 c0, c1, c2; // columns

        public static readonly Rot Id = new Rot { c0 = new Vector3(1, 0, 0), c1 = new Vector3(0, 1, 0), c2 = new Vector3(0, 0, 1) };

        public static Rot Euler(float x, float y, float z)
        {
            float d = Mathf.Deg2Rad;
            return Y(y * d) * X(x * d) * Z(z * d);
        }
        public static Rot Euler(Vector3 e) => Euler(e.x, e.y, e.z);

        static Rot X(float a) { float c = Mathf.Cos(a), s = Mathf.Sin(a); return new Rot { c0 = new Vector3(1, 0, 0), c1 = new Vector3(0, c, s), c2 = new Vector3(0, -s, c) }; }
        static Rot Y(float a) { float c = Mathf.Cos(a), s = Mathf.Sin(a); return new Rot { c0 = new Vector3(c, 0, -s), c1 = new Vector3(0, 1, 0), c2 = new Vector3(s, 0, c) }; }
        static Rot Z(float a) { float c = Mathf.Cos(a), s = Mathf.Sin(a); return new Rot { c0 = new Vector3(c, s, 0), c1 = new Vector3(-s, c, 0), c2 = new Vector3(0, 0, 1) }; }

        public static Vector3 operator *(Rot r, Vector3 v) => r.c0 * v.x + r.c1 * v.y + r.c2 * v.z;
        public static Rot operator *(Rot a, Rot b) => new Rot { c0 = a * b.c0, c1 = a * b.c1, c2 = a * b.c2 };
    }

    public class MeshKit
    {
        public class Part
        {
            public Color col; public bool glow;
            public readonly List<Vector3> v = new List<Vector3>();
            public readonly List<Vector3> n = new List<Vector3>();
            public readonly List<int> t = new List<int>();
        }

        public readonly List<Part> parts = new List<Part>();
        // Placement applied to everything added afterwards (handy to merge many props into one mesh).
        Vector3 basePos; Rot baseRot = Rot.Id; float baseScale = 1;

        public MeshKit At(Vector3 pos, float yaw = 0, float scale = 1) { basePos = pos; baseRot = Rot.Euler(0, yaw, 0); baseScale = scale; return this; }
        public MeshKit Reset() => At(Vector3.zero);

        public static Color Hex(string hex)
        {
            hex = hex.TrimStart('#');
            int v = System.Convert.ToInt32(hex.Substring(0, 6), 16);
            return new Color(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f, 1);
        }

        Part P(Color c, bool glow)
        {
            c.a = 1;
            foreach (var p in parts) if (p.glow == glow && Close(p.col, c)) return p;
            var np = new Part { col = c, glow = glow }; parts.Add(np); return np;
        }
        static bool Close(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < .004f;

        public int VertexCount { get { int n = 0; foreach (var p in parts) n += p.v.Count; return n; } }

        // One flat polygon (convex, vertices in order). 'inside' is a point inside the solid: faces are turned outwards.
        void Face(Part p, Vector3 inside, params Vector3[] pts) => Face(p, inside, null, pts);

        // Same, with smooth per-vertex normals (rounded surfaces) when 'sn' is given.
        void Face(Part p, Vector3 inside, Vector3[] sn, params Vector3[] pts)
        {
            var nrm = Vector3.zero;
            for (int i = 1; i < pts.Length - 1; i++) nrm += Vector3.Cross(pts[i] - pts[0], pts[i + 1] - pts[0]);
            if (nrm.sqrMagnitude < 1e-12f) return;
            var center = Vector3.zero; foreach (var q in pts) center += q; center /= pts.Length;
            bool flip = Vector3.Dot(nrm, center - inside) < 0;
            nrm = nrm.normalized * (flip ? -1 : 1);
            for (int i = 1; i < pts.Length - 1; i++)
            {
                int b = p.v.Count;
                // Unity draws clockwise triangles as front faces: with left-handed axes, cross(b-a, c-a) points out.
                int i1 = flip ? i + 1 : i, i2 = flip ? i : i + 1;
                p.v.Add(pts[0]); p.v.Add(pts[i1]); p.v.Add(pts[i2]);
                if (sn != null) { p.n.Add(sn[0]); p.n.Add(sn[i1]); p.n.Add(sn[i2]); }
                else { p.n.Add(nrm); p.n.Add(nrm); p.n.Add(nrm); }
                p.t.Add(b); p.t.Add(b + 1); p.t.Add(b + 2);
            }
        }

        Vector3 W(Vector3 local, Vector3 pos, Rot r) => basePos + baseRot * ((pos + r * local) * baseScale);
        Vector3 N(Vector3 local, Rot r) => (baseRot * (r * local)).normalized;

        // Box with chamfered edges. size = full size, bevel = chamfer width.
        public MeshKit Box(Color c, Vector3 pos, Vector3 size, Vector3 euler = default, float bevel = 0, bool glow = false)
        {
            var p = P(c, glow); var r = Rot.Euler(euler);
            float hx = size.x / 2, hy = size.y / 2, hz = size.z / 2;
            float b = Mathf.Min(bevel, Mathf.Min(hx, Mathf.Min(hy, hz)) * .9f);
            var inside = W(Vector3.zero, pos, r);
            if (b <= 0)
            {
                Vector3 V(float x, float y, float z) => W(new Vector3(x * hx, y * hy, z * hz), pos, r);
                Face(p, inside, V(1, -1, -1), V(1, 1, -1), V(1, 1, 1), V(1, -1, 1));
                Face(p, inside, V(-1, -1, -1), V(-1, -1, 1), V(-1, 1, 1), V(-1, 1, -1));
                Face(p, inside, V(-1, 1, -1), V(-1, 1, 1), V(1, 1, 1), V(1, 1, -1));
                Face(p, inside, V(-1, -1, -1), V(1, -1, -1), V(1, -1, 1), V(-1, -1, 1));
                Face(p, inside, V(-1, -1, 1), V(1, -1, 1), V(1, 1, 1), V(-1, 1, 1));
                Face(p, inside, V(-1, -1, -1), V(-1, 1, -1), V(1, 1, -1), V(1, -1, -1));
                return this;
            }
            // Corner points: for corner (sx,sy,sz), the point on the X, Y or Z face.
            Vector3 PX(int sx, int sy, int sz) => W(new Vector3(sx * hx, sy * (hy - b), sz * (hz - b)), pos, r);
            Vector3 PY(int sx, int sy, int sz) => W(new Vector3(sx * (hx - b), sy * hy, sz * (hz - b)), pos, r);
            Vector3 PZ(int sx, int sy, int sz) => W(new Vector3(sx * (hx - b), sy * (hy - b), sz * hz), pos, r);
            int[] s = { -1, 1 };
            foreach (int a in s)
            {
                Face(p, inside, PX(a, -1, -1), PX(a, 1, -1), PX(a, 1, 1), PX(a, -1, 1));
                Face(p, inside, PY(-1, a, -1), PY(1, a, -1), PY(1, a, 1), PY(-1, a, 1));
                Face(p, inside, PZ(-1, -1, a), PZ(1, -1, a), PZ(1, 1, a), PZ(-1, 1, a));
            }
            foreach (int a in s) foreach (int d in s)
                {
                    Face(p, inside, PX(a, d, -1), PY(a, d, -1), PY(a, d, 1), PX(a, d, 1)); // edges along Z
                    Face(p, inside, PY(-1, a, d), PZ(-1, a, d), PZ(1, a, d), PY(1, a, d)); // edges along X
                    Face(p, inside, PX(a, -1, d), PZ(a, -1, d), PZ(a, 1, d), PX(a, 1, d)); // edges along Y
                }
            foreach (int a in s) foreach (int d in s) foreach (int e in s) Face(p, inside, PX(a, d, e), PY(a, d, e), PZ(a, d, e));
            return this;
        }

        // Cylinder or cone frustum along the local Y axis, centred on pos. rTop = 0 makes a cone. depth < 1 flattens it (oval section).
        public MeshKit Cyl(Color c, Vector3 pos, float rBottom, float rTop, float height, Vector3 euler = default, int seg = 12, bool glow = false, bool caps = true, bool smooth = true, float depth = 1)
        {
            var p = P(c, glow); var r = Rot.Euler(euler);
            var inside = W(Vector3.zero, pos, r);
            var bot = new Vector3[seg]; var top = new Vector3[seg]; var nr = new Vector3[seg];
            float slope = (rBottom - rTop) / Mathf.Max(1e-4f, height);
            for (int i = 0; i < seg; i++)
            {
                float a = (i + .5f) / seg * Mathf.PI * 2;
                float x = Mathf.Cos(a), z = Mathf.Sin(a);
                bot[i] = W(new Vector3(x * rBottom, -height / 2, z * rBottom * depth), pos, r);
                top[i] = W(new Vector3(x * rTop, height / 2, z * rTop * depth), pos, r);
                nr[i] = N(new Vector3(x, slope, z / depth), r);
            }
            for (int i = 0; i < seg; i++)
            {
                int j = (i + 1) % seg;
                if (!smooth)
                {
                    if (rTop <= 0) Face(p, inside, bot[i], bot[j], top[i]);
                    else if (rBottom <= 0) Face(p, inside, bot[i], top[j], top[i]);
                    else Face(p, inside, bot[i], bot[j], top[j], top[i]);
                }
                else if (rTop <= 0) Face(p, inside, new[] { nr[i], nr[j], nr[i] }, bot[i], bot[j], top[i]);
                else if (rBottom <= 0) Face(p, inside, new[] { nr[i], nr[j], nr[i] }, bot[i], top[j], top[i]);
                else Face(p, inside, new[] { nr[i], nr[j], nr[j], nr[i] }, bot[i], bot[j], top[j], top[i]);
            }
            if (caps)
            {
                if (rBottom > 0) Face(p, inside, bot);
                if (rTop > 0) Face(p, inside, top);
            }
            return this;
        }

        // Low-poly ellipsoid. hemi = only the upper half (with a flat base).
        public MeshKit Sphere(Color c, Vector3 pos, Vector3 radii, Vector3 euler = default, int seg = 14, int rings = 10, bool hemi = false, bool glow = false)
        {
            var p = P(c, glow); var r = Rot.Euler(euler);
            var inside = W(Vector3.zero, pos, r) ;
            int r0 = hemi ? rings / 2 : 0;
            Vector3 Loc(int ring, int i)
            {
                float lat = Mathf.PI * (ring / (float)rings - .5f), lon = i / (float)seg * Mathf.PI * 2;
                return new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon));
            }
            Vector3 Pt(int ring, int i) { var l = Loc(ring, i); return W(new Vector3(l.x * radii.x, l.y * radii.y, l.z * radii.z), pos, r); }
            Vector3 Nm(int ring, int i) { var l = Loc(ring, i); return N(new Vector3(l.x / radii.x, l.y / radii.y, l.z / radii.z), r); }
            if (hemi) inside = W(new Vector3(0, radii.y * .3f, 0), pos, r);
            for (int ring = r0; ring < rings; ring++)
                for (int i = 0; i < seg; i++)
                {
                    int j = (i + 1) % seg;
                    if (ring == 0) Face(p, inside, new[] { Nm(0, i), Nm(1, i), Nm(1, j) }, Pt(0, 0), Pt(1, i), Pt(1, j));
                    else if (ring == rings - 1) Face(p, inside, new[] { Nm(ring, i), Nm(ring, j), Nm(rings, i) }, Pt(ring, i), Pt(ring, j), Pt(rings, 0));
                    else Face(p, inside, new[] { Nm(ring, i), Nm(ring, j), Nm(ring + 1, j), Nm(ring + 1, i) }, Pt(ring, i), Pt(ring, j), Pt(ring + 1, j), Pt(ring + 1, i));
                }
            if (hemi)
            {
                var basePts = new Vector3[seg];
                for (int i = 0; i < seg; i++) basePts[i] = Pt(r0, i);
                Face(p, W(new Vector3(0, radii.y, 0), pos, r), basePts);
            }
            return this;
        }

        // Thin straight bar between two points (struts, cables, antennas).
        public MeshKit Bar(Color c, Vector3 a, Vector3 b, float thick, bool glow = false)
        {
            var d = b - a; float len = d.magnitude; if (len < 1e-5f) return this;
            d /= len;
            // Euler angles that turn local Y onto d.
            float pitch = Mathf.Acos(Mathf.Clamp(d.y, -1, 1)) * Mathf.Rad2Deg;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            return Box(c, (a + b) / 2, new Vector3(thick, len, thick), new Vector3(pitch, yaw, 0), 0, glow);
        }

        // Copies another model into this one, moved and turned (used to bake posed soldiers for previews).
        public MeshKit Append(MeshKit o, Vector3 pos, Rot r)
        {
            foreach (var src in o.parts)
            {
                var p = P(src.col, src.glow); int b = p.v.Count;
                foreach (var v in src.v) p.v.Add(pos + r * v);
                foreach (var n in src.n) p.n.Add(r * n);
                foreach (var t in src.t) p.t.Add(b + t);
            }
            return this;
        }
    }
}
