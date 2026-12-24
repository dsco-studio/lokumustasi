using UnityEngine;

// Ana sayfa: atolyenin ici (gecici iskelet)
public class LUEv : MonoBehaviour
{
    public static LUEv I { get; private set; }
    public static LUEv Kur(Transform ust) { var t = LUModel.Bos("Ev", ust); I = t.gameObject.AddComponent<LUEv>(); t.gameObject.SetActive(false); return I; }
    public void Kamera(Camera k, out Vector3 yer, out Quaternion bak) { bak = Quaternion.LookRotation(new Vector3(0, -LUDunya.SE, LUDunya.CE), new Vector3(0, LUDunya.CE, LUDunya.SE)); yer = -(bak * Vector3.forward) * LUDunya.Uzak; k.fieldOfView = 12.7f; k.nearClipPlane = 77; k.farClipPlane = 101; }
    void OnDestroy() { if (I == this) I = null; }
}
