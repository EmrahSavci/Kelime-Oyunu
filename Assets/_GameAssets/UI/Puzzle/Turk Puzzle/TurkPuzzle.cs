using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class TurkPuzzle : PuzzleBase
{
    [SerializeField] private GameObject[] puzzleTiles;
    public bool IsClicable = true;
   
    public int TileCount=>puzzleTiles.Length;

    public int completeCount = 0;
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
        ResetTileRotation();
        PuzzleManager.Instance.ResetPuzzle(ResetTileRotation);
        PuzzleManager.Instance.PuzzleComplete(OnComplete);
        civilizationPuzzleAudioSource = GetComponent<AudioSource>();
    }

    public void ResetTileRotation()
    {
        completeCount = 0;
        isPuzzleCompleted = false;
        IsClicable = true;
        for (int i = 0; i < TileCount; i++)
        {
            puzzleTiles[i].transform.eulerAngles=new Vector3(0,0, 90 * UnityEngine.Random.Range(1, 4));
        }
    }
    public void RotateTile(int puzzleTileIndex)
    {
        if (!IsClicable)
            return;
        IsClicable = false;
        float currentRotationValue=puzzleTiles[puzzleTileIndex].transform.eulerAngles.z;
        float nextRotation=currentRotationValue+90;
        LeanTween.rotateAround(puzzleTiles[puzzleTileIndex], Vector3.forward, 90, 0.5f).setOnComplete(() =>Controll() );

        civilizationPuzzleAudioSource.clip = clickSound;
        civilizationPuzzleAudioSource.Play();
    }
    private bool isPuzzleCompleted = false;

    private async void Controll()
    {
        if (isPuzzleCompleted)
            return;

        completeCount = 0;
        IsClicable = true;

        for (int i = 0; i < TileCount; i++)
        {
            var tile = puzzleTiles[i];

            float rotationZ = tile.transform.eulerAngles.z;

            if (Mathf.Abs(Mathf.DeltaAngle(rotationZ, 0f)) < 0.1f)
            {
                completeCount++;
            }
        }

        Debug.Log($"Tamamlanan: {completeCount}/{TileCount}");

        if (completeCount != TileCount)
            return;

        isPuzzleCompleted = true;
        IsClicable = false;

        await UniTask.Delay(1000);

        Debug.Log("Puzzle Tamamlandı");

        civilizationPuzzleAudioSource.clip = completeSound;
        civilizationPuzzleAudioSource.Play();

        OnComplete?.Invoke();

        gameObject.SetActive(false);
    }
}
