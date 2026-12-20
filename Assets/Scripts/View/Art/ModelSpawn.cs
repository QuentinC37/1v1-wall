// Turns a MeshKit model into a Unity mesh, materials and GameObject (kept apart so MeshKit stays engine-free).
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public static class ModelSpawn
    {
        public static Mesh ToMesh(this MeshKit k, string name)
        {
            var m = new Mesh { name = name };
            var verts = new List<Vector3>(); var norms = new List<Vector3>();
            foreach (var p in k.parts) { verts.AddRange(p.v); norms.AddRange(p.n); }
            if (verts.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(verts); m.SetNormals(norms);
            m.subMeshCount = k.parts.Count;
            int off = 0;
            for (int i = 0; i < k.parts.Count; i++)
            {
                var tri = new List<int>(k.parts[i].t.Count);
                foreach (var t in k.parts[i].t) tri.Add(t + off);
                m.SetTriangles(tri, i);
                off += k.parts[i].v.Count;
            }
            m.RecalculateBounds();
            return m;
        }

        public static Material[] Materials(this MeshKit k)
        {
            var mats = new Material[k.parts.Count];
            for (int i = 0; i < k.parts.Count; i++) mats[i] = k.parts[i].glow ? Mats.Unlit(k.parts[i].col) : Mats.Lit(k.parts[i].col);
            return mats;
        }

        // A GameObject showing this model, child of parent.
        public static MeshRenderer Spawn(this MeshKit k, Transform parent, string name, Vector3 pos = default, bool shadows = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.AddComponent<MeshFilter>().sharedMesh = k.ToMesh(name);
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = k.Materials();
            r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return r;
        }

        // Models used many times (pickups, wall frames) are built once and shared.
        static readonly Dictionary<string, (Mesh mesh, Material[] mats)> cache = new Dictionary<string, (Mesh, Material[])>();

        public static MeshRenderer SpawnCached(string key, System.Func<MeshKit> build, Transform parent, string name, Vector3 pos = default)
        {
            if (!cache.TryGetValue(key, out var e) || e.mesh == null)
            {
                var k = build();
                e = (k.ToMesh(key), k.Materials());
                cache[key] = e;
            }
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.AddComponent<MeshFilter>().sharedMesh = e.mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = e.mats;
            return r;
        }
    }
}
