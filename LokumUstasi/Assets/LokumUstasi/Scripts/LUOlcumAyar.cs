// Reklam olcumu kimlikleri (gizli degil; uygulamanin icine gomulur). Cay Ocagi 2.0.1 ile ayni duzen.
// Meta: developers.facebook.com -> "Lokum Ustasi" uygulamasi -> Ayarlar > Temel (Uygulama Kimligi) ve Gelismis (Istemci Belirteci).
// App Secret (Uygulama Gizli Anahtari) ASLA buraya yazilmaz. Bos birakilirsa Facebook SDK baslamaz (Firebase calisir).
// Firebase: Editor/Olcum/GoogleService-Info.plist (iOS) ve Editor/Olcum/google-services.json (Android).
public static class LUOlcumAyar
{
    public const string FacebookAppId = "1483868026603128";
    public const string FacebookClientToken = "a0daf6de2ed506fc7e7f93c6d0ab3882";
    public static bool FacebookVar => FacebookAppId.Length > 0 && FacebookClientToken.Length > 0;
}
