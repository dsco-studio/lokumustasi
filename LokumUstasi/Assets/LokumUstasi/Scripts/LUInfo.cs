using System;
using System.Collections.Generic;
using UnityEngine;

// Oyundaki her seyin adi, resmi ve "ne ise yarar" aciklamasi. Tanitim kartlari, rehber, baslangic penceresi ve Carsi
// hepsi buradan okur; boylece ayni sey her yerde ayni resim ve ayni sozle anlatilir. Yazilar: LULoc "info.<ad>" ve "info.<ad>.d".
public static class LUInfo
{
    public class Item
    {
        public string key;
        public Func<Sprite> pic, over;
        public string Name => LULoc.T("info." + key);
        public string Desc => LULoc.T("info." + key + ".d");
        public string StartDesc => LULoc.T("info." + key + ".s");   // bolume bununla baslayinca (baslangic penceresi, Carsi)
    }

    static Item I(string key, Func<Sprite> pic, Func<Sprite> over = null) => new Item { key = key, pic = pic, over = over };
    static Func<Sprite> Ic(string n) => () => LUSkin.Icon(n);

    // tahtada kurulan ozel taslar (ayni zamanda baslangic guclendiricileri)
    public static readonly Item Line = I("line", Ic("guc_oklava")), Bomb = I("bomb", Ic("guc_bomba")),
        Spoon = I("spoon", Ic("guc_kasik")), Rainbow = I("rainbow", Ic("guc_surahi"));
    // bolum icinde kullanilanlar
    public static readonly Item Hammer = I("hammer", Ic("guc_tokmak")), Ladle = I("ladle", Ic("guc_kepce")), Shuffle = I("shuffle", Ic("guc_karistir")),
        Undo = I("undo", Ic("ikon_geri_al")), Rotate = I("rotate", Ic("ikon_cevir_sag"));
    // temel
    public static readonly Item Match = I("match", () => LUSprites.Piece(0), Ic("el")), Moves = I("moves", () => LUSprites.Piece(2)),
        Prize = I("prize", () => LUSkin.Art("Sonuc/sandik_acik")), Star = I("star", Ic("ikon_yildiz")), Coin = I("coin", Ic("ikon_altinlar")), Streak = I("streak", Ic("menu_kupa")), Shop = I("shop", Ic("menu_dukkan"));
    // engeller
    public static readonly Item Syrup = I("syrup", () => LUSprites.Syrup, () => LUSprites.SyrupTop), Box = I("box", () => LUSprites.Box(2)),
        Oven = I("oven", () => LUSprites.Oven, () => LUSprites.OvenTop), Jar = I("jar", () => LUSprites.Piece(3), () => LUSprites.Jar),
        Package = I("package", () => LUSprites.Package), Honey = I("honey", () => LUSprites.Honey),
        Chest = I("chest", () => LUSprites.Chest), Fabric = I("fabric", () => LUSprites.Obs(LUObs.Fabric, 1, 0, 0)),
        Samovar = I("samovar", () => LUSprites.Obs(LUObs.Samovar, 3, 0, 9)), Pigeon = I("pigeon", () => LUSprites.Bird),
        Mill = I("mill", () => LUSprites.Obs(LUObs.Mill, 4, 0, 0)), Steam = I("steam", () => LUSprites.Fog),
        Belt = I("belt", () => LUSprites.Belt), Gate = I("gate", () => LUSprites.Gate(1));

    // ilk gorulduklerinde kartla tanitilan engeller: tahta harfleri ve LUSave ipucu biti
    public static readonly (string chars, int bit, Item item)[] NewObstacles =
    {
        ("zc", 17, Chest), ("ABCDE", 18, Fabric), ("m", 19, Samovar), ("g", 20, Pigeon), ("f", 21, Mill), ("v", 22, Steam), ("><", 23, Belt), ("xy", 24, Gate),
    };

    // LUSave.boosters sirasiyla
    public static readonly Item[] Boosters = { Hammer, Ladle, Shuffle, Line, Bomb, Rainbow };

    public static readonly (string title, Item[] items)[] Guide =
    {
        ("guide.basics", new[] { Match, Moves, Star, Coin, Prize, Streak }),
        ("guide.specials", new[] { Line, Bomb, Spoon, Rainbow }),
        ("guide.tools", new[] { Hammer, Ladle, Shuffle, Undo, Rotate }),
        ("guide.obstacles", new[] { Syrup, Box, Oven, Jar, Package, Honey, Chest, Fabric, Samovar, Pigeon, Mill, Steam, Belt, Gate }),
    };

    public static Item OfSpecial(LUSpecial s)
    {
        switch (s)
        {
            case LUSpecial.LineH: case LUSpecial.LineV: return Line;
            case LUSpecial.Bomb: return Bomb;
            case LUSpecial.Spoon: return Spoon;
            case LUSpecial.Rainbow: return Rainbow;
        }
        return null;
    }

    // hedefin ne yapilacagini soyleyen kisa cumle
    public static string GoalText(LUGoal g)
        => g.kind == LUGoalKind.Color ? LULoc.F("goal.do.color", LULoc.T("piece." + g.color)) : LULoc.T("goal.do." + g.kind.ToString().ToLowerInvariant());
}
