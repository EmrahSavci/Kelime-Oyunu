using UnityEngine;
using UnityEngine.Events;

// Unity UI / RectTransform 2D rotation prototype.
// Attach to one UI object, assign two rotating ring RectTransforms in Inspector.
public class Unity_HalkaPrototip : MonoBehaviour
{
    [SerializeField] private RectTransform disHalka;
    [SerializeField] private RectTransform icHalka;
    [SerializeField] private int adimSayisi = 8; // 45° steps
    [SerializeField] private int baslangicDis = 2;
    [SerializeField] private int baslangicIc = 7;
    [SerializeField] private UnityEvent kapiAcildi;

    private int disAdim;
    private int icAdim;
    private bool tamamlandi;

    private void Start() { Sifirla(); }

    // Wire these public methods to UI Buttons' OnClick callbacks.
    public void DisHalkayiCevir() {
        if (tamamlandi) return;
        disAdim = (disAdim + 1) % adimSayisi;
        Guncelle();
    }

    public void IcHalkayiCevir() {
        if (tamamlandi) return;
        icAdim = (icAdim + 1) % adimSayisi;
        Guncelle();
    }

    public void Sifirla() {
        tamamlandi = false;
        disAdim = ((baslangicDis % adimSayisi) + adimSayisi) % adimSayisi;
        icAdim = ((baslangicIc % adimSayisi) + adimSayisi) % adimSayisi;
        Guncelle();
    }

    private void Guncelle() {
        if (disHalka == null || icHalka == null || adimSayisi < 2) return;
        float aci = 360f / adimSayisi;
        disHalka.localRotation = Quaternion.Euler(0, 0, disAdim * aci);
        icHalka.localRotation = Quaternion.Euler(0, 0, icAdim * aci);
        if (!tamamlandi && disAdim == 0 && icAdim == 0) {
            tamamlandi = true;
            kapiAcildi?.Invoke();
        }
    }
}
