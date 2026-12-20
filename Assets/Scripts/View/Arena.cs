// The 3D arena: sky, ground, decor, the two walls with real holes, the two soldiers, pickups, effects and the camera.
// It only reads the Duel state; the rules live in Core/Duel.cs.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public class Arena : MonoBehaviour
    {
        public const float U = .5f;           // metres per wall unit
        public const float MY_Z = 0f, EN_Z = 9f, T = .22f;
        public const float ME_Z = MY_Z - .6f, BOT_Z = EN_Z + T + .6f;
        public const float MY_ITEM_Z = MY_Z - .28f, BOT_ITEM_Z = EN_Z + T + .3f;

        public static Vector3 Wall(float x, float y, float z) => new Vector3((x - GameData.COLS / 2f) * U, (GameData.WH - y) * U, z);

        // Animated characters (Resources/Characters, Quaternius pack, CC0).
        const string MyModel = "BlueSoldier_Male", BotModel = "Soldier_Male";

        public Duel duel;
        public Camera cam;
        Transform world, levelRoot;
        WallObj myWall, enWall;
        AvatarView meAv, botAv, decoyAv;
        readonly Dictionary<Pickup, Transform> itemViews = new Dictionary<Pickup, Transform>();
        Light sun;
        string builtLevel;

        // camera
        Vector3 camPos, camLook; float camFov = 60; public float shake;
        public enum Rig { Home, Overview, Scope, End }
        public Rig rig = Rig.Home;

        // fx
        class Particle { public Transform t; public Vector3 v; public float life, max, grav; public bool smoke; public Material mat; public float size; }
        readonly List<Particle> parts = new List<Particle>();
        class Tracer { public LineRenderer lr; public float life; }
        readonly List<Tracer> tracers = new List<Tracer>();
        LineRenderer sonarLine, glowLine; Transform laserDot;

        class WallObj
        {
            public Texture2D front, back; public Transform root;
            public void Destroy()
            {
                if (root != null) Object.Destroy(root.gameObject);
                Object.Destroy(front); Object.Destroy(back);
            }
        }

        public void Init(Duel d, Camera c)
        {
            duel = d; cam = c;
            world = new GameObject("World").transform; world.SetParent(transform, false);
            var sunGo = new GameObject("Sun"); sunGo.transform.SetParent(transform, false);
            sun = sunGo.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = .55f;
            sunGo.transform.rotation = Quaternion.Euler(48, -28, 0);
            BuildLevel(GameData.LevelOf(Profile.P.level));
            camPos = HomePos; camLook = HomeLook; cam.transform.position = camPos; cam.transform.LookAt(camLook);

            sonarLine = NewLine("Sonar", new Color(.37f, .96f, 1f), .03f, true);
            glowLine = NewLine("TracerGlow", new Color(1f, .9f, .47f), .025f, true);
            laserDot = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            Destroy(laserDot.GetComponent<Collider>());
            laserDot.GetComponent<Renderer>().sharedMaterial = Mats.Unlit(new Color(1f, .16f, .16f));
            laserDot.localScale = Vector3.one * .07f; laserDot.SetParent(world, false); laserDot.gameObject.SetActive(false);
        }

        LineRenderer NewLine(string name, Color c, float w, bool loop)
        {
            var go = new GameObject(name); go.transform.SetParent(world, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = Mats.Unlit(c); lr.startWidth = lr.endWidth = w; lr.loop = loop; lr.useWorldSpace = true;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lr.receiveShadows = false; lr.positionCount = 0;
            return lr;
        }

        // ---------------- Level ----------------
        public void BuildLevel(LevelDef lvl)
        {
            if (builtLevel == lvl.id) return;
            builtLevel = lvl.id;
            if (levelRoot != null)
            {
                foreach (var mf in levelRoot.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh != null && mf.sharedMesh.name == "Decor") Destroy(mf.sharedMesh);
                Destroy(levelRoot.gameObject);
            }
            levelRoot = new GameObject("Level").transform; levelRoot.SetParent(world, false);
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = lvl.skyBottom;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(lvl.skyBottom, Color.white, .5f);
            RenderSettings.ambientEquatorColor = Color.Lerp(lvl.skyBottom, lvl.ground, .5f);
            RenderSettings.ambientGroundColor = lvl.ground * .6f;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = lvl.skyBottom;
            RenderSettings.fogStartDistance = 30; RenderSettings.fogEndDistance = 95;
            bool night = lvl.id == "neon" || lvl.id == "docks";
            sun.color = lvl.id == "chantier" ? new Color(1f, .82f, .65f) : night ? new Color(.65f, .7f, 1f) : Color.white;
            sun.intensity = night ? .7f : 1.1f;

            // Sky: a big gradient backdrop
            var sky = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int i = 0; i < 64; i++) sky.SetPixel(0, i, Color.Lerp(lvl.skyBottom, lvl.skyTop, Mathf.Pow(i / 63f, .8f)));
            sky.Apply();
            var skyQ = Quad(levelRoot, Mats.UnlitTex(sky), new Vector3(0, 14, 45), new Vector3(140, 30, 1));
            skyQ.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Ground with a light grid
            var gt = new Texture2D(64, 64, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear };
            var rng = new System.Random(lvl.id.Length * 97);
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
                {
                    float n = (float)rng.NextDouble() * .06f - .03f;
                    bool line = x < 2 || y < 2;
                    var c = lvl.ground * (line ? .86f : 1f + n); c.a = 1; gt.SetPixel(x, y, c);
                }
            gt.Apply();
            var gm = Mats.Cutout(gt); gm.mainTextureScale = new Vector2(30, 30);
            var ground = Quad(levelRoot, gm, new Vector3(0, 0, 10), new Vector3(60, 60, 1));
            ground.localRotation = Quaternion.Euler(90, 0, 0);
            ground.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            // Decor: every prop of the level is merged into one mesh (Art/Models.cs).
            var r = new System.Random(lvl.id.Length * 7919 + lvl.deco.Length);
            float Rf(float a, float b) => a + (float)r.NextDouble() * (b - a);
            var k = new MeshKit();
            if (lvl.deco == "crane")
            {
                Sphere(levelRoot, Mats.Unlit(new Color(1f, .94f, .78f)), new Vector3(9, 9, 40), 4f);
                Art.Crane(k, new Vector3(-7, 0, 25), 12, 14, MeshKit.Hex("#f2b233"));
                Art.Frame(k, new Vector3(9, 0, 27), -12, 3, Art.Concrete);
                Art.Frame(k, new Vector3(-15, 0, 32), 15, 2, Art.Mix(Art.Concrete, Color.white, .2f));
                Art.Pipe(k, new Vector3(4.5f, 0, 15), 20); Art.Pipe(k, new Vector3(5.6f, 0, 16.4f), 35);
                Art.Pallet(k, new Vector3(-4.5f, 0, 14.5f), 10, 3); Art.Pallet(k, new Vector3(-6, 0, 16), -25, 2);
                for (int i = 0; i < 5; i++) Art.Cone(k, new Vector3(Rf(-5.5f, 5.5f), 0, Rf(11.5f, 14)));
                Art.Barriers(k, -1, EN_Z + 1, Art.Concrete, Art.Accent);
            }
            else if (lvl.deco == "containers")
            {
                var cols = new[] { "#e0533a", "#2f7fd1", "#f2b233", "#3fae6a", "#8f5bd6" };
                for (int row = 0; row < 3; row++)
                    for (int i = 0; i < 7; i++)
                        if (row == 0 || r.NextDouble() < .7)
                            Art.Container(k, new Vector3(-13 + i * 4.2f + Rf(-.4f, .4f), row * 1.27f, 17 + Rf(0, 2)), Rf(-3, 3), MeshKit.Hex(cols[r.Next(cols.Length)]));
                Art.Gantry(k, new Vector3(6, 0, 23), 11, 9, MeshKit.Hex("#2c4a63"));
                Art.Barriers(k, -1, EN_Z + 1, MeshKit.Hex("#5f6d7a"), Art.Hazard);
            }
            else if (lvl.deco == "city")
            {
                var neon = new[] { MeshKit.Hex("#ff5ef1"), MeshKit.Hex("#5ef6ff"), MeshKit.Hex("#ffe45e") };
                for (int i = 0; i < 12; i++)
                    Art.Tower(k, new Vector3(-20 + i * 3.6f + Rf(-1, 1), 0, Rf(20, 30)), Rf(2.5f, 4.5f), Rf(6, 18), MeshKit.Hex(i % 2 == 0 ? "#1d1438" : "#26184a"), neon, r);
                k.Box(neon[0], new Vector3(0, .02f, EN_Z - 1.2f), new Vector3(4, .04f, .06f), default, 0, true);
                k.Box(neon[1], new Vector3(0, .02f, MY_Z + 1.2f), new Vector3(4, .04f, .06f), default, 0, true);
                Art.Barriers(k, -1, EN_Z + 1, MeshKit.Hex("#2a2140"), neon[0]);
            }
            else if (lvl.deco == "mountains")
            {
                Sphere(levelRoot, Mats.Unlit(new Color(1, 1, 1, 1)), new Vector3(-10, 11, 40), 3f);
                for (int i = 0; i < 9; i++)
                    Art.Mountain(k, new Vector3(-26 + i * 6.5f + Rf(-1, 1), 0, Rf(28, 36)), Rf(5, 8), Rf(8, 15), MeshKit.Hex(i % 2 == 0 ? "#8fb8dc" : "#a9cbe6"), r);
                for (int i = 0; i < 12; i++)
                    Art.Pine(k, new Vector3(Rf(-14, 14), 0, Rf(14, 22)), Rf(1.6f, 3.2f));
                for (int i = 0; i < 4; i++)
                    k.At(new Vector3(Rf(-6, 6), 0, Rf(11.5f, 14)), Rf(0, 90)).Box(MeshKit.Hex("#c8ecff"), new Vector3(0, .3f, 0), new Vector3(.8f, .6f, .7f), default, .08f);
                k.Reset();
                Art.Barriers(k, -1, EN_Z + 1, MeshKit.Hex("#e8f4ff"), MeshKit.Hex("#4fb6ff"));
            }
            k.Spawn(levelRoot, "Decor");
        }

        static Transform Quad(Transform parent, Material m, Vector3 pos, Vector3 scale)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go.transform;
        }

        static Transform Box(Transform parent, Material m, Vector3 pos, Vector3 size, bool onGround = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = onGround ? pos + new Vector3(0, size.y / 2, 0) : pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go.transform;
        }

        static Transform Sphere(Transform parent, Material m, Vector3 pos, float d)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false); go.transform.localPosition = pos; go.transform.localScale = Vector3.one * d;
            var rd = go.GetComponent<Renderer>(); rd.sharedMaterial = m; rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        // ---------------- Match ----------------
        public void SetupMatch()
        {
            BuildLevel(duel.level);
            myWall?.Destroy(); enWall?.Destroy();
            myWall = MakeWall("MyWall", MY_Z, duel.me.style); enWall = MakeWall("BotWall", EN_Z, duel.bot.style);
            if (meAv != null) Destroy(meAv.gameObject);
            if (botAv != null) Destroy(botAv.gameObject);
            if (decoyAv != null) { Destroy(decoyAv.gameObject); decoyAv = null; }
            meAv = AvatarView.Create(world, duel.me.suit, duel.me.gun, false, MyModel);
            botAv = AvatarView.Create(world, duel.bot.suit, duel.bot.gun, true, BotModel);
            foreach (var t in itemViews.Values) if (t != null) Destroy(t.gameObject);
            itemViews.Clear();
            foreach (var p in parts) Destroy(p.t.gameObject);
            parts.Clear();
            foreach (var t in tracers) Destroy(t.lr.gameObject);
            tracers.Clear();
            RebuildWalls();
        }

        // Preview soldier for the menus.
        public void ShowHero(SuitDef suit, Color gun)
        {
            if (meAv != null) Destroy(meAv.gameObject);
            if (botAv != null) { Destroy(botAv.gameObject); botAv = null; }
            meAv = AvatarView.Create(world, suit, gun, true, MyModel);
            if (decoyAv != null) { Destroy(decoyAv.gameObject); decoyAv = null; }
            foreach (var t in itemViews.Values) if (t != null) Destroy(t.gameObject);
            itemViews.Clear();
            if (myWall == null)
            {
                var lvl = duel.level ?? GameData.LevelOf(Profile.P.level);
                myWall = MakeWall("MyWall", MY_Z, GameData.Mats[Profile.P.eqWall].style); enWall = MakeWall("BotWall", EN_Z, lvl.style);
            }
            RebuildWalls();
        }

        WallObj MakeWall(string name, float z, string style)
        {
            var w = new WallObj { front = WallPainter.NewTexture(), back = WallPainter.NewTexture() };
            w.root = new GameObject(name).transform; w.root.SetParent(world, false);
            float width = GameData.COLS * U, height = GameData.WH * U;
            Quad(w.root, Mats.Cutout(w.front), new Vector3(0, height / 2, z), new Vector3(width, height, 1));
            Quad(w.root, Mats.Cutout(w.back), new Vector3(0, height / 2, z + T), new Vector3(width, height, 1));
            // Posts, coping and footing, with hazard stripes on the side the camera sees.
            ModelSpawn.SpawnCached("frame_" + style, () => Art.WallFrame(width, height, T, style, true), w.root, "Frame", new Vector3(0, 0, z));
            return w;
        }

        public void RebuildWalls()
        {
            var lvl = duel.level ?? GameData.LevelOf(Profile.P.level);
            if (duel.me == null || duel.phase == Phase.Home)
            {
                // menu: plain walls
                var none = new List<Hole>();
                WallPainter.Paint(myWall.front, none, GameData.Mats[Profile.P.eqWall].style, true, Profile.P.cosDecor);
                WallPainter.Paint(myWall.back, none, GameData.Mats[Profile.P.eqWall].style, true, Profile.P.cosDecor, .45f);
                WallPainter.Paint(enWall.front, none, lvl.style, false, "decor_none");
                WallPainter.Paint(enWall.back, none, lvl.style, false, "decor_none", .45f);
                return;
            }
            // My wall is seen from my side (inner face); the bot's wall from the yard (outer face, with its decor).
            WallPainter.Paint(myWall.front, duel.me.holes, duel.me.style, true, duel.me.decor);
            WallPainter.Paint(myWall.back, duel.me.holes, duel.me.style, true, duel.me.decor, .45f);
            WallPainter.Paint(enWall.front, duel.bot.holes, duel.bot.style, false, duel.bot.decor);
            WallPainter.Paint(enWall.back, duel.bot.holes, duel.bot.style, false, duel.bot.decor, .45f);
        }

        // ---------------- Per-frame sync ----------------
        void LateUpdate()
        {
            float dt = Mathf.Min(.05f, Time.deltaTime);
            var d = duel;
            if (d.me != null && meAv != null && d.phase != Phase.Home)
            {
                meAv.SetWeapon(d.weapon);
                meAv.SetDead(d.phase == Phase.End && d.me.hp <= 0);
                botAv?.SetDead(d.phase == Phase.End && d.bot.hp <= 0);
                meAv.Sync(d.me.x, ME_Z, d.me.crouch, d.me.walk, d.me.hurt, dt);
                if (botAv != null) botAv.Sync(d.bot.x, BOT_Z, d.bot.crouch, d.bot.walk, d.bot.hurt, dt);
                SyncItems(d.me, MY_ITEM_Z); SyncItems(d.bot, BOT_ITEM_Z);
                if (d.me.decoy != null)
                {
                    if (decoyAv == null) decoyAv = AvatarView.Create(world, GameData.DecoySuit, Color.gray, false, MyModel);
                    decoyAv.Sync(d.me.decoy.x, ME_Z + .05f, false, 0, 0, dt);
                }
                else if (decoyAv != null) { Destroy(decoyAv.gameObject); decoyAv = null; }
                SyncMarkers();
            }
            else if (meAv != null)
            {
                meAv.Sync(GameData.COLS / 2f, ME_Z, false, 0, 0, dt);
                sonarLine.positionCount = 0; glowLine.positionCount = 0; laserDot.gameObject.SetActive(false);
            }
            UpdateFx(dt);
            UpdateCamera(dt);
        }

        public void SetWinAnim(string anim)
        {
            if (meAv == null) return;
            meAv.winAnim = anim;
            if (!string.IsNullOrEmpty(anim)) meAv.FacingY = 180;
        }

        void SyncItems(Side side, float z)
        {
            foreach (var it in side.items)
            {
                if (!itemViews.TryGetValue(it, out var t) || t == null) { t = MakeItem(it); itemViews[it] = t; }
                float bob = it.kind == "barrel" ? 0 : Mathf.Sin(Time.time * 3 + it.seed) * .025f + .06f;
                t.localPosition = Arena.Wall(it.x, GameData.WH, z) + new Vector3(0, bob, 0);
                if (it.kind != "barrel") t.localRotation = Quaternion.Euler(0, Time.time * 60 + it.seed * 50, 0);
            }
            var dead = new List<Pickup>();
            foreach (var kv in itemViews) if (!duel.me.items.Contains(kv.Key) && !duel.bot.items.Contains(kv.Key)) dead.Add(kv.Key);
            foreach (var k in dead) { if (itemViews[k] != null) Destroy(itemViews[k].gameObject); itemViews.Remove(k); }
        }

        Transform MakeItem(Pickup it)
        {
            var root = new GameObject("Item_" + it.kind).transform; root.SetParent(world, false);
            ModelSpawn.SpawnCached("pickup_" + it.kind, () => Art.Pickup(it.kind), root, "Model");
            if (it.kind != "barrel")
            {
                var glow = Quad(root, Mats.Fade(new Color(it.col.r, it.col.g, it.col.b, .35f)), new Vector3(0, .005f, 0), new Vector3(.4f, .4f, 1));
                glow.localRotation = Quaternion.Euler(90, 0, 0);
                glow.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            return root;
        }

        void SyncMarkers()
        {
            var d = duel; var b = d.bot;
            float z = EN_Z - .015f;
            // Sonar: the bot's outline on its wall
            if (d.round == d.revealRound) DrawSil(sonarLine, Geo.Silhouette(b.x, b.crouch), z);
            else sonarLine.positionCount = 0;
            // Tracer rounds: the hole glows, and the bot's outline shows if he is near it
            Hole glow = d.bot.holes.Find(h => h.glowRound == d.round);
            if (glow != null)
            {
                var pts = new List<Vector3>();
                for (int i = 0; i < 32; i++) { float a = i / 32f * Mathf.PI * 2; pts.Add(Wall(glow.x + Mathf.Cos(a) * .7f, glow.y + Mathf.Sin(a) * .7f, z)); }
                glowLine.positionCount = pts.Count; glowLine.SetPositions(pts.ToArray());
                var s = Geo.Silhouette(b.x, b.crouch);
                if (Geo.CircleHitsSil(glow.x, glow.y, .7f, s) && d.round != d.revealRound) DrawSil(sonarLine, s, z);
            }
            else glowLine.positionCount = 0;
            // The bot's laser on your wall while it aims
            bool aiming = d.phase == Phase.Shoot && !d.attIsMe && d.baActive;
            laserDot.gameObject.SetActive(aiming);
            if (aiming)
            {
                laserDot.localPosition = Wall(d.baRx, d.baRy, MY_Z - .01f);
                laserDot.localScale = Vector3.one * (.06f + Mathf.Sin(Time.time * 10) * .01f);
            }
        }

        static void DrawSil(LineRenderer lr, Sil s, float z)
        {
            var pts = new List<Vector3>
            {
                Wall(s.bx0, s.by1, z), Wall(s.bx0, s.by0, z), Wall(s.hx - s.hr * .6f, s.by0, z),
            };
            for (int i = 0; i <= 16; i++)
            {
                float a = Mathf.PI * (1.25f - i / 16f * 1.5f) + Mathf.PI; // arc over the head
                pts.Add(Wall(s.hx + Mathf.Cos(a) * s.hr, s.hy + Mathf.Sin(a) * s.hr, z));
            }
            pts.Add(Wall(s.hx + s.hr * .6f, s.by0, z)); pts.Add(Wall(s.bx1, s.by0, z)); pts.Add(Wall(s.bx1, s.by1, z));
            lr.positionCount = pts.Count; lr.SetPositions(pts.ToArray());
        }

        // ---------------- Effects ----------------
        public Vector3 GunPos(bool me)
        {
            var d = duel;
            return me ? Wall(d.me.x + .3f, d.me.crouch ? 2.5f : 1.6f, ME_Z + .2f) : Wall(d.bot.x - .3f, d.bot.crouch ? 2.5f : 1.6f, BOT_Z - .2f);
        }

        // Point on the camera-facing face of a side's wall.
        public static Vector3 OnWall(bool mySide, float x, float y) => Wall(x, y, mySide ? MY_Z - .02f : EN_Z - .02f);

        public void OnShot(ShotInfo s)
        {
            bool tgtMine = !s.byMe;
            if (!s.byMe && botAv != null) botAv.SetWeapon(s.ammo.weapon);
            (s.byMe ? meAv : botAv)?.PlayShoot();
            Vector3 from = GunPos(s.byMe);
            foreach (var p in s.pts)
            {
                var to = OnWall(tgtMine, p.x, p.y);
                AddTracer(from, to, s.trail);
                int n = s.ammo.cls == AmmoClass.Explosive ? 28 : 7;
                for (int i = 0; i < n; i++)
                {
                    var c = s.fxCols[i % s.fxCols.Length];
                    var v = new Vector3(Random.Range(-1.1f, 1.1f), Random.Range(-.3f, 1.5f), tgtMine ? -Random.Range(.5f, 2f) : -Random.Range(.5f, 2f));
                    AddParticle(to, v, c, Random.Range(.03f, .06f), Random.Range(.4f, .9f));
                }
            }
            foreach (var h in s.hits)
            {
                var at = tgtMine ? Wall(h.x, h.y, ME_Z) : Wall(h.x, h.y, BOT_Z);
                for (int i = 0; i < 9; i++) AddParticle(at, Random.insideUnitSphere * 1.2f, new Color(1, .23f, .19f), Random.Range(.03f, .05f), Random.Range(.4f, .8f));
            }
            if (s.ammo.cls == AmmoClass.Explosive) shake = .5f;
            if (s.dmg > 0 && tgtMine) shake = Mathf.Max(shake, .5f);
        }

        public void OnBarrel(bool mySide, float x)
        {
            var at = Wall(x, 3.6f, mySide ? MY_ITEM_Z : BOT_ITEM_Z);
            for (int i = 0; i < 30; i++)
                AddParticle(at, new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(0, 2.5f), Random.Range(-1, 1)), i % 2 == 0 ? Pal.C("#ff9f1c") : Pal.C("#ffd166"), Random.Range(.05f, .1f), Random.Range(.5f, 1f));
            shake = Mathf.Max(shake, .6f);
        }

        public void OnSmoke(bool mySide)
        {
            for (int i = 0; i < 26; i++)
            {
                var at = Wall(Random.Range(0, GameData.COLS), Random.Range(1f, 4f), mySide ? ME_Z + .2f : BOT_Z - .2f);
                var p = AddParticle(at, new Vector3(Random.Range(-.15f, .15f), Random.Range(0, .2f), 0), new Color(.85f, .87f, .9f, .5f), Random.Range(.4f, .8f), Random.Range(1.4f, 2.2f));
                p.smoke = true; p.grav = 0;
            }
        }

        void AddTracer(Vector3 a, Vector3 b, Color c)
        {
            var go = new GameObject("Tracer"); go.transform.SetParent(world, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = Mats.Fade(c); lr.startWidth = .025f; lr.endWidth = .012f; lr.positionCount = 2;
            lr.SetPosition(0, a); lr.SetPosition(1, b); lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tracers.Add(new Tracer { lr = lr, life = .25f });
        }

        Particle AddParticle(Vector3 at, Vector3 v, Color c, float size, float life)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(world, false); go.transform.localPosition = at; go.transform.localScale = Vector3.one * size;
            go.transform.localRotation = Random.rotation;
            var m = Mats.Fade(c);
            var r = go.GetComponent<Renderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var p = new Particle { t = go.transform, v = v, life = life, max = life, grav = 4.5f, mat = m, size = size };
            parts.Add(p);
            return p;
        }

        void UpdateFx(float dt)
        {
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                var p = parts[i]; p.life -= dt;
                if (p.life <= 0) { Destroy(p.t.gameObject); Destroy(p.mat); parts.RemoveAt(i); continue; }
                p.v.y -= p.grav * dt; p.t.localPosition += p.v * dt;
                float k = Mathf.Clamp01(p.life / p.max);
                var c = p.mat.color; c.a = (p.smoke ? .5f : 1f) * k; p.mat.color = c;
                if (p.smoke) p.t.localScale = Vector3.one * p.size * (1.6f - k * .6f);
            }
            for (int i = tracers.Count - 1; i >= 0; i--)
            {
                var t = tracers[i]; t.life -= dt;
                if (t.life <= 0) { Destroy(t.lr.sharedMaterial); Destroy(t.lr.gameObject); tracers.RemoveAt(i); continue; }
                var c = t.lr.sharedMaterial.color; c.a = t.life / .25f; t.lr.sharedMaterial.color = c;
            }
        }

        // ---------------- Camera ----------------
        static readonly Vector3 HomePos = new Vector3(.9f, 1.55f, -3.4f), HomeLook = new Vector3(0, 1.05f, -.6f);

        void UpdateCamera(float dt)
        {
            Vector3 pos, look; float hHalf; // horizontal half-size to fit (metres) at the look distance
            switch (rig)
            {
                case Rig.Scope:
                    pos = new Vector3(0, 2.55f, -1.4f); look = new Vector3(0, 1.0f, EN_Z); hHalf = 2.15f; break;
                case Rig.Overview:
                    pos = new Vector3(0, 4.1f, -6.2f); look = new Vector3(0, 1.0f, 4.2f); hHalf = 2.05f; break;
                default:
                    float hx = duel.me != null && duel.phase == Phase.End ? (duel.me.x - GameData.COLS / 2f) * U : 0;
                    pos = HomePos + new Vector3(hx, 0, 0); look = HomeLook + new Vector3(hx, 0, 0); hHalf = 1.25f; break;
            }
            float k = 1 - Mathf.Exp(-dt * 5);
            camPos = Vector3.Lerp(camPos, pos, k); camLook = Vector3.Lerp(camLook, look, k);
            // Fit the walls' width whatever the phone's aspect ratio.
            float fitDist = rig == Rig.Scope ? Vector3.Distance(pos, new Vector3(0, 1, EN_Z)) : rig == Rig.Overview ? Mathf.Abs(pos.z - MY_Z) : Vector3.Distance(pos, look);
            float hfov = 2 * Mathf.Atan(hHalf / fitDist);
            float vfov = 2 * Mathf.Atan(Mathf.Tan(hfov / 2) / Mathf.Max(.3f, cam.aspect)) * Mathf.Rad2Deg;
            vfov = Mathf.Clamp(vfov, 25, 88);
            camFov = Mathf.Lerp(camFov, vfov, k);
            cam.fieldOfView = camFov;
            var p = camPos;
            if (shake > 0) { p += Random.insideUnitSphere * shake * .06f; shake = Mathf.Max(0, shake - dt * 1.6f); }
            cam.transform.position = p;
            cam.transform.LookAt(camLook);
        }

        // Screen point -> aim on the bot's wall (wall units). Returns false if the ray misses the wall plane.
        public bool ScreenToEnemyWall(Vector2 screen, out Vector2 wall)
        {
            var ray = cam.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.back, new Vector3(0, 0, EN_Z));
            wall = default;
            if (!plane.Raycast(ray, out float t)) return false;
            var w = ray.GetPoint(t);
            wall = new Vector2(w.x / U + GameData.COLS / 2f, GameData.WH - w.y / U);
            return true;
        }

        public Vector3 WorldOfText(bool mySide, float x, float y) => mySide ? Wall(x, y, ME_Z) : Wall(x, y, EN_Z - .05f);
    }
}
