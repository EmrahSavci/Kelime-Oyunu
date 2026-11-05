using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// WEP - Pers / 8-tasli 3x3 kaydirma bulmacasi.
/// Tile IDs: 1..8. Empty cell ID: 0. The ninth tile is REVEALED after solving.
/// No DOTween or other plugin is required.
/// </summary>
public class PersSlidingPuzzle : PuzzleBase
{
    [Header("UI - all tile RectTransforms are children of same board RectTransform")]
    [SerializeField] private RectTransform[] pieces = new RectTransform[8]; // 1 to 8
    [SerializeField] private RectTransform ninthRevealPiece; // optional: final decorative 9th piece
    [SerializeField] private float cellStep = 115f; // for 941x1672 reference canvas
    [SerializeField] private float moveDuration = 0.17f;
    [SerializeField] private Action onPuzzleSolved;

    // This initial state is guaranteed solvable; 9 legal moves from the solved state.
    private static readonly int[] initial = { 2, 3, 6, 1, 5, 4, 7, 0, 8 };
    private readonly int[] cells = new int[9];
    private int emptyCell;
    private bool isAnimating;
    private bool completed;

    private void OnEnable()
    {
        onPuzzleSolved += Discovery.Instance.OpenChestAnimation;
    }
    private void OnDisable()
    {
        onPuzzleSolved -= Discovery.Instance.OpenChestAnimation;
    }
    private void Start()
    {
        ResetPuzzle();
        PuzzleManager.Instance.ResetPuzzle(ResetPuzzle);
        PuzzleManager.Instance.PuzzleComplete(PuzzleComplete);
        civilizationPuzzleAudioSource=GetComponent<AudioSource>();
    }

    public void ResetPuzzle()
    {
        StopAllCoroutines();
        System.Array.Copy(initial, cells, initial.Length);
        emptyCell = System.Array.IndexOf(cells, 0);
        isAnimating = false;
        completed = false;
        if (ninthRevealPiece != null) ninthRevealPiece.gameObject.SetActive(false);
        for (int i = 0; i < cells.Length; i++)
        {
            int id = cells[i];
            if (id != 0) pieces[id - 1].anchoredPosition = SlotPosition(i);
        }
    }

    // Call via UI Button.OnClick passing the specific piece ID (1..8).
    public void OnPieceClicked(int id)
    {
        if (isAnimating || completed || id < 1 || id > 8) return;
        int fromCell = System.Array.IndexOf(cells, id);
        if (fromCell < 0 || !IsAdjacent(fromCell, emptyCell)) return;
        StartCoroutine(SlideToEmpty(id, fromCell, emptyCell));
        civilizationPuzzleAudioSource.clip = clickSound;
        civilizationPuzzleAudioSource.Play();
    }

    private IEnumerator SlideToEmpty(int id, int fromCell, int toCell)
    {
        isAnimating = true;
        RectTransform rt = pieces[id - 1];
        Vector2 start = rt.anchoredPosition;
        Vector2 target = SlotPosition(toCell);
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, moveDuration);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t); // smoothstep
            rt.anchoredPosition = Vector2.LerpUnclamped(start, target, t);
            yield return null;
        }
        rt.anchoredPosition = target;
        cells[toCell] = id;
        cells[fromCell] = 0;
        emptyCell = fromCell;
        isAnimating = false;

        if (IsSolved())
        {
             // wire door-opening animation here
             PuzzleComplete();
        }
    }

    private static bool IsAdjacent(int a, int b)
    {
        int ar = a / 3, ac = a % 3, br = b / 3, bc = b % 3;
        return Mathf.Abs(ar - br) + Mathf.Abs(ac - bc) == 1;
    }

    private Vector2 SlotPosition(int index)
    {
        int row = index / 3, col = index % 3;
        return new Vector2((col - 1) * cellStep, (1 - row) * cellStep);
    }

    private bool IsSolved()
    {
        for (int i = 0; i < 8; i++) if (cells[i] != i + 1) return false;
        return cells[8] == 0;
    }
    async void PuzzleComplete()
    {
        completed = true;
        if (ninthRevealPiece != null)
        {
            ninthRevealPiece.anchoredPosition = SlotPosition(8);
            ninthRevealPiece.gameObject.SetActive(true);
        }
        civilizationPuzzleAudioSource.clip = completeSound;
        civilizationPuzzleAudioSource.Play();
        await UniTask.Delay(2000);
       
        onPuzzleSolved?.Invoke();
        gameObject.SetActive(false);
    }
}
