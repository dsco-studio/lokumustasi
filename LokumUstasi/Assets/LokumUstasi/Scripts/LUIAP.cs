using System;
using System.Collections.Generic;
using UnityEngine;
#if LU_IAP
using System.Linq;
using UnityEngine.Purchasing;
#endif

// Uygulama ici satin alma: reklamlari kaldir, coin paketleri, usta paketi.
// LU_IAP tanimli degilse Editor'de test satin alma yapilir (para cekilmez); telefonda paketler gizlenir.
// Kurulum: Package Manager'dan "In-App Purchasing" (5.x) kur, Scripting Define Symbols'a LU_IAP ekle,
// Google Play Console ve App Store Connect'te asagidaki kimliklerle urunleri olustur.
public static class LUIAP
{
    public class Item
    {
        public string id, nameKey, descKey, icon, fallbackPrice, priceTR;   // magazadan fiyat gelmezse gosterilir
        public bool consumable;
        public int coins;
        public bool removesAds;
    }

    public static readonly Item[] Items =
    {
        new Item { id = "lu_remove_ads", nameKey = "iap.noads", descKey = "iap.noads.desc", icon = "Icons/ikon_vitrin", fallbackPrice = "$2.99", priceTR = "₺99,99", removesAds = true },
        new Item { id = "lu_master_pack", nameKey = "iap.master", descKey = "iap.master.desc", icon = "Icons/ikon_anahtar", fallbackPrice = "$4.99", priceTR = "₺149,99", removesAds = true, coins = LUEkonomi.MasterCoins },
        new Item { id = "lu_coins_small", nameKey = "iap.coinsS", descKey = "iap.coins.desc", icon = "Icons/ikon_coin", fallbackPrice = "$0.99", priceTR = "₺29,99", consumable = true, coins = LUEkonomi.PackSmall },
        new Item { id = "lu_coins_medium", nameKey = "iap.coinsM", descKey = "iap.coins.desc", icon = "Icons/ikon_coin_yigin", fallbackPrice = "$2.99", priceTR = "₺79,99", consumable = true, coins = LUEkonomi.PackMedium },
        new Item { id = "lu_coins_large", nameKey = "iap.coinsL", descKey = "iap.coins.desc", icon = "Icons/ikon_coin_yigin", fallbackPrice = "$6.99", priceTR = "₺199,99", consumable = true, coins = LUEkonomi.PackLarge },
    };

    public static event Action Changed;   // dukkan kendini yenilesin

    // satin almalar dukkanda gosterilsin mi
    public static bool Available
    {
        get
        {
#if LU_IAP
            return ready;
#else
            return Application.isEditor || Tarayici;      // tarayici denemesinde kartlar yalniz gorunur, satin alinmaz
#endif
        }
    }

    static bool Tarayici => Application.platform == RuntimePlatform.WebGLPlayer;
    static void TarayiciNotu() => LUApp.I.Toast(LUSave.lang == "tr" ? "Satın alma telefonda çalışır" : "Purchases work on your phone");

    // usta paketi alinmissa "reklamlari kaldir" artik gosterilmez
    public static bool RemoveAdsOwnedSkip(Item it) => it.id == "lu_remove_ads" && LUSave.masterPack && !LUSave.noAds;

    public static bool Owned(Item it) =>
        (it.id == "lu_remove_ads" && LUSave.noAds) || (it.id == "lu_master_pack" && LUSave.masterPack);

    public static string Price(Item it)
    {
        if (Application.isEditor) return Fallback(it);   // editorde sahte magaza $0.01 gosterir; ekran goruntusu icin gercek fiyat
#if LU_IAP
        var p = controller?.GetProductById(it.id);
        if (p != null && p.metadata != null && !string.IsNullOrEmpty(p.metadata.localizedPriceString)) return p.metadata.localizedPriceString;
#endif
        return Fallback(it);
    }
    static string Fallback(Item it) => LUSave.lang != "tr" ? it.fallbackPrice : Tarayici ? it.priceTR.Replace("₺", "") + " TL" : it.priceTR;      // tarayicida yazi tipinde ₺ yok (telefonda sistem yazi tipi tamamlar)

    public static void Buy(Item it)
    {
        if (Owned(it)) return;
#if LU_IAP
        if (!ready) { LUApp.I.Toast(LULoc.T("iap.notReady")); return; }
        controller.PurchaseProduct(it.id);
#else
        if (Tarayici) { TarayiciNotu(); return; }
        // Editor testi: aninda verilir
        Grant(it.id);
        LUApp.I.Toast(LULoc.T("iap.test"));
#endif
    }

    public static void Restore()
    {
#if LU_IAP
        if (!ready) { LUApp.I.Toast(LULoc.T("iap.notReady")); return; }
        controller.RestoreTransactions((ok, msg) => LUApp.I.Toast(LULoc.T(ok ? "iap.restored" : "iap.restoreFail")));
#else
        if (Tarayici) TarayiciNotu(); else LUApp.I.Toast(LULoc.T("iap.restored"));
#endif
    }

    // urunu oyuncuya ver
    static void Grant(string id)
    {
        Item it = Array.Find(Items, x => x.id == id);
        if (it == null) return;
        if (!it.consumable && Owned(it)) return;   // ayni kalici urun iki kez verilmez
        if (it.id == "lu_remove_ads") LUSave.noAds = true;
        if (it.id == "lu_master_pack") LUSave.masterPack = true;
        if (it.removesAds) LUAds.OnRemoveAdsPurchased();
        if (it.coins > 0) LUSave.coins += it.coins;
        if (it.id == "lu_master_pack") for (int i = 0; i < LUSave.boosters.Length; i++) LUSave.boosters[i] += 3;
        LUSave.Save();
        LUAudio.Unlock();
        LUApp.I.Toast(LULoc.F("iap.thanks", LULoc.T(it.nameKey)), 3f);
        LUAnalytics.Event("purchase", "product", id);
        LUCloud.SaveSoon();
        Changed?.Invoke();
    }

#if LU_IAP
    static StoreController controller;
    static bool ready;

    public static async void Init()
    {
        try
        {
            controller = UnityIAPServices.StoreController();
            controller.OnPurchasePending += OnPurchasePending;
            controller.OnProductsFetched += products => { ready = true; controller.FetchPurchases(); Changed?.Invoke(); };
            controller.OnProductsFetchFailed += f => Debug.LogWarning("Lokum Ustasi: urunler alinamadi: " + f.FailureReason);
            controller.OnPurchasesFetched += OnPurchasesFetched;
            controller.OnPurchasesFetchFailed += f => Debug.LogWarning("Lokum Ustasi: onceki satin almalar alinamadi: " + f.failureReason + " " + f.message);
            controller.OnPurchaseFailed += f => LUApp.I.Toast(LULoc.T("iap.failed"));
            controller.OnStoreDisconnected += d => { ready = false; Debug.LogWarning("Lokum Ustasi: magaza baglantisi koptu"); };
            await controller.Connect();
            var defs = new List<ProductDefinition>();
            foreach (var it in Items) defs.Add(new ProductDefinition(it.id, it.consumable ? ProductType.Consumable : ProductType.NonConsumable));
            controller.FetchProducts(defs);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Lokum Ustasi: satin alma baslatilamadi: " + e.Message);
        }
    }

    static void OnPurchasePending(PendingOrder order)
    {
        foreach (var info in order.Info.PurchasedProductInfo) Grant(info.productId);
        controller.ConfirmPurchase(order);
    }

    // daha once alinmis kalici urunler (yeniden kurulumda geri gelir)
    static void OnPurchasesFetched(Orders orders)
    {
        foreach (var o in orders.ConfirmedOrders)
            foreach (var info in o.Info.PurchasedProductInfo)
            {
                if (info.productId == "lu_remove_ads" && !LUSave.noAds) { LUSave.noAds = true; LUSave.Save(); Changed?.Invoke(); }
                if (info.productId == "lu_master_pack" && !LUSave.masterPack) { LUSave.masterPack = true; LUSave.Save(); Changed?.Invoke(); }
            }
    }
#else
    public static void Init() { }
#endif
}
