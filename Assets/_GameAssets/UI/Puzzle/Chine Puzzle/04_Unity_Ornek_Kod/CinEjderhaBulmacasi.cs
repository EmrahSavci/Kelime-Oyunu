using UnityEngine;
using UnityEngine.UI;

// WEP Çin - Ejderhanın Mührü: 3 yatay yeşim paneli
// Place 3 RawImage objects on top of the static scene background.
// RawImage uses wrapping UVs to shift each horizontal strip in 5 steps.
public class CinEjderhaBulmacasi : MonoBehaviour
{
    [SerializeField] private RawImage[] paneller = new RawImage[3];
    [SerializeField] private int[] baslangic = { 1, 3, 2 };
    [SerializeField] private GameObject basariEkrani;
    private const int AdimSayisi = 5;
    private readonly int[] adimlar = new int[3];
    private bool tamamlandi;

    private void Start()
    {
        Sifirla();
    }

    // Call from 6 invisible Unity UI Buttons covering the arrows in the background.
    // Each button invokes Sola(0), Saga(0), Sola(1), etc.
    public void Sola(int panelIndex) { Kaydir(panelIndex, -1); }
    public void Saga(int panelIndex) { Kaydir(panelIndex, +1); }

    private void Kaydir(int i, int yon)
    {
        if (tamamlandi || i < 0 || i >= 3) return;
        adimlar[i] = (adimlar[i] + yon + AdimSayisi) % AdimSayisi;
        GorseliGuncelle(i);
        if (adimlar[0] == 0 && adimlar[1] == 0 && adimlar[2] == 0)
        {
            tamamlandi = true;
            if (basariEkrani != null) basariEkrani.SetActive(true);
            // Hook the existing third-treasure award / final-door animation here.
        }
    }

    private void GorseliGuncelle(int i)
    {
        if (paneller[i] == null) return;
        if (paneller[i].texture != null)
        {
            paneller[i].texture.wrapMode = TextureWrapMode.Repeat;
        }
        paneller[i].uvRect = new Rect(adimlar[i] / (float)AdimSayisi, 0f, 1f, 1f);
    }

    public void Sifirla()
    {
        tamamlandi = false;
        if (basariEkrani != null) basariEkrani.SetActive(false);
        for (int i = 0; i < 3; i++)
        {
            adimlar[i] = ((baslangic[i] % AdimSayisi) + AdimSayisi) % AdimSayisi;
            GorseliGuncelle(i);
        }
    }
}
