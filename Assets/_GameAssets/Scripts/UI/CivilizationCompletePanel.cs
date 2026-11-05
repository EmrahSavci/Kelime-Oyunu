
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CivilizationCompletePanel : MonoBehaviour
{
    [SerializeField] private List<CompletePanelInfo> completePanels;
    [SerializeField] private Image panelImage;
    [SerializeField] private TextMeshProUGUI buttonCivilizationText;
    [SerializeField] private Button nextCivilizationButton;
    public void ShowCivilizationCompletePanel(CivilizationType type)
    {
        foreach (CompletePanelInfo info in completePanels) 
            {
                if(info.Type==type)
                {
                panelImage.sprite = info.CivilizatioPanelSprite;
                buttonCivilizationText.text = info.NextCivilizationName;
                }
            }
        if (type == CivilizationType.Mongolia)
            ResetGame();
    }
    void ResetGame()
    {
        nextCivilizationButton.onClick.RemoveAllListeners();
        nextCivilizationButton.onClick.AddListener(() =>
        {
            PlayerPrefs.DeleteAll();
            SceneManager.LoadScene(0);
        });
    }
}
[System.Serializable]
public class CompletePanelInfo
{
    public CivilizationType Type;
    public Sprite CivilizatioPanelSprite;
    public string NextCivilizationName;
}