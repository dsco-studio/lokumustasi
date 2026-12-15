using System.Collections.Generic;
using UnityEngine;

// Iki dil: oyundaki butun metinler burada, Turkce ve Ingilizce.
// Kullanim: LULoc.T("hud.moves") ya da LULoc.F("menu.level", 7)
public static class LULoc
{
    public static bool English => LUSave.lang == "en";

    public static string T(string key)
    {
        if (!Texts.TryGetValue(key, out var v))
        {
            Debug.LogWarning("Lokum Ustasi: ceviri yok -> " + key);
            return key;
        }
        return English ? v[1] : v[0];
    }

    public static string F(string key, params object[] args) => string.Format(T(key), args);
    public static bool Has(string key) => Texts.ContainsKey(key);
    public static string DefaultLang() => Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en";

    static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
    {
        // ---------- Genel ----------
        { "game.title", new[] { "Lokum Ustası", "Delight Master" } },
        { "game.subtitle", new[] { "Tatlı Patlat", "Sweet Match" } },
        { "coins", new[] { "{0} altın", "{0} coins" } },

        // ---------- Ana sayfa ----------
        { "menu.level", new[] { "Bölüm {0}", "Level {0}" } },
        { "menu.play", new[] { "OYNA", "PLAY" } },
        { "menu.shop", new[] { "Çarşı", "Bazaar" } },
        { "menu.dukkan", new[] { "Dükkânını onar", "Restore your shop" } },
        { "menu.hard", new[] { "Zor bölüm", "Hard level" } },
        { "menu.veryHard", new[] { "Çok zor bölüm!", "Super hard level!" } },
        { "menu.streak", new[] { "Seri: {0}", "Streak: {0}" } },
        { "menu.stars", new[] { "{0} yıldız", "{0} stars" } },
        { "menu.star1", new[] { "{0} yıldız", "{0} star" } },
        { "tip.title", new[] { "Yeni!", "New!" } },
        { "tip.ok", new[] { "Anladım", "Got it" } },
        { "menu.allDone", new[] { "Yeni bölümler yakında!", "New levels coming soon!" } },

        // ---------- Bolum baslangici ----------
        { "start.boosters", new[] { "Başlangıç güçlendiricileri", "Start boosters" } },
        { "start.line", new[] { "Oklava", "Rolling pin" } },
        { "start.bomb", new[] { "Bomba", "Bomb" } },
        { "start.rainbow", new[] { "Sürahi", "Jug" } },

        // ---------- Oyun ekrani ----------
        { "hud.moves", new[] { "Hamle", "Moves" } },
        { "hud.level", new[] { "Bölüm {0}", "Level {0}" } },
        { "hud.undo", new[] { "Geri Al", "Undo" } },
        { "hud.rotate", new[] { "Çevir", "Rotate" } },
        { "hud.hammer", new[] { "Merdane", "Roller" } },
        { "hud.ladle", new[] { "Kepçe", "Ladle" } },
        { "hud.shuffle", new[] { "Karıştır", "Shuffle" } },
        { "hud.free", new[] { "Bedava", "Free" } },
        { "hud.ad", new[] { "Reklam", "Ad" } },
        { "hud.pickCell", new[] { "Kırmak istediğin taşa dokun", "Tap a piece to smash it" } },
        { "hud.pickRow", new[] { "Temizlemek istediğin sıraya dokun", "Tap a row to clear it" } },
        { "hud.noUndo", new[] { "Geri alınacak hamle yok", "Nothing to undo" } },
        { "hud.undoLimit", new[] { "Bu bölümde geri alma hakkın bitti", "No more undos in this level" } },
        { "hud.rotateNotReady", new[] { "Zincirleme patlatmalarla göstergeyi doldur!", "Fill the meter with cascades!" } },
        { "hud.shuffled", new[] { "Hamle kalmadı, tepsi karıştırıldı", "No moves left, tray shuffled" } },
        { "hud.noBooster", new[] { "Bu güçlendiricin kalmadı", "You're out of this booster" } },
        { "hud.rotateLeft", new[] { "Sola", "Left" } },
        { "hud.rotateRight", new[] { "Sağa", "Right" } },

        // ---------- Ipuclari ----------
        { "tip.swap", new[] { "Aynı tatlılardan 3 tane yan yana getirmek için iki taşı kaydır.", "Swipe two pieces to line up 3 of the same sweet." } },
        { "tip.rotate", new[] { "Gösterge doldu! Tepsiyi çevir: en alttaki tatlılar tabağa dökülür, gerisi yeni yöne akar.", "Meter full! Rotate the tray: the bottom sweets spill onto the plate and the rest fall the new way." } },
        { "tip.oven", new[] { "Bakır ocağın üstünde patlattığın her taş hamuru pişirir: hamur → yufka → baklava!", "Every piece you pop on a copper stove bakes the dough: dough → pastry → baklava!" } },
        { "tip.syrup", new[] { "Turuncu şerbet lekelerinin üstündeki taşları patlat. Bütün şerbet temizlenince hedef tamam!", "Pop the pieces sitting on orange syrup spills. Clean them all to finish the goal!" } },
        { "tip.box", new[] { "Kutuların yanında eşleştir ya da özel taşlarla kır.", "Match next to boxes or blast them with specials." } },
        { "tip.jar", new[] { "Kavanozdaki taş hareket edemez. Yanında eşleştirerek kavanozu kır.", "Jarred pieces can't move. Match next to them to break the jar." } },
        { "tip.package", new[] { "Sipariş paketlerini tepsinin en altına indir! Altlarındaki taşları patlat ya da tepsiyi çevir.", "Bring the order boxes to the bottom of the tray! Pop the pieces below them or rotate the tray." } },
        { "tip.honey", new[] { "Bal yayılır! Bir hamlede hiç bal kırmazsan yanındaki taşın üstüne akar. Yanında eşleştirerek temizle.", "Honey spreads! If you don't break any honey in a move, it flows onto a neighbor. Match next to it to clear it." } },
        { "tip.special", new[] { "4'lü, kare ve L şeklinde eşleşmeler özel taş yapar. Özel taşa dokunarak da patlatabilirsin.", "Matching 4, a square or an L makes a special piece. You can also tap a special to fire it." } },

        // ---------- Hedefler ----------
        { "goal.title", new[] { "Hedef", "Goal" } },
        { "goal.baklava", new[] { "Baklava", "Baklava" } },
        { "goal.box", new[] { "Kutu", "Boxes" } },
        { "goal.syrup", new[] { "Şerbet", "Syrup" } },
        { "goal.jar", new[] { "Kavanoz", "Jars" } },
        { "goal.package", new[] { "Paket", "Boxes" } },
        { "goal.honey", new[] { "Bal", "Honey" } },

        // ---------- Bolum sonu ----------
        { "win.title", new[] { "Tebrikler!", "Well done!" } },
        { "win.reward", new[] { "+{0} altın   +1 yıldız", "+{0} coins   +1 star" } },
        { "win.next", new[] { "Devam", "Continue" } },
        { "win.bonus", new[] { "Kalan hamleler: {0}", "Moves left: {0}" } },
        { "lose.title", new[] { "Hamlen bitti", "Out of moves" } },
        { "lose.almost", new[] { "Az kaldı!", "So close!" } },
        { "lose.more", new[] { "+5 hamle", "+5 moves" } },
        { "lose.moreAd", new[] { "Reklam izle: +5 hamle", "Watch ad: +5 moves" } },
        { "lose.moreCoins", new[] { "+5 hamle ({0} altın)", "+5 moves ({0} coins)" } },
        { "lose.retry", new[] { "Tekrar dene", "Try again" } },
        { "lose.menu", new[] { "Ana sayfa", "Main menu" } },
        { "lose.noCoins", new[] { "Yeterli altının yok", "Not enough coins" } },
        { "lose.streakLost", new[] { "Serin sıfırlandı", "Your streak was reset" } },
        { "quit.title", new[] { "Bölümden çıkılsın mı?", "Leave the level?" } },
        { "quit.yes", new[] { "Çık", "Leave" } },
        { "quit.no", new[] { "Oyna", "Keep playing" } },

        // ---------- Reklam ----------
        { "ads.notReady", new[] { "Reklam henüz hazır değil, biraz sonra dene.", "Ad isn't ready yet, try again soon." } },
        { "ads.testRewarded", new[] { "TEST REKLAMI\n(ödüllü)", "TEST AD\n(rewarded)" } },
        { "ads.testInterstitial", new[] { "TEST REKLAMI\n(ara reklam)", "TEST AD\n(interstitial)" } },

        // ---------- Ayarlar ----------
        { "set.title", new[] { "Ayarlar", "Settings" } },
        { "set.music", new[] { "Müzik", "Music" } },
        { "set.sfx", new[] { "Ses efektleri", "Sound effects" } },
        { "set.vibration", new[] { "Titreşim", "Vibration" } },
        { "set.language", new[] { "Dil", "Language" } },
        { "set.analytics", new[] { "Kullanım verisi", "Usage data" } },
        { "set.analytics.desc", new[] { "Oyunu geliştirmemize yardım eder. Kimliğini içermez.", "Helps us improve the game. Contains no personal identity." } },
        { "set.on", new[] { "Açık", "On" } },
        { "set.off", new[] { "Kapalı", "Off" } },
        { "set.restore", new[] { "Satın almaları geri yükle", "Restore purchases" } },
        { "set.privacy", new[] { "Gizlilik politikası", "Privacy policy" } },
        { "set.consent", new[] { "Reklam gizlilik seçenekleri", "Ad privacy options" } },
        { "set.menu", new[] { "Bölümden çık", "Leave the level" } },
        { "menu.reset", new[] { "İlerlemeyi sıfırla", "Reset progress" } },
        { "toast.reset", new[] { "İlerleme sıfırlandı", "Progress reset" } },
        { "toast.resetConfirm", new[] { "Her şey silinecek. Emin misin? Tekrar dokun.", "Everything will be erased. Sure? Tap again." } },

        // ---------- Satin almalar ----------
        { "shop.title", new[] { "ÇARŞI", "BAZAAR" } },
        { "shop.owned", new[] { "Alındı", "Owned" } },
        { "shop.sectionPacks", new[] { "Altın ve paketler", "Coins and bundles" } },
        { "shop.sectionBoosters", new[] { "Güçlendiriciler", "Boosters" } },
        { "shop.have", new[] { "Elinde: {0}", "You have: {0}" } },
        { "shop.bought", new[] { "Güçlendiriciler eklendi!", "Boosters added!" } },
        { "shop.allDone", new[] { "Bütün dükkân onarıldı! Yeni bölgeler yakında.", "The whole shop is restored! New areas soon." } },
        { "shop.areaOf", new[] { "Bölge {0} / {1}", "Area {0} of {1}" } },
        { "shop.cost", new[] { "{0} yıldız", "{0} stars" } },
        { "shop.needStars", new[] { "Yeterli yıldızın yok. Bölüm geçerek yıldız kazan!", "Not enough stars. Beat levels to earn stars!" } },
        { "shop.taskDone", new[] { "Görev tamam! +{0} altın", "Task done! +{0} coins" } },
        { "shop.areaDone", new[] { "Bölge tamamlandı! +{0} altın ve güçlendiriciler", "Area complete! +{0} coins and boosters" } },
        { "iap.noads", new[] { "Reklamları kaldır", "Remove ads" } },
        { "iap.noads.desc", new[] { "Ara reklamlar tamamen kalkar. Ödüllü reklamlar isteğe bağlı kalır.", "No more interstitial ads. Rewarded ads stay optional." } },
        { "iap.master", new[] { "Usta paketi", "Master bundle" } },
        { "iap.master.desc", new[] { "Reklamsız oyun + 5.000 altın + güçlendiriciler. Tek seferlik.", "Ad-free game + 5,000 coins + boosters. One time only." } },
        { "iap.coinsS", new[] { "Bir kese altın", "Pouch of coins" } },
        { "iap.coinsM", new[] { "Bir sandık altın", "Chest of coins" } },
        { "iap.coinsL", new[] { "Ustanın hazinesi", "Master's treasure" } },
        { "iap.coins.desc", new[] { "{0} altın", "{0} coins" } },
        { "iap.thanks", new[] { "Teşekkürler! {0} hesabına eklendi.", "Thank you! {0} has been added." } },
        { "iap.test", new[] { "Test satın alma (para çekilmedi)", "Test purchase (no charge)" } },
        { "iap.notReady", new[] { "Mağazaya bağlanılamadı. İnternetini kontrol et.", "Couldn't reach the store. Check your connection." } },
        { "iap.failed", new[] { "Satın alma tamamlanmadı.", "The purchase didn't go through." } },
        { "iap.restored", new[] { "Satın almalar geri yüklendi.", "Purchases restored." } },
        { "iap.restoreFail", new[] { "Geri yükleme başarısız oldu.", "Restore failed." } },
        { "cloud.loaded", new[] { "Buluttaki ilerlemen yüklendi.", "Your cloud progress was loaded." } },
    };
}
