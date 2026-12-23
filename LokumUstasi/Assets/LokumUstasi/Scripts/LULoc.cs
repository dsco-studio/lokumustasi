using System.Collections.Generic;
using UnityEngine;

// Yedi dil: Turkce ve Ingilizce burada; Almanca, Ispanyolca, Fransizca, Italyanca, Portekizce LULocEk.cs icinde (uretilmis, Araclar/dil).
// Kullanim: LULoc.T("hud.moves") ya da LULoc.F("menu.level", 7)
public static class LULoc
{
    public static readonly string[] Langs = { "tr", "en", "de", "es", "fr", "it", "pt" };
    public static readonly string[] LangNames = { "Türkçe", "English", "Deutsch", "Español", "Français", "Italiano", "Português" };
    public static bool Turkish => LUSave.lang == "tr";
    // ek dil sirasi (LULocEk): -1 = Turkce ya da Ingilizce
    public static int Ek => System.Array.IndexOf(Langs, LUSave.lang) - 2;
    public static bool Wide => Ek >= 0;   // uzun kelimeli diller: yazilar kutusuna sigmazsa kuculur (LUSigdir)
    public static string LangName { get { int i = System.Array.IndexOf(Langs, LUSave.lang); return LangNames[i < 0 ? 1 : i]; } }

    public static string T(string key)
    {
        if (!Texts.TryGetValue(key, out var v))
        {
            Debug.LogWarning("Lokum Ustasi: ceviri yok -> " + key);
            return key;
        }
        int e = Ek;
        if (e >= 0 && LULocEk.M.TryGetValue(key, out var m) && e < m.Length) return m[e];
        return Turkish ? v[0] : v[1];
    }

    // sayi: TR 1.500, EN 1,500, FR 1 500 (telefonun diline degil oyunun diline gore)
    public static string N(int n) => n.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", LUSave.lang == "en" ? "," : LUSave.lang == "fr" ? "\u00A0" : ".");

    // kucuk yuvarlak rozet: 99 ustu "99+", hic yoksa "+" (satin al)
    public static string Badge(int n) => n <= 0 ? "+" : n > 99 ? "99+" : n.ToString();

    // kutuya sigan sayi: 1 milyondan sonra kisalir (TR 1,25 Mn · EN 1.25M)
    public static string Short(int n)
    {
        if (n < 1000000) return N(n);
        string s = (System.Math.Floor(n / 10000.0) / 100.0).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        switch (LUSave.lang)
        {
            case "tr": return s.Replace(".", ",") + " Mn";
            case "de": return s.Replace(".", ",") + " Mio.";
            case "it": return s.Replace(".", ",") + " Mln";
            case "pt": return s.Replace(".", ",") + " mi";
            case "es": case "fr": return s.Replace(".", ",") + " M";
            default: return s + "M";
        }
    }

    public static string F(string key, params object[] args) => string.Format(T(key), args);
    public static bool Has(string key) => Texts.ContainsKey(key);
    public static string DefaultLang()
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Turkish: return "tr";
            case SystemLanguage.German: return "de";
            case SystemLanguage.Spanish: return "es";
            case SystemLanguage.French: return "fr";
            case SystemLanguage.Italian: return "it";
            case SystemLanguage.Portuguese: return "pt";
            default: return "en";
        }
    }

    static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
    {
        // ---------- Genel ----------
        { "game.title", new[] { "Lokum Ustası", "Delight Master" } },
        { "game.subtitle", new[] { "Tatlı Patlat", "Sweet Match" } },
        { "coins", new[] { "{0} altın", "{0} coins" } },

        // ---------- Ana sayfa ----------
        { "menu.level", new[] { "Bölüm {0}", "Level {0}" } },
        { "map.range", new[] { "Bölüm {0} – {1}", "Levels {0} – {1}" } },
        { "map.place0", new[] { "Mahalle", "Old Quarter" } },
        { "map.place1", new[] { "Çarşı Caddesi", "Bazaar Street" } },
        { "map.place2", new[] { "Baharat Pazarı", "Spice Market" } },
        { "map.place3", new[] { "Han Avlusu", "Caravanserai" } },
        { "map.place4", new[] { "Damlar", "The Rooftops" } },
        { "map.place5", new[] { "Çarşı Kapısı", "Bazaar Gate" } },
        { "map.place6", new[] { "Boğaz Kıyısı", "Bosphorus Shore" } },
        { "map.place7", new[] { "Saray Bahçesi", "Palace Garden" } },
        { "map.time1", new[] { "Akşam", "Evening" } },
        { "map.time2", new[] { "Gece", "Night" } },
        { "map.time3", new[] { "Şafak", "Dawn" } },
        { "map.time4", new[] { "Sabah", "Morning" } },
        { "map.time5", new[] { "Bayram", "Festival" } },
        { "map.soon", new[] { "Yeni bölgeler yakında!", "New areas coming soon!" } },
        { "map.finished", new[] { "Bütün bölümleri geçtin, usta!", "You cleared every level, master!" } },
        { "menu.end", new[] { "Yakında!", "Soon!" } },
        { "menu.have", new[] { "{0}/{1} yıldız", "{0}/{1} stars" } },
        { "menu.full", new[] { "Tamam", "Done" } },
        { "map.lock", new[] { "{0} bölüm daha geç, bulutlar dağılsın!", "Clear {0} more levels to lift the clouds!" } },
        { "map.lock1", new[] { "Son bir bölüm! Bulutlar dağılıyor…", "One last level and the clouds will lift!" } },
        { "map.done", new[] { "Bu bölümü geçtin", "You already cleared this level" } },
        { "map.first", new[] { "Önce Bölüm {0}", "Clear Level {0} first" } },
        { "map.task", new[] { "Bölüm {0} geçilince yapılır", "Opens after Level {0}" } },
        { "map.order", new[] { "Önce sıradaki onarımı yap", "Do the next repair first" } },
        { "menu.play", new[] { "OYNA", "PLAY" } },
        { "menu.shop", new[] { "Çarşı", "Bazaar" } },
        { "nav.home", new[] { "Ana Sayfa", "Home" } },
        { "nav.shop", new[] { "Dükkân", "Shop" } },
        { "nav.gift", new[] { "Hediye", "Gift" } },
        // 1.1: Gunun Tepsisi, Cevirme Senligi, Ustalik Nisanlari, sakin hareket ve buyuk yazi
        { "day.title", new[] { "Günün Tepsisi", "Tray of the Day" } },
        { "day.tag", new[] { "Günlük", "Daily" } },
        { "day.nav", new[] { "Günün Tepsisi", "Daily Tray" } },
        { "day.sub", new[] { "Her gün tek tepsi, tek ödül", "One tray a day, one reward" } },
        { "day.say", new[] { "Bugünün tepsisi hazır usta. Topla, seriyi büyüt!", "Today's tray is ready, master. Clear it and grow your streak!" } },
        { "day.tomorrow", new[] { "Bugünkü tepsi tamam. Yarın yenisi gelir!", "Today's tray is done. A new one comes tomorrow!" } },
        { "day.play", new[] { "Tepsiye başla", "Start the tray" } },
        { "day.once", new[] { "İstediğin kadar deneyebilirsin", "Try as many times as you like" } },
        { "day.next", new[] { "Yeni tepsi: {0} sa {1} dk", "Next tray in {0}h {1}m" } },
        { "day.streak", new[] { "{0} günlük seri", "{0}-day streak" } },
        { "day.streak0", new[] { "Seriyi bugün başlat", "Start your streak today" } },
        { "day.won", new[] { "Tepsi tamam!", "Tray complete!" } },
        { "day.wonSay", new[] { "Eline sağlık usta! {0} gündür üst üste.", "Well done, master! {0} days in a row." } },
        { "day.wonSay1", new[] { "Eline sağlık usta! Seri başladı.", "Well done, master! Your streak has begun." } },
        { "day.done", new[] { "Devam", "Continue" } },
        { "fest.title", new[] { "Çevirme Şenliği", "Spin Festival" } },
        { "fest.nav", new[] { "Şenlik", "Festival" } },
        { "fest.say", new[] { "Tepsiyi her çevirişinde tabağa dökülen tatlılar şenliğe sayılır.", "Every sweet that spills when you spin the tray counts for the festival." } },
        { "fest.full", new[] { "Şenliği tamamladın usta! Pazartesi yenisi başlar.", "Festival complete, master! A new one starts on Monday." } },
        { "fest.left", new[] { "Kalan gün: {0}", "Days left: {0}" } },
        { "rz.title", new[] { "Ustalık Nişanları", "Master Badges" } },
        { "rz.nav", new[] { "Nişanlar", "Badges" } },
        { "rz.count", new[] { "{0} / {1} nişan", "{0} / {1} badges" } },
        { "rz.take", new[] { "Al", "Claim" } },
        { "rz.d.level", new[] { "{0} bölüm bitir", "Finish {0} levels" } },
        { "rz.d.spin", new[] { "Tepsiyi {0} kez çevir", "Spin the tray {0} times" } },
        { "rz.d.special", new[] { "{0} özel taş yap", "Make {0} special pieces" } },
        { "rz.d.bake", new[] { "{0} baklava pişir", "Bake {0} baklavas" } },
        { "rz.d.day", new[] { "Günün Tepsisi'nde {0} gün seri yap", "Reach a {0}-day daily streak" } },
        { "rz.d.streak", new[] { "Üst üste {0} bölüm kazan", "Win {0} levels in a row" } },
        { "rz.d.repair", new[] { "{0} onarım yap", "Complete {0} repairs" } },
        { "rz.cirak", new[] { "Çırak", "Apprentice" } },
        { "rz.cambaz", new[] { "Tepsi Cambazı", "Tray Juggler" } },
        { "rz.kalfa", new[] { "Kalfa", "Sweet Maker" } },
        { "rz.sihir", new[] { "Şekerden Sihir", "Sugar Magic" } },
        { "rz.baklava", new[] { "Baklava Ustası", "Baklava Master" } },
        { "rz.hafta", new[] { "Haftanın Ustası", "Master of the Week" } },
        { "rz.durmaz", new[] { "Durdurulamaz", "Unstoppable" } },
        { "rz.usta", new[] { "Usta", "Master" } },
        { "rz.dolap", new[] { "Dönme Dolap", "Carousel" } },
        { "rz.gurur", new[] { "Dükkânın Gururu", "Pride of the Shop" } },
        { "rz.saray", new[] { "Saray Tatlıcısı", "Palace Confectioner" } },
        { "rz.sultan", new[] { "Tatlıların Sultanı", "Sultan of Sweets" } },
        { "set.calm", new[] { "Sakin hareket", "Reduce motion" } },
        { "set.big", new[] { "Büyük yazı", "Larger text" } },
        { "gift.title", new[] { "Günlük hediye", "Daily gift" } },
        { "gift.say", new[] { "Hoş geldin usta! Bugünün hediyesi hazır.", "Welcome, master! Today's gift is ready." } },
        { "gift.sayBig", new[] { "Usta, bugün büyük gün! Bu sandık senin.", "Master, it's a big day! This chest is yours." } },
        { "gift.got", new[] { "Aldın: {0}. Güle güle kullan!", "You got: {0}. Enjoy!" } },
        { "gift.doubled", new[] { "İki katını aldın, helal olsun usta!", "You got double, well done master!" } },
        { "gift.tomorrow", new[] { "Bugünkü hediyeni aldın. Yarın yine bekliyorum!", "You have today's gift. See you tomorrow!" } },
        { "gift.claim", new[] { "Hediyeni al", "Claim gift" } },
        { "gift.twice", new[] { "Reklam izle: 2 katını al", "Watch ad: get double" } },
        { "gift.next", new[] { "Sonraki hediye: {0} sa {1} dk", "Next gift in {0}h {1}m" } },
        { "gift.bigToday", new[] { "Bugün sandık günü!", "It's chest day!" } },
        { "gift.bigIn", new[] { "Sandığa {0} gün kaldı", "{0} days until the chest" } },
        { "gift.day", new[] { "{0}. gün: {1}", "Day {0}: {1}" } },
        { "gift.all", new[] { "her güçlendiriciden 1", "1 of every booster" } },

        // ---------- Bildirimler (LUNotify) ----------
        { "set.notify", new[] { "Bildirimler", "Notifications" } },
        { "not.channel", new[] { "Hediye hatırlatmaları", "Gift reminders" } },
        { "not.channelDesc", new[] { "Günlük hediye ve küçük hatırlatmalar.", "Daily gift and small reminders." } },
        { "not.ask", new[] { "Haber vereyim mi?", "Shall I let you know?" } },
        { "not.ask.d", new[] { "Yarınki hediyen hazır olunca sana haber vereyim mi?", "Shall I let you know when tomorrow's gift is ready?" } },
        { "not.yes", new[] { "Olur, haber ver", "Yes, let me know" } },
        { "not.no", new[] { "Şimdi değil", "Not now" } },
        { "not.thanks", new[] { "Tamam usta, hediyen hazır olunca haber vereceğim!", "Got it, master! I'll let you know when your gift is ready." } },
        { "not.denied", new[] { "Bildirim izni kapalı. Telefonunun ayarlarından açabilirsin.", "Notifications are off. You can turn them on in your phone's settings." } },
        { "not.gift", new[] { "Hediyen hazır! 🎁", "Your gift is ready! 🎁" } },
        { "not.gift.d", new[] { "Usta, bugünün hediyesi dükkânda seni bekliyor.", "Master, today's gift is waiting for you at the shop." } },
        { "not.big", new[] { "Bugün sandık günü! 🎉", "It's chest day! 🎉" } },
        { "not.big.d", new[] { "Hediye takvimindeki sandık bugün açılıyor. Kaçırma usta!", "The chest in your gift calendar opens today. Don't miss it, master!" } },
        { "not.miss", new[] { "Lokumlar seni özledi 🍬", "The sweets miss you 🍬" } },
        { "not.miss.d", new[] { "Tepsiler hazır, ocak yanıyor. Bir bölüm oynayalım mı?", "The trays are ready and the stove is lit. Fancy a level?" } },
        { "not.miss2", new[] { "Çırağın seni bekliyor 🏮", "Your apprentice is waiting 🏮" } },
        { "not.miss2.d", new[] { "Hediye takvimin kaldığı yerden devam ediyor. Gel, dükkânı birlikte açalım!", "Your gift calendar picks up right where you left off. Come, let's open the shop!" } },
        { "menu.dukkan", new[] { "Dükkânını onar", "Restore your shop" } },
        { "menu.hard", new[] { "Zor bölüm", "Hard level" } },
        { "menu.veryHard", new[] { "Çok zor bölüm!", "Super hard level!" } },
        { "menu.streak", new[] { "Seri <color=#FFC94D>{0}</color>", "Streak <color=#FFC94D>{0}</color>" } },
        { "menu.stars", new[] { "{0} yıldız", "{0} stars" } },
        { "menu.star1", new[] { "{0} yıldız", "{0} star" } },
        { "tip.title", new[] { "Yeni!", "New!" } },
        { "tip.next", new[] { "İleri", "Next" } },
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
        { "hud.hammer", new[] { "Tokmak", "Mallet" } },
        { "hud.ladle", new[] { "Kepçe", "Ladle" } },
        { "hud.shuffle", new[] { "Karıştır", "Shuffle" } },
        { "hud.feast", new[] { "Tatlı şöleni!", "Sweet feast!" } },
        { "chest.name", new[] { "Lokum sandığı", "Delight chest" } },
        { "chest.open", new[] { "Sandık açıldı!", "Chest opened!" } },
        { "chest.take", new[] { "Topla", "Collect" } },
        { "lose.moves", new[] { "hamle", "moves" } },
        { "lose.ad", new[] { "Reklam", "Watch ad" } },
        { "lose.streakRisk", new[] { "Seri <color=#FFC94D>{0}</color> kaçmasın!", "Don't lose streak <color=#FFC94D>{0}</color>!" } },
        { "info.prize", new[] { "Lokum sandığı", "Delight chest" } },
        { "info.prize.d", new[] { "Kazandığın her bölüm sandığı doldurur; zor bölümler daha çok doldurur. Dolunca açılır: altın ve bir güçlendirici kazanırsın.", "Every win fills the chest, and hard levels fill it faster. When it's full it opens: you get coins and a booster." } },
        { "hud.free", new[] { "Bedava", "Free" } },
        { "hud.ad", new[] { "Reklam", "Ad" } },
        { "hud.pickCell", new[] { "Kırmak istediğin taşa dokun", "Tap a piece to smash it" } },
        { "hud.pickRow", new[] { "Temizlemek istediğin sıraya dokun", "Tap a row to clear it" } },
        { "hud.noUndo", new[] { "Geri alınacak hamle yok", "Nothing to undo" } },
        { "hud.undoLimit", new[] { "Bu bölümde geri alma hakkın bitti", "No more undos in this level" } },
        { "hud.rotateNotReady", new[] { "Zincirleme patlatmalarla göstergeyi doldur!", "Fill the meter with cascades!" } },
        { "hud.boiled", new[] { "Semaver taştı!", "The samovar boiled over!" } },
        { "hud.shuffled", new[] { "Hamle kalmadı, tepsi karıştırıldı", "No moves left, tray shuffled" } },
        { "hud.noBooster", new[] { "Bu güçlendiricin kalmadı", "You're out of this booster" } },
        { "hud.rotateLeft", new[] { "Sola", "Left" } },
        { "hud.rotateRight", new[] { "Sağa", "Right" } },

        // ---------- Ipuclari ----------
        { "tip.swap", new[] { "Aynı tatlılardan 3 tane yan yana getirmek için iki taşı kaydır.", "Swipe two pieces to line up 3 of the same sweet." } },
        { "tip.rotate", new[] { "Gösterge doldu! Tepsiyi çevir: en alttaki tatlılar tabağa dökülür, gerisi yeni yöne akar.", "Meter full! Rotate the tray: the bottom sweets spill onto the plate and the rest fall the new way." } },
        { "tip.oven", new[] { "Bakır ocağın üstünde patlattığın her taş hamuru pişirir: hamur > yufka > baklava!", "Every piece you pop on a copper stove bakes the dough: dough > pastry > baklava!" } },
        { "tip.syrup", new[] { "Turuncu şerbet lekelerinin üstündeki taşları patlat. Bütün şerbet temizlenince hedef tamam!", "Pop the pieces sitting on orange syrup spills. Clean them all to finish the goal!" } },
        { "tip.box", new[] { "Kutuların yanında eşleştir ya da özel taşlarla kır.", "Match next to boxes or blast them with specials." } },
        { "tip.jar", new[] { "Kavanozdaki taş hareket edemez. Yanında eşleştirerek kavanozu kır.", "Jarred pieces can't move. Match next to them to break the jar." } },
        { "tip.package", new[] { "Sipariş paketlerini tepsinin en altına indir! Altlarındaki taşları patlat ya da tepsiyi çevir.", "Bring the order boxes to the bottom of the tray! Pop the pieces below them or rotate the tray." } },
        { "tip.honey", new[] { "Bal yayılır! Bir hamlede hiç bal kırmazsan yanındaki taşın üstüne akar. Yanında eşleştirerek temizle.", "Honey spreads! If you don't break any honey in a move, it flows onto a neighbor. Match next to it to clear it." } },
        { "tip.special", new[] { "4'lü, kare ve L şeklinde eşleşmeler özel taş yapar. Özel taşa dokunarak da patlatabilirsin.", "Matching 4, a square or an L makes a special piece. You can also tap a special to fire it." } },

        // ---------- Rehber ve tanitim kartlari (LUInfo) ----------
        { "guide.title", new[] { "Nasıl oynanır?", "How to play" } },
        { "guide.hello", new[] { "Merhaba, ben çırağın! Gel, her şeyin ne işe yaradığını sana göstereyim.", "Hi, I'm your apprentice! Come, let me show you what everything does." } },
        { "guide.basics", new[] { "Temel kurallar", "The basics" } },
        { "guide.specials", new[] { "Özel taşlar", "Special pieces" } },
        { "guide.tools", new[] { "Bölüm içi yardımcılar", "Helpers during a level" } },
        { "guide.obstacles", new[] { "Engeller ve hedefler", "Obstacles and goals" } },
        { "info.welcome", new[] { "Hoş geldin usta!", "Welcome, master!" } },
        { "info.welcome.d", new[] { "Çarşıdaki eski lokumcu dükkânı seni bekliyor. Bölüm geç, yıldız kazan, dükkânını yeniden aç!", "The old sweet shop in the bazaar is waiting for you. Beat levels, earn stars and reopen your shop!" } },
        { "info.match", new[] { "Üçünü yan yana getir", "Line up three" } },
        { "info.match.d", new[] { "Yan yana duran iki tatlının yerini parmağınla kaydırarak değiştir. Aynısından 3 tane yan yana gelince patlar.", "Swipe to swap two neighboring sweets. Three of the same in a row will pop." } },
        { "info.moves", new[] { "Hedefini tamamla", "Reach your goal" } },
        { "info.moves.d", new[] { "Üstte solda kalan hamlen, ortada hedefin yazar. Artan her hamle sana 5 altın daha kazandırır.", "Your moves are at the top left, your goal in the middle. Each move you save earns 5 more coins." } },
        { "info.star", new[] { "Yıldız", "Stars" } },
        { "info.star.d", new[] { "Kazandığın her bölüm 1 yıldız verir. Yıldızları Dükkân'da onarım görevlerine harcarsın.", "Every level you beat gives 1 star. Spend stars on repairs in your Shop." } },
        { "info.coin", new[] { "Altın", "Coins" } },
        { "info.coin.d", new[] { "Her bölümden en az 25 altın gelir, zor bölümler daha çok verir. Çarşı'dan güçlendirici alabilir, hamlen bitince +5 hamle satın alabilirsin.", "Each level gives at least 25 coins, and hard levels give more. Buy boosters at the Bazaar, or 5 more moves when you run out." } },
        { "info.streak", new[] { "Seri", "Streak" } },
        { "info.streak.d", new[] { "Üst üste kazandıkça bölüme hazır özel taşlarla başlarsın (en çok 3). Kaybedersen ya da bölümden çıkarsan seri sıfırlanır.", "Win in a row to start with ready-made special pieces (up to 3). Losing or leaving a level resets it." } },
        { "info.shop", new[] { "İlk yıldızın!", "Your first star!" } },
        { "info.shop.d", new[] { "Yıldızlarla dükkânını onarırsın. Haydi ilk görevi birlikte yapalım!", "Stars repair your shop. Let's do the first job together!" } },
        { "info.line", new[] { "Oklava", "Rolling pin" } },
        { "info.line.d", new[] { "4 aynı tatlıyı dizince oluşur. Patlayınca bütün satırı ya da sütunu temizler.", "Made by matching 4 in a line. Clears a whole row or column." } },
        { "info.bomb", new[] { "Bomba", "Bomb" } },
        { "info.bomb.d", new[] { "L ya da T şeklinde eşleşince oluşur. Çevresindeki 3×3 alanı patlatır.", "Made by matching in an L or T shape. Blasts the 3×3 area around it." } },
        { "info.spoon", new[] { "Kaşık", "Spoon" } },
        { "info.spoon.d", new[] { "4 aynı tatlıyı kare yapınca oluşur. Uçup hedefine yarayan bir taşı kırar.", "Made by matching 4 in a square. Flies off and hits a piece that helps your goal." } },
        { "info.rainbow", new[] { "Sürahi", "Jug" } },
        { "info.rainbow.d", new[] { "5 aynı tatlıyı dizince oluşur. Yanındaki tatlıyla değiştir: o renkten hepsini temizler.", "Made by matching 5 in a line. Swap it with a sweet to clear every sweet of that color." } },
        { "info.hammer", new[] { "Tokmak", "Mallet" } },
        { "info.hammer.d", new[] { "Önce tokmağa, sonra bir kareye dokun: o karedeki taşı ya da engeli kırar. Hamle harcamaz.", "Tap the mallet, then a tile: it smashes the piece or obstacle there. Costs no move." } },
        { "info.ladle", new[] { "Kepçe", "Ladle" } },
        { "info.ladle.d", new[] { "Önce kepçeye, sonra bir sıraya dokun: o satırı baştan sona temizler. Hamle harcamaz.", "Tap the ladle, then a row: it clears that whole row. Costs no move." } },
        { "info.shuffle", new[] { "Karıştır", "Shuffle" } },
        { "info.shuffle.d", new[] { "Tepsideki bütün tatlıların yerini karıştırır. Sıkışınca kullan. Hamle harcamaz.", "Mixes up all the sweets on the tray. Use it when you're stuck. Costs no move." } },
        { "info.undo", new[] { "Geri Al", "Undo" } },
        { "info.undo.d", new[] { "Son hamleni geri alır. Her bölümde 1 tane bedava, sonraki 2 tanesi reklam izleyerek.", "Takes back your last move. One free per level, two more by watching an ad." } },
        { "info.rotate", new[] { "Tepsiyi Çevir", "Rotate the tray" } },
        { "info.rotate.d", new[] { "Zincirleme patlatmalar göstergeyi doldurur. Dolunca tepsiyi sola ya da sağa çevir: en alttakiler dökülür. Hamle harcamaz.", "Cascades fill the meter. When full, turn the tray left or right: the bottom sweets spill out. Costs no move." } },
        { "info.syrup", new[] { "Şerbet", "Syrup" } },
        { "info.syrup.d", new[] { "Lekenin üstündeki tatlıyı patlatınca şerbet temizlenir.", "Pop the sweet on top of a spill to clean it." } },
        { "info.box", new[] { "Kutu", "Box" } },
        { "info.box.d", new[] { "Yanında eşleşme yaparak ya da özel taşla kırılır. Sağlam kutular 2-3 vuruş ister.", "Breaks when you match next to it or hit it with a special. Strong boxes take 2-3 hits." } },
        { "info.oven", new[] { "Ocak", "Stove" } },
        { "info.oven.d", new[] { "Üstünde patlattığın her tatlı hamuru bir kademe pişirir: hamur, yufka, baklava.", "Each sweet popped on it bakes the dough one step: dough, pastry, baklava." } },
        { "info.jar", new[] { "Kavanoz", "Jar" } },
        { "info.jar.d", new[] { "İçindeki tatlı kıpırdamaz. Yanında eşleşme yapınca kavanoz kırılır.", "The sweet inside can't move. Match next to it to break the jar." } },
        { "info.package", new[] { "Sipariş paketi", "Order box" } },
        { "info.package.d", new[] { "Patlamaz. Altını boşaltarak ya da tepsiyi çevirerek en alta indir.", "It can't be popped. Clear the way below it, or rotate the tray, to bring it to the bottom." } },
        { "info.honey", new[] { "Bal", "Honey" } },
        { "info.honey.d", new[] { "Yanında eşleşince temizlenir. Hiç bal kırmadığın hamlede bir kare daha yayılır.", "Match next to it to clear it. If you break none in a move, it spreads one tile." } },
        { "info.chest", new[] { "Kilitli sandık", "Locked chest" } },
        { "info.chest.d", new[] { "Yanında eşleşme yapmak yetmez. Oklava, bomba, kaşık gibi özel taşlarla kırılır.", "Matching next to it won't do. Break it with specials: rolling pin, bomb or spoon." } },
        { "info.fabric", new[] { "Kumaş topu", "Fabric roll" } },
        { "info.fabric.d", new[] { "Yalnız kendi rengindeki tatlılar yanında eşleşince açılır.", "Opens only when sweets of its own color match next to it." } },
        { "info.samovar", new[] { "Semaver", "Samovar" } },
        { "info.samovar.d", new[] { "Üstündeki sayı bitmeden yanında 3 kez eşleştir. Yetişemezsen taşar, çevresini şerbete bular.", "Match next to it 3 times before the number runs out, or it boils over and covers its surroundings in syrup." } },
        { "info.pigeon", new[] { "Güvercin", "Pigeon" } },
        { "info.pigeon.d", new[] { "Üstüne konduğu tatlıyı patlatınca yakalanır. Her hamlede başka bir tatlıya uçar.", "Pop the sweet it sits on to catch it. It flies to another sweet after every move." } },
        { "info.mill", new[] { "Kahve değirmeni", "Coffee mill" } },
        { "info.mill.d", new[] { "İki hamlede bir tepsiye kahve çekirdeği fırlatır. Yanında 4 kez eşleştirip durdur.", "Throws a coffee bean onto the tray every two moves. Match next to it 4 times to stop it." } },
        { "info.steam", new[] { "Hamam buharı", "Bath steam" } },
        { "info.steam.d", new[] { "Altındaki tatlıyı gizler. Yanında eşleşince dağılır; hiç dağıtmadığın hamlede yayılır.", "Hides the sweet below. Match next to it to clear it; if you clear none in a move, it spreads." } },
        { "info.belt", new[] { "Yürüyen tezgâh", "Moving counter" } },
        { "info.belt.d", new[] { "Üstündeki tatlılar her hamleden sonra ok yönünde bir kare kayar. Hesabını ona göre yap.", "Sweets on it slide one tile along the arrows after every move. Plan ahead." } },
        { "info.gate", new[] { "Çarşı geçidi", "Bazaar gate" } },
        { "info.gate.d", new[] { "İki kapı birbirine bağlıdır: her hamleden sonra içlerindeki tatlılar yer değiştirir.", "The two gates are linked: after every move the sweets inside them trade places." } },
        { "info.line.s", new[] { "Tepside hazır bir oklavayla başlarsın: bütün satırı ya da sütunu temizler.", "Start with a rolling pin on the tray: it clears a whole row or column." } },
        { "info.bomb.s", new[] { "Tepside hazır bir bombayla başlarsın: çevresindeki 3×3 alanı patlatır.", "Start with a bomb on the tray: it blasts the 3×3 area around it." } },
        { "info.rainbow.s", new[] { "Tepside hazır bir sürahiyle başlarsın: seçtiğin renkten hepsini temizler.", "Start with a jug on the tray: it clears every sweet of one color." } },
        { "info.made", new[] { "{0} yaptın!", "You made a {0}!" } },
        { "info.use", new[] { "Kullan", "Use it" } },
        { "start.pick", new[] { "Dokun: ne işe yaradığını gör ve bölüme onunla başla.", "Tap to see what it does and start the level with it." } },
        { "start.reward", new[] { "Kazanınca", "You'll win" } },
        { "goal.do.color", new[] { "{0} topla", "Collect {0}" } },
        { "goal.do.baklava", new[] { "Ocakta baklava pişir", "Bake baklava" } },
        { "goal.do.box", new[] { "Kutuları kır", "Break the boxes" } },
        { "goal.do.syrup", new[] { "Şerbeti temizle", "Clean the syrup" } },
        { "goal.do.jar", new[] { "Kavanozları kır", "Break the jars" } },
        { "goal.do.package", new[] { "Paketleri alta indir", "Bring boxes down" } },
        { "goal.do.honey", new[] { "Balı temizle", "Clear the honey" } },
        { "goal.do.chest", new[] { "Sandıkları kır", "Break the chests" } },
        { "goal.do.fabric", new[] { "Kumaşları aç", "Open the fabrics" } },
        { "goal.do.samovar", new[] { "Semaveri söndür", "Put out the samovar" } },
        { "goal.do.pigeon", new[] { "Güvercinleri yakala", "Catch the pigeons" } },
        { "goal.do.mill", new[] { "Değirmeni durdur", "Stop the mill" } },
        { "goal.do.steam", new[] { "Buharı dağıt", "Clear the steam" } },
        { "piece.0", new[] { "Gül lokumu", "rose delight" } },
        { "piece.1", new[] { "Fıstıklı lokum", "pistachio delight" } },
        { "piece.2", new[] { "Limon şekeri", "lemon candy" } },
        { "piece.3", new[] { "Naneli şeker", "mint candy" } },
        { "piece.4", new[] { "Cezerye", "cezerye" } },
        { "piece.5", new[] { "Pişmaniye", "cotton halva" } },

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
        { "win.earned", new[] { "Kazandıkların", "You earned" } },
        { "win.star", new[] { "yıldız", "star" } },
        { "win.coins", new[] { "altın", "coins" } },
        { "win.repair", new[] { "Dükkânı onar", "Repair the shop" } },
        { "win.bonus", new[] { "Artan {0} hamle = +{1} altın", "{0} moves left = +{1} coins" } },
        { "lose.title", new[] { "Hamlen bitti", "Out of moves" } },
        { "lose.left", new[] { "Kalan hedef", "Still to go" } },
        { "lose.almost", new[] { "Az kaldı!", "So close!" } },
        { "lose.more", new[] { "+5 hamle", "+5 moves" } },
        { "lose.moreAd", new[] { "Reklam izle: +5 hamle", "Watch ad: +5 moves" } },
        { "lose.moreCoins", new[] { "+5 hamle ({0} altın)", "+5 moves ({0} coins)" } },
        { "lose.retry", new[] { "Tekrar dene", "Try again" } },
        { "lose.menu", new[] { "Ana sayfa", "Main menu" } },
        { "lose.need", new[] { "+5 hamle için {0} altın daha lazım", "You need {0} more coins for +5 moves" } },
        { "lose.noCoins", new[] { "Yeterli altının yok", "Not enough coins" } },
        { "lose.streakLost", new[] { "Serin sıfırlandı", "Your streak was reset" } },
        { "exit.title", new[] { "Gidiyor musun?", "Leaving already?" } },
        { "exit.d", new[] { "Lokumlar ve çırağın seni burada bekleyecek.", "Your apprentice and the delights will be waiting for you." } },
        { "exit.stay", new[] { "Kal", "Stay" } },
        { "exit.leave", new[] { "Oyundan çık", "Quit game" } },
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
        { "shop.title", new[] { "Çarşı", "Bazaar" } },
        { "shop.owned", new[] { "Alındı", "Owned" } },
        { "shop.sectionPacks", new[] { "Altın ve paketler", "Coins and bundles" } },
        { "shop.sectionBoosters", new[] { "Güçlendiriciler", "Boosters" } },
        { "shop.sectionFree", new[] { "Her gün bedava", "Free every day" } },
        { "shop.free.d", new[] { "Reklam izle, altını kap. Bugün kalan: {0}", "Watch an ad, grab the coins. Left today: {0}" } },
        { "shop.free.none", new[] { "Bugünkü haklarını kullandın. Yarın yine gel!", "You've used today's offers. Come back tomorrow!" } },
        { "shop.watch", new[] { "İzle", "Watch" } },
        { "shop.tomorrow", new[] { "Yarın", "Tomorrow" } },
        { "offer.watch", new[] { "Reklam izle", "Watch ad" } },
        { "offer.no", new[] { "Vazgeç", "No thanks" } },
        { "offer.booster", new[] { "{0} bitti", "Out of: {0}" } },
        { "offer.booster.d", new[] { "Kısa bir reklam izle, 1 {0} senin olsun.\nBugün kalan hakkın: {1}", "Watch a short ad and get 1 {0}.\nLeft today: {1}" } },
        { "offer.shop", new[] { "{0} bitti. Çarşı'dan alabilirsin!", "Out of: {0}. Get more at the Bazaar!" } },
        { "offer.streak", new[] { "Serini koru!", "Keep your streak!" } },
        { "offer.streak.d", new[] { "Üst üste {0} bölüm kazandın. Reklam izlersen serin sıfırlanmaz, yine özel taşlarla başlarsın.", "You won {0} levels in a row. Watch an ad to keep your streak and start with special pieces again." } },
        { "offer.streakNo", new[] { "Sıfırlansın", "Let it reset" } },
        { "offer.streakOk", new[] { "Serin korundu!", "Streak saved!" } },
        { "offer.coinsOk", new[] { "+{0} altın", "+{0} coins" } },
        { "shop.have", new[] { "Elinde: {0}", "You have: {0}" } },
        { "shop.bought", new[] { "Güçlendiriciler eklendi!", "Boosters added!" } },
        { "shop.allDone", new[] { "Bütün dükkân onarıldı! Yeni bölgeler yakında.", "The whole shop is restored! New areas soon." } },
        { "shop.areaOf", new[] { "Bölge {0} / {1}", "Area {0} of {1}" } },
        { "shop.cost", new[] { "{0} yıldız", "{0} stars" } },
        { "shop.needStars", new[] { "Yeterli yıldızın yok. Bölüm geçerek yıldız kazan!", "Not enough stars. Beat levels to earn stars!" } },
        { "shop.taskDone", new[] { "Görev tamam! +{0} altın", "Task done! +{0} coins" } },
        { "shop.areaDoneTitle", new[] { "{0} tamam!", "{0}: done!" } },
        { "shop.eachBooster", new[] { "Hepsinden +1", "+1 of each" } },
        { "shop.nextArea", new[] { "Sıradaki bölge: {0}", "Next area: {0}" } },
        { "iap.noads", new[] { "Reklamları kaldır", "Remove ads" } },
        { "iap.noads.desc", new[] { "Ara reklamlar tamamen kalkar. Ödüllü reklamlar isteğe bağlı kalır.", "No more interstitial ads. Rewarded ads stay optional." } },
        { "iap.master", new[] { "Usta paketi", "Master bundle" } },
        { "iap.master.desc", new[] { "Reklamsız oyun + 6.000 altın + güçlendiriciler. Tek seferlik.", "Ad-free game + 6,000 coins + boosters. One time only." } },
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
