using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    [SerializeField] private PuzzleBase[] civilizationPuzzles;
    [SerializeField] private TextMeshProUGUI civilizationPuzzleTitle;
    [SerializeField] private TextMeshProUGUI civilizationPuzzleDesc;

    [SerializeField] private Button resetButton;
    [SerializeField] private Button puzzleCompleteButton;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        
    }

    public void GetPuzzleInfo(CivilizationType civilizationType)
    {
        gameObject.SetActive(true);
        foreach (var item in civilizationPuzzles)
        {
            item.gameObject.SetActive(false);
            if (item.CivilizationType == civilizationType)
            {
                item.gameObject.SetActive(true);
                civilizationPuzzleTitle.text = item.civilizationPuzzleTitle;
                civilizationPuzzleDesc.text = item.civilizationPuzzleDescription;
            }

        }
    }
    public void ResetPuzzle(Action action)
    {
        resetButton.onClick.RemoveAllListeners();
        resetButton.onClick.AddListener(() => action?.Invoke());
    }
    public void PuzzleComplete(Action action)
    {
        puzzleCompleteButton.onClick.RemoveAllListeners();
        puzzleCompleteButton.onClick.AddListener(() => RewardedAdManager.Instance.ShowPuzzleAds(action));
        
    }
}
