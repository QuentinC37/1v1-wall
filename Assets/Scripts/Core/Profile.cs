// Player profile, kept on this device only (PlayerPrefs, JSON).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    [Serializable]
    public class KV { public string k; public int v; }

    [Serializable]
    public class Profile
    {
        const string KEY = "wall1v1.v4";

        public int dollars = 300, diamonds = 40, trophies = 0, leagueMax = 0;
        public List<string> owned = new List<string> { "azur", "olive", "gun_black", "decor_none", "trail_gold", "hole_dust", "emote_gg", "emote_nice", "win_jump" };
        public string cosSuit = "azur", cosGun = "gun_black", cosDecor = "decor_none", cosTrail = "trail_gold", cosHole = "hole_dust", cosWin = "win_jump";
        public List<string> ownedEq = new List<string> { "head:none", "body:none", "feet:none", "gadget:none", "wall:brick" };
        public string eqHead = "none", eqBody = "none", eqFeet = "none", eqGadget = "none", eqWall = "brick";
        public List<KV> stock = new List<KV> { new KV { k = "sonar", v = 1 } };
        public List<KV> cons = new List<KV> { new KV { k = "capsule", v = 1 }, new KV { k = "injection", v = 1 } };
        public string level = "chantier", diff = "normal", day = "";
        public int misWin, misHead, misPick;
        public List<string> claimed = new List<string>();

        public static Profile P { get; private set; }

        public static void Load()
        {
            Profile p = null;
            try { var s = PlayerPrefs.GetString(KEY, ""); if (!string.IsNullOrEmpty(s)) p = JsonUtility.FromJson<Profile>(s); }
            catch (Exception) { p = null; }
            P = p ?? new Profile();
            var today = DateTime.Now.ToString("yyyy-MM-dd");
            if (P.day != today) { P.day = today; P.misWin = P.misHead = P.misPick = 0; P.claimed.Clear(); P.Save(); }
        }

        public void Save()
        {
            try { PlayerPrefs.SetString(KEY, JsonUtility.ToJson(this)); PlayerPrefs.Save(); } catch (Exception) { }
        }

        static int Get(List<KV> l, string k) { var e = l.Find(x => x.k == k); return e == null ? 0 : e.v; }
        static void Set(List<KV> l, string k, int v) { var e = l.Find(x => x.k == k); if (e == null) l.Add(new KV { k = k, v = v }); else e.v = v; }
        public int Stock(string k) => Get(stock, k);
        public void SetStock(string k, int v) => Set(stock, k, v);
        public int Cons(string k) => Get(cons, k);
        public void SetCons(string k, int v) => Set(cons, k, v);

        public string Cos(string cat)
        {
            switch (cat)
            {
                case "suit": return cosSuit; case "gun": return cosGun; case "decor": return cosDecor;
                case "trail": return cosTrail; case "hole": return cosHole; case "win": return cosWin;
            }
            return null;
        }
        public void SetCos(string cat, string id)
        {
            switch (cat)
            {
                case "suit": cosSuit = id; break; case "gun": cosGun = id; break; case "decor": cosDecor = id; break;
                case "trail": cosTrail = id; break; case "hole": cosHole = id; break; case "win": cosWin = id; break;
            }
        }
        public string Eq(string slot)
        {
            switch (slot)
            {
                case "head": return eqHead; case "body": return eqBody; case "feet": return eqFeet;
                case "gadget": return eqGadget; case "wall": return eqWall;
            }
            return "none";
        }
        public void SetEq(string slot, string id)
        {
            switch (slot)
            {
                case "head": eqHead = id; break; case "body": eqBody = id; break; case "feet": eqFeet = id; break;
                case "gadget": eqGadget = id; break; case "wall": eqWall = id; break;
            }
        }
        public Dictionary<string, string> EquipMap() => new Dictionary<string, string>
        { ["head"] = eqHead, ["body"] = eqBody, ["feet"] = eqFeet, ["gadget"] = eqGadget, ["wall"] = eqWall };

        public int MissionValue(string id) => id == "win" ? misWin : id == "head" ? misHead : misPick;
    }
}
