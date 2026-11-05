using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// WEP - Han'in Gizli Sandigi. Six buttons, three matching pairs.
/// No physics or 3D objects required. Attach to a GameObject in a Canvas.
/// </summary>
public class MongolSealMatchPuzzle : PuzzleBase
{
    [Header("Six tile buttons, left-to-right, top row first")]
    [SerializeField] private Button[] tileButtons = new Button[6];
    [SerializeField] private Image[] tileImages = new Image[6];

    [Header("Sprites")]
    [SerializeField] private Sprite closedSeal;
    [SerializeField] private Sprite horseSeal;
    [SerializeField] private Sprite yurtSeal;
    [SerializeField] private Sprite tamgaSeal;

    [Header("Optional")]
    [SerializeField, Min(0.1f)] private float mismatchDelaySeconds = 0.85f;
    [SerializeField] private Animator chestAnimator;
    [SerializeField] private string chestOpenTrigger = "Open";
    [SerializeField] private AudioClip wrongMatchSound;
    

    // Values 0: horse, 1: yurt, 2: tamga; always two of each.
    private readonly int[] symbols = { 0, 0, 1, 1, 2, 2 };
    private readonly bool[] matched = new bool[6];
    private int first = -1;
    private int second = -1;
    private bool busy;
    private bool complete;


    private void Awake()
    {
        if (tileButtons.Length != 6 || tileImages.Length != 6)
        {
            Debug.LogError("MongolSealMatchPuzzle: Assign exactly six buttons and images.");
            enabled = false;
            return;
        }
        for (int index = 0; index < 6; index++)
        {
            int captured = index;
            tileButtons[index].onClick.AddListener(() => SelectTile(captured));
        }
    }
    public Action OnComplete;
    private void OnEnable()
    {
        OnComplete += Discovery.Instance.OpenChestAnimation;
    }
    private void OnDisable()
    {
        OnComplete -= Discovery.Instance.OpenChestAnimation;
    }
    private void Start()
    {
        ResetGame();
        PuzzleManager.Instance.ResetPuzzle(ResetGame);
        PuzzleManager.Instance.PuzzleComplete(PuzzleComplete);
        civilizationPuzzleAudioSource = GetComponent<AudioSource>();
    }

   

    public void ResetGame()
    {
        StopAllCoroutines();
        first = second = -1;
        busy = false;
        complete = false;
        for (int i = 0; i < 6; i++) matched[i] = false;
        // Fisher-Yates shuffle: three guaranteed matching pairs each round.
        for (int i = symbols.Length - 1; i > 0; i--)
        {
            int j =UnityEngine.Random.Range(0, i + 1);
            (symbols[i], symbols[j]) = (symbols[j], symbols[i]);
        }
        for (int i = 0; i < 6; i++)
        {
            tileImages[i].sprite = closedSeal;
            tileImages[i].color = Color.white;
            tileButtons[i].interactable = true;
        }
    }

    private void SelectTile(int index)
    {
        if (!enabled || busy || complete || matched[index] || index == first) return;
        tileImages[index].sprite = GetSymbolSprite(symbols[index]);
        civilizationPuzzleAudioSource.clip = clickSound;
        civilizationPuzzleAudioSource.Play();
        if (first < 0)
        {
            first = index;
            return;
        }
        second = index;
        if (symbols[first] == symbols[second])
        {
            matched[first] = true;
            matched[second] = true;
            tileButtons[first].interactable = false;
            tileButtons[second].interactable = false;
            first = second = -1;
            int matchedCount = 0;
            for (int i = 0; i < 6; i++) if (matched[i]) matchedCount++;
            if (matchedCount == 6)
            {
                PuzzleComplete();
            }
        }
        else
        {
            StartCoroutine(CloseMismatched());
        }
    }

    private IEnumerator CloseMismatched()
    {
        busy = true;
        yield return new WaitForSeconds(mismatchDelaySeconds);
        tileImages[first].sprite = closedSeal;
        tileImages[second].sprite = closedSeal;
        first = second = -1;
        busy = false;
        civilizationPuzzleAudioSource.clip = wrongMatchSound;
        civilizationPuzzleAudioSource.Play();
    }

    private Sprite GetSymbolSprite(int type)
    {
        switch (type)
        {
            case 0: return horseSeal;
            case 1: return yurtSeal;
            default: return tamgaSeal;
        }
    }
    async void PuzzleComplete()
    {
        complete = true;
        civilizationPuzzleAudioSource.clip = completeSound;
        civilizationPuzzleAudioSource.Play();
        await UniTask.Delay(2000);
        
        OnComplete?.Invoke();
        gameObject.SetActive(false);
    }
}
