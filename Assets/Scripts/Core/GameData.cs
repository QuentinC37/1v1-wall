// 1V1 WALL - game data, ported from the HTML5 prototype v4.
// Every number here is a first guess, to tune in playtests.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public enum AmmoClass { Bullet, Pierce, Pellet, Explosive, None }

    public class WeaponDef
    {
        public string id, name, kind;
        public string[] ammo;
    }

    public class AmmoDef
    {
        public string id, weapon, name, desc;
        public float holeR;
        public int head, body, dmg, pellets, burn;
        public AmmoClass cls = AmmoClass.Bullet;
        public bool tracer, smoke, sonar, infinite;
    }

    public class MatDef
    {
        public string id, name, style, desc;
        public float armor, holeMul = 1f, expMul = 1f;
        public int price = -1; // -1 = not for sale
    }

    public class LevelDef
    {
        public string id, name, note, mat, style, deco;
        public Color skyTop, skyBottom, ground;
    }

    public class DiffDef
    {
        public float err, decay, settleMin, settleMax;
        public bool head;
        public Dictionary<string, string> eq;
    }

    public class EquipItem
    {
        public string id, name, ic, desc;
        public int price, uses, absorb;
        public float headMul = 1f, dmgMul = 1f, speed = 1f;
        public bool regen;
    }

    public class EquipSlot
    {
        public string id, label;
        public List<EquipItem> items;
    }

    public class SuitDef
    {
        public Color suit, dark, pants, helmet, visor, skin;
        public bool glow;
    }

    public class CosDef
    {
        public string id, cat, name;
        public bool gems; // true = paid with diamonds
        public int price;
        public Color col;
        public Color[] cols;
    }

    public class ShopItem
    {
        public string id, ic, name, desc, cons, ammo;
        public int price, n;
    }

    public class League { public string name; public int min; }
    public class Mission { public string id, text; public int goal, reward; }

    public static class GameData
    {
        public const int COLS = 7, WH = 4;
        public const float HIDE_TIME = 6f, SHOOT_TIME = 8f;

        static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

        public static readonly Dictionary<string, WeaponDef> Weapons = new Dictionary<string, WeaponDef>
        {
            ["falcon"] = new WeaponDef { id = "falcon", name = "Faucon", kind = "précision", ammo = new[] { "std", "pierce", "tracer", "fire" } },
            ["hail"] = new WeaponDef { id = "hail", name = "Grêle", kind = "pompe", ammo = new[] { "buck", "slug" } },
            ["ram"] = new WeaponDef { id = "ram", name = "Bélier", kind = "roquettes", ammo = new[] { "rocket", "smoke" } },
            ["pistol"] = new WeaponDef { id = "pistol", name = "Pistolet", kind = "secours", ammo = new[] { "pistol" } },
            ["bow"] = new WeaponDef { id = "bow", name = "Arbalète", kind = "sonar", ammo = new[] { "sonar" } },
        };
        public static readonly string[] WeaponOrder = { "falcon", "hail", "ram", "pistol", "bow" };

        public static readonly Dictionary<string, AmmoDef> Ammo = new Dictionary<string, AmmoDef>
        {
            ["std"] = new AmmoDef { id = "std", weapon = "falcon", name = "Standard", holeR = .10f, head = 60, body = 34, desc = "Petit trou, dégâts normaux" },
            ["pierce"] = new AmmoDef { id = "pierce", weapon = "falcon", name = "Perforante", holeR = .09f, head = 46, body = 26, cls = AmmoClass.Pierce, desc = "Ignore le blindage, dégâts réduits" },
            ["tracer"] = new AmmoDef { id = "tracer", weapon = "falcon", name = "Traçante", holeR = .10f, head = 54, body = 30, tracer = true, desc = "Le trou s'éclaire au tour suivant" },
            ["fire"] = new AmmoDef { id = "fire", weapon = "falcon", name = "Incendiaire", holeR = .10f, head = 50, body = 28, burn = 2, desc = "Brûle 5 PV par tour, 2 tours" },
            ["buck"] = new AmmoDef { id = "buck", weapon = "hail", name = "Chevrotine", holeR = .075f, head = 11, body = 7, cls = AmmoClass.Pellet, pellets = 7, desc = "Large zone, petits plombs" },
            ["slug"] = new AmmoDef { id = "slug", weapon = "hail", name = "Slug", holeR = .2f, head = 50, body = 30, desc = "Un gros trou, précis" },
            ["rocket"] = new AmmoDef { id = "rocket", weapon = "ram", name = "Explosive", holeR = .6f, dmg = 22, cls = AmmoClass.Explosive, desc = "Grand trou, peu de dégâts" },
            ["smoke"] = new AmmoDef { id = "smoke", weapon = "ram", name = "Fumigène", holeR = 0, smoke = true, cls = AmmoClass.None, desc = "Te cache au prochain tir du bot" },
            ["pistol"] = new AmmoDef { id = "pistol", weapon = "pistol", name = "Balle", holeR = .07f, head = 30, body = 15, infinite = true, desc = "Illimité, faibles dégâts" },
            ["sonar"] = new AmmoDef { id = "sonar", weapon = "bow", name = "Carreau sonar", holeR = .05f, sonar = true, desc = "Montre sa silhouette au tour suivant" },
        };
        public static readonly string[] Specials = { "pierce", "tracer", "fire", "slug", "smoke", "sonar" };
        public static Dictionary<string, int> BaseAmmo() => new Dictionary<string, int> { ["std"] = 4, ["buck"] = 2, ["rocket"] = 1, ["pistol"] = 999 };

        public static readonly Dictionary<string, DiffDef> Diffs = new Dictionary<string, DiffDef>
        {
            ["easy"] = new DiffDef { err = 1.5f, decay = .95f, head = false, settleMin = 2.2f, settleMax = 5.2f, eq = new Dictionary<string, string>() },
            ["normal"] = new DiffDef { err = .95f, decay = .7f, head = true, settleMin = 1.6f, settleMax = 4.4f, eq = new Dictionary<string, string> { ["head"] = "helmet" } },
            ["hard"] = new DiffDef { err = .32f, decay = .55f, head = true, settleMin = 1.2f, settleMax = 3.4f, eq = new Dictionary<string, string> { ["head"] = "helmet", ["body"] = "lightvest" } },
        };
        public static readonly string[] DiffOrder = { "easy", "normal", "hard" };
        public static readonly Dictionary<string, string> DiffNames = new Dictionary<string, string> { ["easy"] = "Facile", ["normal"] = "Normal", ["hard"] = "Difficile" };

        public static readonly Dictionary<string, MatDef> Mats = new Dictionary<string, MatDef>
        {
            ["brick"] = new MatDef { id = "brick", name = "Brique", style = "brick", armor = 0, price = 0, desc = "De base" },
            ["concrete"] = new MatDef { id = "concrete", name = "Béton", style = "concrete", armor = .1f, expMul = .75f, price = 300, desc = "−10 % balles, résiste aux roquettes" },
            ["metal"] = new MatDef { id = "metal", name = "Acier", style = "metal", armor = .2f, holeMul = .85f, expMul = .9f, price = 600, desc = "−20 % balles, trous plus petits" },
            ["reinforced"] = new MatDef { id = "reinforced", name = "Renforcé", style = "reinforced", armor = .35f, holeMul = .8f, expMul = .8f, price = 1000, desc = "−35 % balles ; la perforante passe" },
            ["ice"] = new MatDef { id = "ice", name = "Glace", style = "ice", armor = 0, holeMul = 1.25f, expMul = 1.2f, price = -1, desc = "" },
        };

        public static readonly List<LevelDef> Levels = new List<LevelDef>
        {
            new LevelDef { id = "chantier", name = "Chantier", note = "Mur de béton · coucher de soleil", skyTop = C("#f2885c"), skyBottom = C("#ffd9a8"), ground = C("#6e5b47"), mat = "concrete", style = "concrete", deco = "crane" },
            new LevelDef { id = "docks", name = "Docks", note = "Conteneur en acier · trous plus petits", skyTop = C("#163252"), skyBottom = C("#5f8fbd"), ground = C("#2f3c48"), mat = "metal", style = "metal", deco = "containers" },
            new LevelDef { id = "neon", name = "Néon", note = "Briques et néons · nuit en ville", skyTop = C("#090718"), skyBottom = C("#2b0f55"), ground = C("#171424"), mat = "brick", style = "neon", deco = "city" },
            new LevelDef { id = "glacier", name = "Glacier", note = "Mur de glace · gros éclats", skyTop = C("#7cc4f5"), skyBottom = C("#e4f4ff"), ground = C("#d3e5f3"), mat = "ice", style = "ice", deco = "mountains" },
        };
        public static LevelDef LevelOf(string id) => Levels.Find(l => l.id == id) ?? Levels[0];

        public static readonly List<EquipSlot> Equip = BuildEquip();
        static List<EquipSlot> BuildEquip()
        {
            var wall = new List<EquipItem>();
            foreach (var m in Mats.Values) if (m.price >= 0) wall.Add(new EquipItem { id = m.id, name = m.name, price = m.price, ic = "Mur", desc = m.desc });
            return new List<EquipSlot>
            {
                new EquipSlot { id = "head", label = "Tête", items = new List<EquipItem> {
                    new EquipItem { id = "none", name = "Rien", price = 0, ic = "-", desc = "Aucune protection" },
                    new EquipItem { id = "helmet", name = "Casque", price = 200, ic = "Casque", desc = "Tirs à la tête −30 %", headMul = .7f },
                    new EquipItem { id = "heavyhelmet", name = "Casque lourd", price = 500, ic = "Casque+", desc = "Tirs à la tête −60 %", headMul = .4f } } },
                new EquipSlot { id = "body", label = "Corps", items = new List<EquipItem> {
                    new EquipItem { id = "none", name = "Rien", price = 0, ic = "-", desc = "Aucune protection" },
                    new EquipItem { id = "lightvest", name = "Gilet léger", price = 250, ic = "Gilet", desc = "Tous les dégâts −20 %", dmgMul = .8f },
                    new EquipItem { id = "heavyvest", name = "Gilet lourd", price = 600, ic = "Gilet+", desc = "Absorbe entièrement le 1er tir reçu, puis −10 %", absorb = 1, dmgMul = .9f },
                    new EquipItem { id = "regensuit", name = "Combinaison régénérante", price = 450, ic = "Régén", desc = "Touché : +5 PV par tour pendant 3 tours", regen = true } } },
                new EquipSlot { id = "feet", label = "Pieds", items = new List<EquipItem> {
                    new EquipItem { id = "none", name = "Rien", price = 0, ic = "-", desc = "Vitesse normale" },
                    new EquipItem { id = "runners", name = "Bottes de course", price = 200, ic = "Bottes", desc = "Déplacement +35 % pour atteindre les objets", speed = 1.35f } } },
                new EquipSlot { id = "gadget", label = "Gadget", items = new List<EquipItem> {
                    new EquipItem { id = "none", name = "Rien", price = 0, ic = "-", desc = "Aucun gadget" },
                    new EquipItem { id = "decoy", name = "Leurre", price = 300, ic = "Leurre", desc = "Pose un mannequin. Vu par un trou, le bot le prend pour toi. 1 par duel", uses = 1 },
                    new EquipItem { id = "sensor", name = "Capteur", price = 300, ic = "Capteur", desc = "À ton tir : dit si le bot a bougé. 2 par duel", uses = 2 },
                    new EquipItem { id = "repair", name = "Kit de réparation", price = 250, ic = "Répar.", desc = "Bouche le trou le plus proche de toi. 2 par duel", uses = 2 } } },
                new EquipSlot { id = "wall", label = "Mur", items = wall },
            };
        }
        public static EquipSlot Slot(string id) => Equip.Find(s => s.id == id);
        public static EquipItem EqItem(string slot, string id)
        {
            var s = Slot(slot);
            return s.items.Find(i => i.id == id) ?? s.items[0];
        }

        public static readonly Dictionary<string, SuitDef> Suits = new Dictionary<string, SuitDef>
        {
            ["azur"] = new SuitDef { suit = C("#2f74e8"), dark = C("#1c3f86"), pants = C("#1e2a44"), helmet = C("#253455"), visor = C("#71e6ff"), skin = C("#f0c39a") },
            ["olive"] = new SuitDef { suit = C("#5f7a3a"), dark = C("#3c4f23"), pants = C("#3b3a2b"), helmet = C("#4a5a30"), visor = C("#ffd84d"), skin = C("#c98e62") },
            ["braise"] = new SuitDef { suit = C("#e8692f"), dark = C("#9b3c13"), pants = C("#2b2224"), helmet = C("#2e2a2b"), visor = C("#ffef8a"), skin = C("#8d5a3b") },
            ["givre"] = new SuitDef { suit = C("#e9f1fb"), dark = C("#9fb3cc"), pants = C("#5b6f8a"), helmet = C("#c7d6e8"), visor = C("#4fb6ff"), skin = C("#f3d2b8") },
            ["neon"] = new SuitDef { suit = C("#1b1530"), dark = C("#0d0a19"), pants = C("#120e20"), helmet = C("#2a1f4d"), visor = C("#ff3df2"), skin = C("#e0aa82"), glow = true },
            ["or"] = new SuitDef { suit = C("#e4b632"), dark = C("#97721a"), pants = C("#3a2f1a"), helmet = C("#c99a20"), visor = C("#1b1b1b"), skin = C("#f0c39a") },
        };
        public static readonly SuitDef BotSuit = new SuitDef { suit = C("#c9382f"), dark = C("#7d1f19"), pants = C("#2a2023"), helmet = C("#3a2a2c"), visor = C("#ff5b4f"), skin = C("#d79f7a") };
        public static readonly SuitDef DecoySuit = new SuitDef { suit = C("#8b8f99"), dark = C("#5b5f69"), pants = C("#4b4f59"), helmet = C("#6b6f79"), visor = C("#99aaaa"), skin = C("#b9a58a") };

        // Cosmetics never change stats.
        public static readonly List<CosDef> Cos = new List<CosDef>
        {
            new CosDef { id = "azur", cat = "suit", name = "Azur" }, new CosDef { id = "olive", cat = "suit", name = "Commando" },
            new CosDef { id = "braise", cat = "suit", name = "Braise", price = 250 }, new CosDef { id = "givre", cat = "suit", name = "Givre", gems = true, price = 40 },
            new CosDef { id = "neon", cat = "suit", name = "Néon", gems = true, price = 60 }, new CosDef { id = "or", cat = "suit", name = "Lingot", gems = true, price = 100 },
            new CosDef { id = "gun_black", cat = "gun", name = "Noir mat", col = C("#23262f") }, new CosDef { id = "gun_camo", cat = "gun", name = "Camouflage", price = 150, col = C("#4f5f34") },
            new CosDef { id = "gun_neon", cat = "gun", name = "Néon", gems = true, price = 40, col = C("#c13bff") }, new CosDef { id = "gun_gold", cat = "gun", name = "Or", gems = true, price = 50, col = C("#e0b034") },
            new CosDef { id = "decor_none", cat = "decor", name = "Aucun" }, new CosDef { id = "decor_flag", cat = "decor", name = "Drapeau", price = 150 },
            new CosDef { id = "decor_tag", cat = "decor", name = "Tags", price = 200 }, new CosDef { id = "decor_neon", cat = "decor", name = "Cadre néon", gems = true, price = 40 },
            new CosDef { id = "decor_flames", cat = "decor", name = "Flammes", gems = true, price = 60 },
            new CosDef { id = "trail_gold", cat = "trail", name = "Doré", col = new Color(1f, .86f, .55f) }, new CosDef { id = "trail_red", cat = "trail", name = "Rouge", price = 100, col = new Color(1f, .35f, .31f) },
            new CosDef { id = "trail_cyan", cat = "trail", name = "Cyan", gems = true, price = 20, col = new Color(.35f, .94f, 1f) }, new CosDef { id = "trail_pink", cat = "trail", name = "Rose néon", gems = true, price = 30, col = new Color(1f, .31f, .9f) },
            new CosDef { id = "hole_dust", cat = "hole", name = "Poussière", cols = new[] { C("#c9a27a"), C("#a88a6a") } },
            new CosDef { id = "hole_sparks", cat = "hole", name = "Étincelles", price = 120, cols = new[] { C("#ffe066"), C("#ff9f1c") } },
            new CosDef { id = "hole_confetti", cat = "hole", name = "Confettis", gems = true, price = 30, cols = new[] { C("#ff4fa3"), C("#3cf2ff"), C("#ffd23c"), C("#35d08a") } },
            new CosDef { id = "emote_gg", cat = "emote", name = "GG" }, new CosDef { id = "emote_nice", cat = "emote", name = "Bien joué !" },
            new CosDef { id = "emote_see", cat = "emote", name = "Je te vois…", price = 80 }, new CosDef { id = "emote_miss", cat = "emote", name = "Raté !", price = 80 },
            new CosDef { id = "emote_hide", cat = "emote", name = "Cache-toi bien !", gems = true, price = 20 },
            new CosDef { id = "win_jump", cat = "win", name = "Saut" }, new CosDef { id = "win_dance", cat = "win", name = "Danse", price = 200 },
            new CosDef { id = "win_spin", cat = "win", name = "Tourbillon", gems = true, price = 40 },
        };
        public static readonly string[][] CosTabs = {
            new[] { "suit", "Tenues" }, new[] { "gun", "Armes" }, new[] { "decor", "Mur" }, new[] { "trail", "Traînées" },
            new[] { "hole", "Impacts" }, new[] { "emote", "Phrases" }, new[] { "win", "Victoire" } };
        public static CosDef CosOf(string id) => Cos.Find(c => c.id == id);

        public static readonly List<ShopItem> Shop = new List<ShopItem>
        {
            new ShopItem { id = "capsule", ic = "+25", name = "Capsule de demi-vie", desc = "+25 PV en duel", price = 60, cons = "capsule", n = 1 },
            new ShopItem { id = "kit", ic = "+50", name = "Trousse de soin", desc = "+50 PV, une par duel", price = 150, cons = "kit", n = 1 },
            new ShopItem { id = "pierce", ic = "Perf", name = "Balles perforantes ×3", desc = "Faucon · ignorent le blindage", price = 120, ammo = "pierce", n = 3 },
            new ShopItem { id = "tracer", ic = "Trac", name = "Balles traçantes ×3", desc = "Faucon · le trou s'éclaire", price = 100, ammo = "tracer", n = 3 },
            new ShopItem { id = "fire", ic = "Feu", name = "Balles incendiaires ×3", desc = "Faucon · brûlure 2 tours", price = 150, ammo = "fire", n = 3 },
            new ShopItem { id = "slug", ic = "Slug", name = "Slugs ×3", desc = "Grêle · un gros trou précis", price = 90, ammo = "slug", n = 3 },
            new ShopItem { id = "smoke", ic = "Fumi", name = "Roquette fumigène ×1", desc = "Bélier · te cache un tour", price = 80, ammo = "smoke", n = 1 },
            new ShopItem { id = "sonar", ic = "Sonar", name = "Carreaux sonar ×2", desc = "Arbalète · révèle sa silhouette", price = 100, ammo = "sonar", n = 2 },
        };

        public static readonly List<League> Leagues = new List<League>
        {
            new League { name = "Bronze", min = 0 }, new League { name = "Argent", min = 100 },
            new League { name = "Or", min = 250 }, new League { name = "Diamant", min = 500 },
        };
        public static int LeagueIdx(int trophies)
        {
            int idx = 0;
            for (int i = 0; i < Leagues.Count; i++) if (trophies >= Leagues[i].min) idx = i;
            return idx;
        }

        public static readonly List<Mission> Missions = new List<Mission>
        {
            new Mission { id = "win", text = "Gagne 1 duel", goal = 1, reward = 60 },
            new Mission { id = "head", text = "Réussis 2 tirs à la tête", goal = 2, reward = 40 },
            new Mission { id = "pick", text = "Ramasse 5 objets", goal = 5, reward = 30 },
        };

        public static readonly string[] BotNames = { "Rex", "Nova", "Kilo", "Bolt", "Echo", "Taz" };
        public static readonly string[] BotLines = { "Pas mal…", "Je t'aurai !", "Où es-tu ?", "GG" };
    }
}
