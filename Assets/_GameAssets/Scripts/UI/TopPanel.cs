using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TopPanel : MonoBehaviour
{
    public static TopPanel Instance;

    public GameObject civilizationInfoArea;
    public TextMeshProUGUI civilizationInfoText;
    public TextMeshProUGUI gameInLevelText;
    public TextMeshProUGUI gameInCivilizationName;

    public GameObject coinArea;
    public GameObject settingButton;
    public Action<bool, string> OnInfoPanel;
    public Action<bool> OnGameInInfoPanel;
    private void OnEnable()
    {
        OnInfoPanel += ShowCivilizationArea;
        OnGameInInfoPanel += ShowGameInInfo;
    }
    private void OnDisable()
    {
        OnInfoPanel -= ShowCivilizationArea;
        OnGameInInfoPanel += ShowGameInInfo;
    }
    private void Awake()
    {
        Instance = this;
    }
    public void ShowCivilizationArea(bool enable,string infoText)
    {
        civilizationInfoArea.SetActive(false);
       // civilizationInfoText.gameObject.SetActive(enable);
       // civilizationInfoText.text = infoText;
        gameInCivilizationName.gameObject.SetActive(false);
        gameInLevelText.gameObject.SetActive(false);
    }
    public void ShowGameInInfo(bool enable)
    {
        civilizationInfoArea.SetActive(enable);


        civilizationInfoText.gameObject.SetActive(!enable);
        gameInCivilizationName.gameObject.SetActive(enable);
        gameInLevelText.gameObject.SetActive(enable);
    }
    public void ShowCoinArea()
    {
        civilizationInfoArea.SetActive(false);
        settingButton.SetActive(false);
        coinArea.SetActive(true);
    }
    public void ShowAllArea()
    {
        civilizationInfoArea.SetActive(true);
        settingButton.SetActive(true);
        coinArea.SetActive(true);
    }
}
