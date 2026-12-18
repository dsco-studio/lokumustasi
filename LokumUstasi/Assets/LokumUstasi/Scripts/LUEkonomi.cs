using UnityEngine;

// Oyunun butun altin dengesi burada. Rakamlar 500 bolumun bot olcumunden geldi (Araclar/ekonomi/OKU.txt):
//   - +5 hamle kazanma sansini ~24 puan, Surahi ~13, Oklava/Bomba ~3 puan artirir; fiyatlar bu oranla kondu.
//   - Bir bolum, hediyeler ve dukkanla birlikte ~120 altin getirir: ~4 kazanc = bir "+5 hamle".
//   - 1 TL ~ 67 altin (kucuk kese 29,99 TL), yani ilk "+5 hamle" ~7,5 TL; buyuk pakette ~5 TL.
// Bir rakam degisirse Araclar/ekonomi/son.py ile yeniden bakilmali.
public static class LUEkonomi
{
    // bolum kazanci: normal / zor / cok zor + artan hamle basina
    static readonly int[] Base = { 25, 40, 60 };
    public const int PerMove = 5;
    public static int BaseFor(int tier) => Base[Mathf.Clamp(tier, 0, 2)];
    public static int LevelCoins(int tier, int movesLeft) => BaseFor(tier) + movesLeft * PerMove;

    // altinla +5 hamle: ayni denemede her alista artar (500, 700, 900, 900...)
    public static int MovesCost(int used) => 500 + 200 * Mathf.Clamp(used, 0, 2);

    // 3'lu guclendirici paketleri: Tokmak, Kepce, Karistir, Oklava, Bomba, Surahi
    public static readonly int[] BoosterPrice = { 300, 450, 240, 240, 300, 750 };

    // reklamla bedava altin, lokum sandigi, dukkan
    public const int AdCoins = 150, ChestCoins = 100, AreaCoins = 400;
    public static int TaskCoins(int stars) => Mathf.Max(40, 20 * stars);

    // gercek parayla altin (paket fiyatlari LUIAP'ta)
    public const int PackSmall = 2000, PackMedium = 6500, PackLarge = 20000, MasterCoins = 6000;
}
