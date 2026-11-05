using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Unity UI / RectTransform 2D rotation prototype.
// Attach to one UI object, assign two rotating ring RectTransforms in Inspector.
public class Unity_HalkaPrototip : PuzzleBase
{
    [SerializeField] private RectTransform disHalka;
    [SerializeField] private RectTransform icHalka;
    [SerializeField] private int adimSayisi = 8; // 45° steps
    [SerializeField] private int baslangicDis = 2;
    [SerializeField] private int baslangicIc = 7;
    [SerializeField] private Action completePuzzle;

    private int disAdim;
    private int icAdim;
    private bool tamamlandi;

    private void Start()
    { 
        
        Sifirla();
        PuzzleManager.Instance.ResetPuzzle(Sifirla);
        PuzzleManager.Instance.PuzzleComplete(CompletePuzzle);
        civilizationPuzzleAudioSource = GetComponent<AudioSource>();
        
    }
    private void OnEnable()
    {
        completePuzzle+= Discovery.Instance.OpenChestAnimation;
    }
    private void OnDisable()
    {
        completePuzzle-= Discovery.Instance.OpenChestAnimation;
    }
    // Wire these public methods to UI Buttons' OnClick callbacks.
    public void DisHalkayiCevir() {
        if (tamamlandi) return;
        disAdim = (disAdim + 1) % adimSayisi;

        civilizationPuzzleAudioSource.clip = clickSound;
        civilizationPuzzleAudioSource.Play();
        Guncelle();
    }

    public void IcHalkayiCevir() {
        if (tamamlandi) return;
        icAdim = (icAdim + 1) % adimSayisi;
        civilizationPuzzleAudioSource.clip = clickSound;
        civilizationPuzzleAudioSource.Play();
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
            CompletePuzzle();
        }
    }
    public async void CompletePuzzle()
    {
        tamamlandi = true;
        civilizationPuzzleAudioSource.clip = completeSound;
        civilizationPuzzleAudioSource.Play();
        await UniTask.Delay(2000);
        completePuzzle?.Invoke();
        gameObject.SetActive(false);
    }
}
