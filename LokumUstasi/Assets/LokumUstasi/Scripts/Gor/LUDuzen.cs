using UnityEngine;

// 2.0: bolum ekraninin dikey paylasimi. Arayuz (piksel, en az 1080x1920 tuval) ve dunya (birim, ekran 20 birim yuksek) ayni sayilari buradan okur.
// Ustten: gosterge paneli | atolye | bakir tepsi | paket bandi | seker dugmeler. Once tepsi olabildigince buyuk olur, artan yer iki atolye seridine dagitilir.
public static class LUDuzen
{
    public static float CH = 2340, CW = 1080, PX = 20f / 2340f, VW = 9.23f;     // tuval (piksel), piksel -> birim, ekran eni (birim)
    public static float UstPay, AltPay;                                         // centik ve alt cizgi (piksel)
    public const float HudBoy = 220, GucBoy = 258;                              // gosterge paneli ve dugme sirasi (piksel, paylar haric)
    public const float Kenar = .70f, Topuz = .98f;                              // tepsi cercevesi (hucre): dis boy = n + Kenar, topuzlarla en = n + Topuz
    public static float C = 1, TepsiY, TepsiUst, TepsiAlt, HudAlt, GucUst;      // hucre boyu; ekran birimi: tepsi ortasi, ustu, alti, panelin alti, dugmelerin ustu
    public static int Surum;
    static int imza;

    public static void Olc()
    {
        float oran = Screen.height > 0 ? Screen.width / (float)Screen.height : .4615f; oran = Mathf.Clamp(oran, .3f, 3f);
        CH = Mathf.Max(1920f, 1080f / oran); PX = 20f / CH; VW = 20f * oran; CW = VW / PX; var sa = Screen.safeArea; float k = CH / Mathf.Max(1, Screen.height);
        UstPay = Mathf.Max(0, Screen.height - sa.yMax) * k; AltPay = Mathf.Max(0, sa.yMin) * k;
    }
    public static void Hesapla(int n)
    {
        Olc(); float bos = CH - UstPay - AltPay - HudBoy - GucBoy; const float ustEnAz = 205, altEnAz = 130;
        C = Mathf.Min(VW / 9.23f * 8.98f / (n + Topuz), (bos - ustEnAz - altEnAz) * PX / (n + Kenar)); float dis = (n + Kenar) * C / PX, kal = bos - dis;
        float ust = Mathf.Clamp(kal * .605f, ustEnAz, 480), alt = kal - ust; if (alt > 390) { float f = alt - 390; ust += f * .5f; alt = kal - ust; }
        HudAlt = 10 - (UstPay + HudBoy) * PX; TepsiUst = HudAlt - ust * PX; TepsiY = TepsiUst - dis * PX * .5f; TepsiAlt = TepsiUst - dis * PX; GucUst = -10 + (AltPay + GucBoy) * PX;
        int im = (CH, CW, UstPay, AltPay, n).GetHashCode(); if (im != imza) { imza = im; Surum++; }
    }
}
