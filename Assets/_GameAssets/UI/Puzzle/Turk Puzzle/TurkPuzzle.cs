using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class TurkPuzzle : MonoBehaviour
{
    [SerializeField] private GameObject[] puzzleTiles;
    public bool IsClicable = true;
    public Action OnComplete;
    public int TileCount=>puzzleTiles.Length;
    private void OnEnable()
    {
        
    }
    private void OnDisable()
    {
        
    }
    void Start()
    {
        
    }
    public void ResetTileRotation()
    {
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
    }
    async void Controll()
    { 
        int completeCount = 0;
        IsClicable = true;
        for (int i = 0; i < TileCount; i++) 
            {
                var tile = puzzleTiles[i];
                if (tile.transform.eulerAngles.z == 360 || tile.transform.eulerAngles.z ==0)
                    completeCount++;

            }
        await UniTask.WaitUntil(() => completeCount >= TileCount);
        Debug.Log("Puzzle Tamamlandı");
        OnComplete?.Invoke();
    }
}
