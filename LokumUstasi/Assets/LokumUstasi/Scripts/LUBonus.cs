using System;
using UnityEngine;

// Istege bagli odullu reklam teklifleri ve sinirlari: biten guclendirici, seri koruma, Carsi'da bedava altin, +5 hamle.
public static class LUBonus
{
    public const int MovesAdsPerLevel = 2;     // bolum basina reklamla +5 hamle
    public const int BoostersPerDay = 5;       // gunde reklamla guclendirici (bolum basina 1)
    public const int CoinAdsPerDay = 3;        // Carsi'da gunluk bedava altin
    public const int CoinAmount = LUEkonomi.AdCoins;
    public const int StreakFrom = 2;           // bu seriden itibaren "serini koru" teklif edilir

    static bool boosterUsed;                   // bu denemede guclendirici alindi mi
    static int movesUsed, movesBought;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { boosterUsed = false; movesUsed = movesBought = 0; }

#if UNITY_EDITOR
    public static void UseMovesDebug() { movesUsed = MovesAdsPerLevel; }
#endif
    public static void AttemptStarted() { movesUsed = movesBought = 0; }
    public static void AttemptEnded() { boosterUsed = false; }

    // gun degistiyse sayaclari sifirla; saat biraz geri alindiysa (2 gune kadar) haklar yenilenmez
    static void Roll()
    {
        int today = (int)(DateTime.Now.Date - new DateTime(2020, 1, 1)).TotalDays;
        if (LUSave.adDay >= today && LUSave.adDay <= today + 2) return;
        LUSave.adDay = today; LUSave.adBoosters = LUSave.adCoins = 0;
    }

    public static int BoostersLeft { get { Roll(); return Mathf.Max(0, BoostersPerDay - LUSave.adBoosters); } }
    public static int CoinAdsLeft { get { Roll(); return Mathf.Max(0, CoinAdsPerDay - LUSave.adCoins); } }

    // ---------- +5 hamle ----------
    public static bool CanWatchMoves => movesUsed < MovesAdsPerLevel;
    public static int MovesCost => LUEkonomi.MovesCost(movesBought);   // altinla; her alista artar
    public static void MovesBought() => movesBought++;
    public static void WatchMoves(Action onOk)
    {
        if (!CanWatchMoves) return;
        LUAds.ShowRewarded("more_moves", ok => { if (!ok) return; movesUsed++; onOk(); });
    }

    // ---------- Biten guclendirici ----------
    // hak varsa teklif kartini acar ve true doner
    public static bool OfferBooster(int slot, Action onOk)
    {
        if (boosterUsed || BoostersLeft <= 0 || !LUAds.RewardedReady) return false;
        var it = LUInfo.Boosters[slot];
        LUApp.I.Card.Open(new LUCard.Page
        {
            title = LULoc.F("offer.booster", it.Name), text = LULoc.F("offer.booster.d", it.Name, BoostersLeft),
            pic = it.pic(), over = it.over?.Invoke(), button = LULoc.T("offer.watch"), no = LULoc.T("offer.no")
        }, () => LUAds.ShowRewarded("booster", ok =>
        {
            if (!ok) return;
            boosterUsed = true;
            Roll(); LUSave.adBoosters++;
            LUSave.boosters[slot]++;
            LUSave.Save(); LUCloud.SaveSoon();
            LUAudio.Coin();
            LUApp.I.Toast("+1 " + it.Name);
            onOk();
        }));
        return true;
    }

    // reklam hakki da yoksa: Carsi acilir; altin yetiyorsa dogrudan guclendiriciler bolumu
    public static void BoosterShop(int slot, Action onClose)
    {
        LUAnalytics.Event("shop_from_booster", "slot", slot);
        LUApp.I.Carsi.OpenOver(onClose, LUSave.coins >= LUEkonomi.BoosterPrice[slot]);
        LUApp.I.Toast(LULoc.F("offer.shop", LUInfo.Boosters[slot].Name), 2.6f);
    }

    // ---------- Seriyi koru ----------
    public static bool CanSaveStreak => LUSave.winStreak >= StreakFrom && LUAds.RewardedReady;
    // go(true): seri korundu, go(false): oyuncu istemedi. Reklam yarida kapatilirsa hicbiri cagrilmaz.
    public static void OfferStreak(Action<bool> go)
    {
        LUApp.I.Card.Open(new LUCard.Page
        {
            title = LULoc.T("offer.streak"), text = LULoc.F("offer.streak.d", LUSave.winStreak), guy = "azim",
            button = LULoc.T("offer.watch"), no = LULoc.T("offer.streakNo"), onNo = () => go(false)
        }, () => LUAds.ShowRewarded("streak", ok =>
        {
            if (!ok) return;
            LUAudio.Star();
            LUApp.I.Toast(LULoc.T("offer.streakOk"));
            go(true);
        }));
    }

    // ---------- Carsi'da bedava altin ----------
    public static void WatchCoins(Action onOk)
    {
        if (CoinAdsLeft <= 0) return;
        LUAds.ShowRewarded("free_coins", ok =>
        {
            if (!ok) return;
            Roll(); LUSave.adCoins++;
            LUSave.coins += CoinAmount;
            LUSave.Save(); LUCloud.SaveSoon();
            LUAudio.Coin();
            LUApp.I.Toast(LULoc.F("offer.coinsOk", CoinAmount));
            onOk();
        });
    }
}
