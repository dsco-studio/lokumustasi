using System.Collections.Generic;
using UnityEngine;

// Tahtadaki bir resim (eski SpriteRenderer'in yerini tutar). Yeri, boyu ve donusu transform'da, 2B tahta duzleminde durur (x sag, y yukari; -z = tahtadan yukseklik);
// LUTahtaG hepsini her karede 3B'ye cevirip tek cizimde kabartma olarak cizer. Boylece oyunun butun canlandirma kodu ve sureleri ayni kalir.
public sealed class LUOge : MonoBehaviour
{
    public static readonly List<LUOge> Hepsi = new List<LUOge>(512);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { Hepsi.Clear(); }
    int no = -1; Sprite sp;
    public int Goz { get; private set; } = -1;                 // atlastaki yeri (LUAtlas)
    public Sprite sprite { get => sp; set { sp = value; Goz = LUAtlas.Goz(value); } }
    public string Resim { set { sp = null; Goz = LUAtlas.Goz(value); } }
    public Color color = Color.white; public int sortingOrder;
    public bool flipX, kes;                                    // kes: tepsinin disinda kalan kismi gorunmez (ustten giren taslar)
    public float parla, gri;                                   // beyaz parlama, soldurma (0..1)
    void OnEnable() { no = Hepsi.Count; Hepsi.Add(this); }
    void OnDisable() { if (no < 0 || no >= Hepsi.Count || Hepsi[no] != this) return; int s = Hepsi.Count - 1; var o = Hepsi[s]; Hepsi[no] = o; o.no = no; Hepsi.RemoveAt(s); no = -1; }
}
