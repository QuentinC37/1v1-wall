// 1V1 WALL - the duel rules, ported 1:1 from the HTML5 prototype v4.
// Pure game logic in "wall units": a wall is COLS (7) wide and WH (4) tall, y = 0 at the top.
// The 3D view reads this state and listens to IDuelView callbacks; it never changes the rules.
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Wall1v1
{
    public class Hole { public float x, y, r; public int seed; public int glowRound = -1; }

    public class Pickup
    {
        public string kind; // cash, crate, capsule, kit, barrel
        public Color col;
        public float x, seed;
        public int n;
        public string ammoId; public int ammoN;
    }

    public class Decoy { public float x; public int left; }

    public class EqStats
    {
        public float headMul = 1, dmgMul = 1, speed = 1;
        public int absorb, gadgetUses;
        public bool regen;
        public string gadget = "none";
    }

    public class Side
    {
        public bool isMe;
        public int hp = 100;
        public float x, vx, walk, hurt, hideFrom;
        public bool crouch, kitUsed, wasHit;
        public List<Hole> holes = new List<Hole>();
        public List<Pickup> items = new List<Pickup>();
        public SuitDef suit;
        public MatDef mat;
        public string style, decor;
        public Color gun;
        public EqStats eq;
        public int absorb, gadgetUses, burn, regen;
        public Dictionary<string, int> ammo;
        public Dictionary<string, int> cons;
        public Decoy decoy;

        public int Ammo(string a) => ammo.TryGetValue(a, out var n) ? n : 0;
        public int Cons(string k) => cons.TryGetValue(k, out var n) ? n : 0;
    }

    public struct Sil { public float hx, hy, hr, bx0, bx1, by0, by1; }

    public class ShotInfo
    {
        public bool byMe;
        public AmmoDef ammo;
        public float x, y;
        public List<Vector2> pts = new List<Vector2>();
        public List<Vector2> hits = new List<Vector2>();
        public Color trail;
        public Color[] fxCols;
        public int dmg;
        public bool head, absorbed, decoyHit;
    }

    public class EndResult
    {
        public bool win;
        public int trophies, dollars, myShots, myHits, myHead, botShots, botHits, picked, cash, healed;
        public string leagueUp = "";
        public string arena;
    }

    public interface IDuelView
    {
        void Banner(string text, string kind, float seconds);
        void Flash(string text, Color color);
        void FloatText(bool mySide, string text, Color color, float x, float y);
        void Shot(ShotInfo s);
        void WallsChanged();
        void Barrel(bool mySide, float x);
        void Smoke(bool mySide);
        void Say(bool me, string text);
        void ControlsChanged();
        void Sfx(string kind);
        void Vibrate();
        void MatchEnded(EndResult r);
    }

    public static class Geo
    {
        public static Sil Silhouette(float x, bool crouch)
        {
            return crouch
                // Matches the animated soldier (View/Art/CharacterBody.cs, Quaternius models): big cartoon head.
                ? new Sil { hx = x, hy = 2.17f, hr = .45f, bx0 = x - .5f, bx1 = x + .5f, by0 = 2.47f, by1 = 4 }
                : new Sil { hx = x, hy = 1.37f, hr = .58f, bx0 = x - .5f, bx1 = x + .5f, by0 = 1.96f, by1 = 4 };
        }
        public static string PointPart(Sil s, float x, float y)
        {
            if (Hyp(x - s.hx, y - s.hy) <= s.hr) return "head";
            if (x >= s.bx0 && x <= s.bx1 && y >= s.by0 && y <= s.by1) return "body";
            return null;
        }
        public static bool CircleHitsSil(float x, float y, float r, Sil s)
        {
            if (Hyp(x - s.hx, y - s.hy) <= r + s.hr) return true;
            float nx = Mathf.Clamp(x, s.bx0, s.bx1), ny = Mathf.Clamp(y, s.by0, s.by1);
            return Hyp(x - nx, y - ny) <= r;
        }
        public static bool Exposed(List<Hole> holes, float x, bool crouch)
        {
            var s = Silhouette(x, crouch);
            foreach (var h in holes) if (CircleHitsSil(h.x, h.y, h.r * .85f, s)) return true;
            return false;
        }
        public static float Hyp(float a, float b) => Mathf.Sqrt(a * a + b * b);
        public static float Gauss()
        {
            float u = 0, v = 0;
            while (u == 0) u = Random.value;
            while (v == 0) v = Random.value;
            return Mathf.Sqrt(-2 * Mathf.Log(u)) * Mathf.Cos(2 * Mathf.PI * v);
        }
    }

    public enum Phase { Home, Intro, Hide, Shoot, Result, End }
    public enum Mode { MyHide, BotHide, MyShoot, BotShoot, Wait }

    public class Duel
    {
        const int COLS = GameData.COLS, WH = GameData.WH;

        public IDuelView view;
        public Phase phase = Phase.Home;
        public bool attIsMe;           // who shoots this round
        public float timeLeft, phaseT;
        public int round;
        public LevelDef level;
        public string diff;
        public Side me, bot;
        public string botName;
        public string weapon = "falcon";
        public Dictionary<string, string> ammoSel;
        public Vector2 aim = new Vector2(3.5f, 3f);
        public float inputX;
        public bool inputCrouch;
        public int revealRound = -1, botRevealRound = -1, smokeRound = -1;

        // bot brain
        float beliefX = 3.5f, beliefS = 3f; bool beliefSeen; bool beliefSeenCrouch;
        float bbTx, bbLinger; bool bbCrouch; bool bbActive;
        public bool baActive; public string baAmmo; public float baRx, baRy; float baBias, baT, baSettle;

        float afterT; Action afterFn;
        bool introShown;
        int statCash, statPicked, statHealed, statMyShots, statMyHits, statMyHead, statBotShots, statBotHits;

        Profile P => Profile.P;

        public Mode Mode
        {
            get
            {
                if (phase == Phase.Hide) return attIsMe ? Mode.BotHide : Mode.MyHide;
                if (phase == Phase.Shoot) return attIsMe ? Mode.MyShoot : Mode.BotShoot;
                return Mode.Wait;
            }
        }
        public bool InMatch => phase == Phase.Intro || phase == Phase.Hide || phase == Phase.Shoot || phase == Phase.Result;
        public AmmoDef CurrentAmmo => GameData.Ammo[ammoSel[weapon]];

        // ---------------- Setup ----------------
        static EqStats MakeEq(Dictionary<string, string> sel)
        {
            string G(string k) => sel.TryGetValue(k, out var v) ? v : "none";
            var h = GameData.EqItem("head", G("head")); var b = GameData.EqItem("body", G("body"));
            var f = GameData.EqItem("feet", G("feet")); var g = GameData.EqItem("gadget", G("gadget"));
            return new EqStats { headMul = h.headMul, dmgMul = b.dmgMul, absorb = b.absorb, regen = b.regen, speed = f.speed, gadget = g.id, gadgetUses = g.uses };
        }

        static Side NewSide(bool isMe, float x, SuitDef suit, string matId, Dictionary<string, string> eqSel,
            Dictionary<string, int> ammo, Dictionary<string, int> cons, string decor)
        {
            var eq = MakeEq(eqSel);
            var m = GameData.Mats[matId];
            return new Side
            {
                isMe = isMe, x = x, suit = suit, mat = m, style = m.style, decor = decor, eq = eq, absorb = eq.absorb,
                gadgetUses = eq.gadgetUses, ammo = ammo, cons = cons, hideFrom = x
            };
        }

        public void StartMatch()
        {
            level = GameData.LevelOf(P.level); diff = P.diff;
            var ammo = GameData.BaseAmmo();
            foreach (var k in GameData.Specials) ammo[k] = P.Stock(k);
            var cons = new Dictionary<string, int> { ["capsule"] = P.Cons("capsule"), ["kit"] = P.Cons("kit"), ["injection"] = P.Cons("injection") };
            GameData.Suits.TryGetValue(P.cosSuit, out var mySuit);
            me = NewSide(true, 3.5f, mySuit ?? GameData.Suits["azur"], P.eqWall, P.EquipMap(), ammo, cons, P.cosDecor);
            var gun = GameData.CosOf(P.cosGun);
            me.gun = gun != null ? gun.col : new Color(.14f, .15f, .18f);

            var D = GameData.Diffs[diff];
            var botAmmo = GameData.BaseAmmo(); botAmmo["slug"] = 1; botAmmo["pierce"] = diff == "hard" ? 2 : 0;
            var decors = new[] { "decor_none", "decor_flag", "decor_tag" };
            // On the Neon level the bot's wall is painted with the neon style, the material stays brick.
            bot = NewSide(false, Random.Range(.8f, 6.2f), GameData.BotSuit, level.mat, D.eq, botAmmo,
                new Dictionary<string, int> { ["capsule"] = 0, ["kit"] = 0, ["injection"] = 0 }, decors[Random.Range(0, 3)]);
            bot.style = level.style;
            bot.gun = new Color(.16f, .13f, .14f);
            botName = GameData.BotNames[Random.Range(0, GameData.BotNames.Length)];

            weapon = "falcon";
            ammoSel = new Dictionary<string, string> { ["falcon"] = "std", ["hail"] = "buck", ["ram"] = "rocket", ["pistol"] = "pistol", ["bow"] = "sonar" };
            aim = new Vector2(3.5f, 3f); inputX = 0; inputCrouch = false;
            beliefX = 3.5f; beliefS = 3f; beliefSeen = false;
            bbActive = false; baActive = false; afterFn = null; round = 0;
            revealRound = botRevealRound = smokeRound = -1;
            statCash = statPicked = statHealed = statMyShots = statMyHits = statMyHead = statBotShots = statBotHits = 0;
            phase = Phase.Intro; phaseT = 0; introShown = false;
            view.WallsChanged(); view.ControlsChanged();
        }

        // ---------------- Loop ----------------
        public void Tick(float dt)
        {
            if (InMatch)
            {
                phaseT += dt;
                bool meMoves = phase == Phase.Hide && !attIsMe;
                MoveSide(me, meMoves ? inputX : 0, meMoves ? inputCrouch : me.crouch, dt);
                if (phase == Phase.Hide && attIsMe) BotHideUpdate(dt); else MoveSide(bot, 0, bot.crouch, dt);

                if (phase == Phase.Intro)
                {
                    if (phaseT >= .2f && !introShown) { introShown = true; view.Flash("PRÊT ?", Color.white); }
                    if (phaseT >= 2f) StartRound(false);
                }
                else if ((phase == Phase.Hide && !attIsMe) || phase == Phase.Shoot)
                {
                    int prev = Mathf.CeilToInt(timeLeft);
                    timeLeft -= dt;
                    int tl = Mathf.CeilToInt(Mathf.Max(0, timeLeft));
                    if (tl < prev && tl <= 3 && tl > 0) view.Sfx("tick");
                    if (phase == Phase.Hide) { if (timeLeft <= 0) StartShoot(); }
                    else if (!attIsMe) BotAttackUpdate(dt);
                    else if (timeLeft <= 0) { view.Banner("Tir automatique", "info", .9f); PlayerFire(); }
                }
            }
            if (afterFn != null) { afterT -= dt; if (afterT <= 0) { var f = afterFn; afterFn = null; f(); } }
        }

        void Later(float sec, Action fn) { afterT = sec; afterFn = fn; }

        // A round = the defender hides (moves, picks up, heals), THEN the attacker shoots. Never both at once.
        void StartRound(bool meAttacks)
        {
            attIsMe = meAttacks; round++;
            foreach (var side in new[] { me, bot })
            {
                if (side.burn > 0) { side.burn--; side.hp = Mathf.Max(0, side.hp - 5); side.hurt = .6f; PushText(side, "Brûlure −5", new Color(1f, .62f, .11f)); }
                if (side.regen > 0 && side.hp > 0) { side.regen--; side.hp = Mathf.Min(100, side.hp + 5); PushText(side, "Régén +5", new Color(.21f, .82f, .54f)); }
            }
            if (me.hp <= 0) { EndMatch(false); return; }
            if (bot.hp <= 0) { EndMatch(true); return; }
            phase = Phase.Hide; phaseT = 0;
            if (!meAttacks)
            {
                timeLeft = GameData.HIDE_TIME; me.hideFrom = me.x; inputCrouch = me.crouch; SpawnItems(me);
                view.Flash("CACHE-TOI", new Color(.35f, .63f, 1f));
            }
            else
            {
                timeLeft = 0; bot.hideFrom = bot.x; SpawnItems(bot); BotHidePlan();
                view.Flash("IL SE CACHE", new Color(1f, .78f, .24f));
            }
            view.ControlsChanged();
        }

        public void StartShoot()
        {
            if (phase != Phase.Hide) return;
            phase = Phase.Shoot; phaseT = 0; timeLeft = GameData.SHOOT_TIME; inputX = 0;
            if (attIsMe)
            {
                view.Flash("TIRE !", new Color(1f, .42f, .37f));
                if (me.Ammo(ammoSel[weapon]) <= 0) PickAvailable();
            }
            else
            {
                BotPerceive(); BotTurnStart();
                view.Flash("LE BOT VISE", new Color(1f, .42f, .37f));
            }
            view.ControlsChanged();
        }

        void EndShot(Action next) { phase = Phase.Result; phaseT = 0; baActive = false; view.ControlsChanged(); Later(1.4f, next); }

        public int WeaponAmmo(Side side, string w)
        {
            int n = 0;
            foreach (var a in GameData.Weapons[w].ammo) if (a != "pistol") n += side.Ammo(a);
            return n;
        }

        public void PickAvailable()
        {
            var a = ammoSel[weapon];
            if (me.Ammo(a) > 0) return;
            foreach (var x in GameData.Weapons[weapon].ammo) if (me.Ammo(x) > 0) { ammoSel[weapon] = x; return; }
            foreach (var w in new[] { "falcon", "hail", "ram", "bow", "pistol" })
                foreach (var y in GameData.Weapons[w].ammo)
                    if (me.Ammo(y) > 0) { weapon = w; ammoSel[w] = y; return; }
        }

        // ---------------- Movement ----------------
        void MoveSide(Side m, float ix, bool crouch, float dt)
        {
            m.crouch = crouch;
            float speed = (crouch ? .9f : 2.2f) * m.eq.speed;
            m.vx += (ix * speed - m.vx) * Mathf.Min(1, dt * 12);
            float nx = Mathf.Clamp(m.x + m.vx * dt, .45f, COLS - .45f);
            if (nx == m.x) m.vx = 0;
            m.x = nx;
            float sp = Mathf.Abs(m.vx);
            if (sp > .12f) m.walk += sp * dt * 5.5f; else m.walk *= .9f;
            m.hurt = Mathf.Max(0, m.hurt - dt * 2);
            if (phase == Phase.Hide && m.items.Count > 0) Collect(m);
        }

        // ---------------- Pickups ----------------
        static readonly (string kind, float w, string col)[] ItemTable =
        {
            ("cash", .26f, "#6fe39a"), ("crate", .32f, "#ffc83d"), ("capsule", .16f, "#ff6b9a"), ("kit", .04f, "#ff4b5c"), ("barrel", .12f, "#ff5a3a"),
        };

        void SpawnItems(Side side)
        {
            if (side.items.Count >= 4) return;
            int k = Random.value < .45f ? 2 : 1;
            for (int i = 0; i < k; i++)
            {
                float total = 0; foreach (var t in ItemTable) total += t.w;
                float r = Random.value * total; var it = ItemTable[0];
                foreach (var t in ItemTable) { r -= t.w; if (r <= 0) { it = t; break; } }
                float x; int tries = 0;
                do { x = Random.Range(.5f, COLS - .5f); }
                while ((Mathf.Abs(x - side.x) < 1 || side.items.Exists(o => Mathf.Abs(o.x - x) < .7f)) && ++tries < 25);
                ColorUtility.TryParseHtmlString(it.col, out var col);
                var o2 = new Pickup { kind = it.kind, col = col, x = x, seed = Random.value * 6 };
                if (it.kind == "cash") o2.n = Random.value < .7f ? 15 : 30;
                if (it.kind == "crate")
                {
                    float r2 = Random.value;
                    if (r2 < .4f) { o2.ammoId = "std"; o2.ammoN = 2; }
                    else if (r2 < .62f) { o2.ammoId = "buck"; o2.ammoN = 1; }
                    else if (r2 < .78f) { o2.ammoId = "rocket"; o2.ammoN = 1; }
                    else { o2.ammoId = GameData.Specials[Random.Range(0, GameData.Specials.Length)]; o2.ammoN = 1; }
                }
                side.items.Add(o2);
            }
        }

        public static string ItemLabel(Pickup o)
        {
            switch (o.kind)
            {
                case "cash": return "+" + o.n + " $";
                case "crate": return "+" + o.ammoN + " " + GameData.Ammo[o.ammoId].name;
                case "capsule": return "+1 capsule";
                case "kit": return "+1 trousse";
            }
            return "";
        }

        void Collect(Side side)
        {
            var got = side.items.FindAll(o => o.kind != "barrel" && Mathf.Abs(o.x - side.x) < .38f);
            foreach (var it in got)
            {
                side.items.Remove(it);
                if (it.kind == "cash") { if (side.isMe) statCash += it.n; }
                else if (it.kind == "crate") side.ammo[it.ammoId] = side.Ammo(it.ammoId) + it.ammoN;
                else side.cons[it.kind] = side.Cons(it.kind) + 1;
                if (side.isMe)
                {
                    statPicked++; view.FloatText(true, ItemLabel(it), it.col, it.x, 1.2f); view.Sfx("pickup"); view.Vibrate(); view.ControlsChanged();
                }
                else if (it.kind == "capsule" && side.hp <= 75) { side.cons["capsule"]--; Heal(side, 25); }
            }
        }

        void Heal(Side side, int n)
        {
            int before = side.hp; side.hp = Mathf.Min(100, side.hp + n);
            if (side.isMe) statHealed += side.hp - before;
            PushText(side, "+" + (side.hp - before) + " PV", new Color(.21f, .82f, .54f)); view.Sfx("heal");
        }

        void PushText(Side side, string txt, Color c) => view.FloatText(side.isMe, txt, c, side.x, 1.2f);

        // Consumables: using one takes your hiding phase
        public void UseConsumable(string kind)
        {
            if (Mode != Mode.MyHide) return;
            if (me.Cons(kind) <= 0) return;
            if (kind == "kit" && me.kitUsed) return;
            if (kind == "injection" && me.hp >= 20) { view.Banner("Injection : seulement sous 20 PV", "info", 1.3f); return; }
            if (me.hp >= 100) { view.Banner("Tu as déjà 100 PV", "info", 1.1f); return; }
            me.cons[kind]--; if (kind == "kit") me.kitUsed = true;
            Heal(me, kind == "capsule" ? 25 : kind == "kit" ? 50 : 100);
            view.Banner("Soigné. Ta phase se termine", "good", 1.2f);
            inputX = 0; StartShoot();
        }

        public void UseGadget()
        {
            var m = Mode;
            if (me.gadgetUses <= 0) return;
            if (me.eq.gadget == "decoy" && m == Mode.MyHide)
            {
                me.decoy = new Decoy { x = me.x, left = 2 }; me.gadgetUses--; view.Banner("Leurre posé : éloigne-toi", "info", 1.3f);
            }
            else if (me.eq.gadget == "repair" && m == Mode.MyHide)
            {
                if (me.holes.Count == 0) { view.Banner("Aucun trou à boucher", "info", 1f); return; }
                var s = Geo.Silhouette(me.x, me.crouch);
                int best = 0; float bd = 1e9f;
                for (int i = 0; i < me.holes.Count; i++)
                {
                    var h = me.holes[i]; float d = Geo.Hyp(h.x - me.x, h.y - (s.hy + 1));
                    if (d < bd) { bd = d; best = i; }
                }
                me.holes.RemoveAt(best); me.gadgetUses--; view.WallsChanged(); view.Banner("Trou bouché", "good", 1f);
            }
            else if (me.eq.gadget == "sensor" && m == Mode.MyShoot)
            {
                me.gadgetUses--; bool moved = Mathf.Abs(bot.x - bot.hideFrom) > .3f;
                view.Banner(moved ? "Capteur : il a bougé pendant sa phase" : "Capteur : il n'a pas bougé", "info", 1.7f);
            }
            view.ControlsChanged();
        }

        // ---------------- Bot: honest perception ----------------
        // The bot only knows: where it last hit you, what shows through the holes of YOUR wall, its sonar.
        void BotPerceive()
        {
            beliefS = Mathf.Min(3.2f, beliefS + GameData.Diffs[diff].decay); beliefSeen = false;
            if (round == smokeRound) { beliefS = Mathf.Max(beliefS, 2.2f); return; }
            if (round == botRevealRound || Geo.Exposed(me.holes, me.x, me.crouch)) { beliefX = me.x; beliefS = .06f; beliefSeen = true; beliefSeenCrouch = me.crouch; }
            else if (me.decoy != null && Geo.Exposed(me.holes, me.decoy.x, false)) { beliefX = me.decoy.x; beliefS = .06f; beliefSeen = true; beliefSeenCrouch = false; }
        }

        (float x, bool cr) PickSpot()
        {
            float bx = 0; bool bcr = false; float bs = -1e9f;
            for (int i = 0; i < 16; i++)
            {
                Pickup it = bot.items.Count > 0 && Random.value < .5f ? bot.items[Random.Range(0, bot.items.Count)] : null;
                float x = it != null ? it.x : Random.Range(.6f, COLS - .6f); bool cr = Random.value < .4f;
                float s = it != null && it.kind != "barrel" ? 1.5f : 0;
                if (Geo.Exposed(bot.holes, x, cr)) s -= 100;
                if (bot.items.Exists(o => o.kind == "barrel" && Mathf.Abs(o.x - x) < 1)) s -= 3;
                if (bot.wasHit) s += Mathf.Min(2.5f, Mathf.Abs(x - bot.x)) * 2;
                s -= Mathf.Abs(x - bot.x) * .3f; s += Random.Range(0f, 1.5f);
                if (s > bs) { bs = s; bx = x; bcr = cr; }
            }
            return (bx, bcr);
        }

        void BotHidePlan()
        {
            if (bot.hp <= 50 && bot.Cons("capsule") > 0)
            {
                bot.cons["capsule"]--; Heal(bot, 25);
                bbTx = bot.x; bbCrouch = bot.crouch; bbLinger = .8f; bbActive = true; return;
            }
            bool stay = !bot.wasHit && !Geo.Exposed(bot.holes, bot.x, bot.crouch) && Random.value < .3f;
            float px; bool pcr;
            if (stay)
            {
                px = bot.x; pcr = Random.value < .5f ? bot.crouch : !bot.crouch;
                if (Geo.Exposed(bot.holes, bot.x, pcr)) pcr = bot.crouch;
            }
            else { var p = PickSpot(); px = p.x; pcr = p.cr; }
            bbTx = px; bbCrouch = pcr; bbLinger = Random.Range(.6f, 1.4f); bbActive = true;
            bot.wasHit = false;
        }

        void BotHideUpdate(float dt)
        {
            if (!bbActive) return;
            float dx = bbTx - bot.x;
            float ix = Mathf.Abs(dx) < .06f ? 0 : Mathf.Clamp(dx * 2.2f, -1, 1);
            MoveSide(bot, ix, bbCrouch, dt);
            if (ix == 0 && Mathf.Abs(bot.vx) < .05f) { bbLinger -= dt; if (bbLinger <= 0 && phaseT > 1.2f) StartShoot(); }
        }

        void BotTurnStart()
        {
            var D = GameData.Diffs[diff];
            string a = "std";
            if (beliefS > 1.7f && bot.Ammo("rocket") > 0 && Random.value < .45f) a = "rocket";
            else if (beliefS > .8f && bot.Ammo("buck") > 0) a = "buck";
            else if (beliefS > .45f && bot.Ammo("slug") > 0) a = "slug";
            if (a == "std" && me.mat.armor >= .2f && bot.Ammo("pierce") > 0) a = "pierce";
            if (bot.Ammo(a) <= 0) a = "pistol";
            baActive = true; baAmmo = a; baRx = Random.Range(.8f, 6.2f); baRy = Random.Range(1.8f, 3f);
            baBias = Geo.Gauss() * D.err; baT = 0; baSettle = Random.Range(D.settleMin, D.settleMax);
        }

        void BotAttackUpdate(float dt)
        {
            if (!baActive) return;
            var D = GameData.Diffs[diff]; baT += dt;
            float tx = Mathf.Clamp(beliefX + baBias * (.4f + Mathf.Min(beliefS, 1.5f) * .6f), .3f, COLS - .3f);
            float ty = baAmmo == "rocket" ? 2.6f : 3.0f; // body height hits both stances
            if (beliefSeen && GameData.Ammo[baAmmo].head > 0) ty = beliefSeenCrouch ? 2.05f : (D.head ? 1.0f : 2.0f);
            float dx = tx - baRx, dy = ty - baRy, d = Geo.Hyp(dx, dy), sp = 3.2f * dt;
            if (d > sp) { baRx += dx / d * sp; baRy += dy / d * sp; } else { baRx = tx; baRy = ty; }
            bool ready = (baT > baSettle) || (baT > 1.1f && beliefS < .3f) || timeLeft < .7f;
            if ((ready && d < .12f) || timeLeft <= 0) BotFire();
        }

        void BotFire()
        {
            if (!baActive) return;
            var res = Fire(false, baAmmo, baRx, baRy);
            statBotShots++;
            if (me.decoy != null) { me.decoy.left--; if (me.decoy.left <= 0) me.decoy = null; }
            if (res.decoyHit) view.Banner("Il a tiré sur ton leurre !", "good", 1.4f);
            else if (res.absorbed) view.Banner("Ton gilet a tout absorbé !", "good", 1.4f);
            else if (res.dmg > 0)
            {
                statBotHits++; beliefX = baRx; beliefS = .3f;
                view.Banner(res.head ? "Tête ! −" + res.dmg : "Touché ! −" + res.dmg, "bad", 1.3f); view.Vibrate();
            }
            else view.Banner("Raté ! Bien caché", "good", 1.2f);
            if (Random.value < .2f) view.Say(false, GameData.BotLines[Random.Range(0, GameData.BotLines.Length)]);
            EndShot(() => { if (me.hp <= 0) EndMatch(false); else StartRound(true); });
        }

        // ---------------- Shooting ----------------
        public void MainAction()
        {
            var m = Mode;
            if (m == Mode.MyHide) StartShoot(); else if (m == Mode.MyShoot) PlayerFire();
        }

        public void PlayerFire()
        {
            if (Mode != Mode.MyShoot) return;
            PickAvailable();
            var a = ammoSel[weapon];
            var res = Fire(true, a, aim.x, aim.y);
            statMyShots++;
            var A = GameData.Ammo[a];
            if (A.smoke) view.Banner("Fumigène : le bot ne te verra pas au prochain tir", "info", 1.6f);
            else if (A.sonar) view.Banner("Carreau sonar : tu verras sa silhouette au prochain tour", "info", 1.7f);
            else if (res.absorbed) view.Banner("Son gilet a absorbé le tir", "bad", 1.3f);
            else if (res.dmg > 0)
            {
                statMyHits++; if (res.head) statMyHead++; bot.wasHit = true;
                view.Banner(res.head ? "En pleine tête ! −" + res.dmg : "Touché ! −" + res.dmg, "good", 1.3f); view.Vibrate();
            }
            else view.Banner("Raté… le trou reste", "bad", 1.1f);
            EndShot(() => { if (bot.hp <= 0) EndMatch(true); else StartRound(false); });
        }

        List<Vector2> ShotPts(AmmoDef A, float x, float y)
        {
            var pts = new List<Vector2> { new Vector2(x, y) };
            if (A.pellets == 0) return pts;
            for (int i = 0; i < A.pellets - 1; i++)
            {
                float ang = i * 2 * Mathf.PI / (A.pellets - 1) + Random.value * .6f, r = .38f + Random.value * .34f;
                pts.Add(new Vector2(x + Mathf.Cos(ang) * r, y + Mathf.Sin(ang) * r));
            }
            return pts;
        }

        struct Dmg { public int dmg; public bool absorbed; }

        Dmg ApplyDamage(Side t, float raw, bool head, AmmoClass cls)
        {
            if (raw <= 0) return new Dmg();
            float d = raw;
            if (head) d *= t.eq.headMul;
            if (cls == AmmoClass.Bullet || cls == AmmoClass.Pellet) d *= (1 - t.mat.armor);
            if (t.absorb > 0) { t.absorb--; return new Dmg { absorbed = true }; }
            int di = Mathf.Max(1, Mathf.RoundToInt(d * t.eq.dmgMul));
            t.hp = Mathf.Max(0, t.hp - di);
            if (t.eq.regen) t.regen = 3;
            return new Dmg { dmg = di };
        }

        ShotInfo Fire(bool byMe, string a, float x, float y)
        {
            Side src = byMe ? me : bot, tgt = byMe ? bot : me;
            var A = GameData.Ammo[a];
            if (!A.infinite) src.ammo[a] = Mathf.Max(0, src.Ammo(a) - 1);
            var trailCos = GameData.CosOf(P.cosTrail);
            var info = new ShotInfo
            {
                byMe = byMe, ammo = A, x = x, y = y,
                trail = byMe ? (trailCos != null ? trailCos.col : new Color(1f, .86f, .55f)) : new Color(1f, .55f, .47f),
            };
            if (A.smoke)
            {
                // fired at your own feet: smoke hides you during the opponent's next shot
                if (byMe) smokeRound = round + 1;
                view.Smoke(byMe); view.Sfx("boom");
                return info;
            }
            info.pts = ShotPts(A, x, y);
            float holeR = A.holeR * (A.cls == AmmoClass.Explosive ? tgt.mat.expMul : tgt.mat.holeMul);
            var s = Geo.Silhouette(tgt.x, tgt.crouch);
            float raw = 0; bool head = false;
            // the decoy soaks the shot if it is hit first
            bool decoyHit = false;
            if (tgt.decoy != null)
            {
                var ds = Geo.Silhouette(tgt.decoy.x, false);
                bool hitD = info.pts.Exists(p => Geo.PointPart(ds, p.x, p.y) != null) || (A.cls == AmmoClass.Explosive && Geo.CircleHitsSil(x, y, holeR, ds));
                if (hitD) { decoyHit = true; tgt.decoy = null; }
            }
            if (!decoyHit)
            {
                if (A.cls == AmmoClass.Explosive) { if (Geo.CircleHitsSil(x, y, holeR, s)) { raw = A.dmg; info.hits.Add(new Vector2(x, y)); } }
                else foreach (var p in info.pts)
                    {
                        var part = Geo.PointPart(s, p.x, p.y);
                        if (part == "head") { raw += A.head; head = true; info.hits.Add(p); }
                        else if (part == "body") { raw += A.body; info.hits.Add(p); }
                    }
            }
            if (A.sonar) { raw = 0; if (byMe) revealRound = round + 2; else botRevealRound = round + 2; }
            var res = ApplyDamage(tgt, raw, head, A.cls);
            if (res.dmg > 0 && A.burn > 0) tgt.burn = A.burn;

            var holeCos = GameData.CosOf(P.cosHole);
            info.fxCols = byMe ? (holeCos?.cols ?? new[] { new Color(.79f, .64f, .48f) })
                : tgt.style == "ice" ? new[] { new Color(.91f, .97f, 1f) } : tgt.style == "metal" ? new[] { new Color(1f, .7f, .48f) } : new[] { new Color(.79f, .64f, .48f) };
            foreach (var p in info.pts)
            {
                if (p.x < 0 || p.x > COLS || p.y < 0 || p.y > WH) continue;
                var h = new Hole { x = p.x, y = p.y, r = holeR, seed = Random.Range(1, int.MaxValue) };
                if (A.tracer && byMe) h.glowRound = round + 2;
                tgt.holes.Add(h);
                foreach (var b in tgt.items.FindAll(o => o.kind == "barrel"))
                    if (Mathf.Abs(p.x - b.x) < .24f + (A.cls == AmmoClass.Explosive ? holeR : 0) && p.y > 3.3f) ExplodeBarrel(tgt, b);
            }
            info.dmg = res.dmg; info.absorbed = res.absorbed; info.head = head && res.dmg > 0; info.decoyHit = decoyHit;
            if (res.dmg > 0) { tgt.hurt = 1; view.FloatText(!byMe, "−" + res.dmg, head ? new Color(1f, .82f, .4f) : new Color(1f, .42f, .37f), x, y - .3f); }
            if (res.absorbed) view.FloatText(!byMe, "Absorbé", Color.white, x, y - .3f);
            view.Shot(info);
            view.Sfx("shot_" + A.weapon);
            view.Sfx(A.cls == AmmoClass.Explosive ? "boom" : "impact");
            if (res.dmg > 0) view.Sfx("hit");
            view.WallsChanged();
            return info;
        }

        void ExplodeBarrel(Side side, Pickup b)
        {
            side.items.Remove(b);
            side.holes.Add(new Hole { x = b.x, y = 3.6f, r = .45f * side.mat.expMul, seed = Random.Range(1, int.MaxValue) });
            view.Barrel(side.isMe, b.x);
            if (Mathf.Abs(side.x - b.x) < 1.1f)
            {
                var r = ApplyDamage(side, 18, false, AmmoClass.Explosive);
                if (r.dmg > 0) { side.hurt = 1; PushText(side, "Baril −" + r.dmg, new Color(1f, .62f, .11f)); }
            }
            view.Banner("Baril explosé !", "info", 1.1f);
        }

        void EndMatch(bool win)
        {
            if (phase == Phase.End) return;
            phase = Phase.End; view.ControlsChanged();
            int dT = win ? 30 : -10, dC = (win ? 60 : 20) + statMyHead * 5 + statCash;
            P.trophies = Mathf.Max(0, P.trophies + dT); P.dollars += dC;
            foreach (var k in GameData.Specials) P.SetStock(k, me.Ammo(k));
            P.SetCons("capsule", me.Cons("capsule")); P.SetCons("kit", me.Cons("kit")); P.SetCons("injection", me.Cons("injection"));
            P.misWin += win ? 1 : 0; P.misHead += statMyHead; P.misPick += statPicked;
            int li = GameData.LeagueIdx(P.trophies); string leagueUp = "";
            if (li > P.leagueMax)
            {
                P.leagueMax = li; P.diamonds += 20; P.SetCons("injection", P.Cons("injection") + 1);
                leagueUp = "Nouvelle ligue " + GameData.Leagues[li].name + " : +20 diamants et 1 injection";
            }
            P.Save();
            var r = new EndResult
            {
                win = win, trophies = dT, dollars = dC, myShots = statMyShots, myHits = statMyHits, myHead = statMyHead,
                botShots = statBotShots, botHits = statBotHits, picked = statPicked, cash = statCash, healed = statHealed,
                leagueUp = leagueUp, arena = level.name
            };
            Later(.9f, () => view.MatchEnded(r));
        }

        public void Quit() { phase = Phase.Home; afterFn = null; }

        // ---------------- Helpers for the view ----------------
        public bool MeExposed => Geo.Exposed(me.holes, me.x, me.crouch);
        public bool MeHiddenBySmoke => round == smokeRound || (phase == Phase.Result && round + 1 == smokeRound);
        public bool SmokeActiveForMe => round == smokeRound || round + 1 == smokeRound;
    }
}
