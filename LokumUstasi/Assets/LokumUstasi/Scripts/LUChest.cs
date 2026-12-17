using UnityEngine;

// Lokum sandigi: kazanilan her bolum sandigi doldurur (normal 1, zor 2, cok zor 3 puan). 6 puanda acilir:
// altin + rastgele bir guclendirici. Odul bolum biter bitmez kayda islenir, pencere yalnizca gosterir (LUResult).
public static class LUChest
{
    public const int Need = 6, Coins = LUEkonomi.ChestCoins;
    public static int PointsFor(int tier) => 1 + Mathf.Clamp(tier, 0, 2);

    public class Gain { public int from, add; public bool opened; public int coins, booster = -1; }

    public static Gain Add(int tier)
    {
        var g = new Gain { from = LUSave.chest, add = PointsFor(tier) };
        LUSave.chest += g.add;
        if (LUSave.chest >= Need)
        {
            LUSave.chest -= Need;
            g.opened = true; g.coins = Coins; g.booster = Random.Range(0, LUSave.boosters.Length);
            LUSave.coins += g.coins;
            LUSave.boosters[g.booster]++;
            LUAnalytics.Event("chest_open", "booster", g.booster);
        }
        return g;
    }
}
