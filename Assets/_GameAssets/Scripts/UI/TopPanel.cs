using System;
using TMPro;
using UnityEngine;

public class TopPanel : MonoBehaviour
{
    public static TopPanel Instance;

    public GameObject civilizationInfoArea;
    public TextMeshProUGUI civilizationInfoText;

    public Action<bool, string> OnInfoPanel;
    private void OnEnable()
    {
        OnInfoPanel += ShowCivilizationArea;
    }
    private void OnDisable()
    {
        OnInfoPanel -= ShowCivilizationArea;
    }
    private void Awake()
    {
        Instance = this;
    }
    public void ShowCivilizationArea(bool enable,string infoText)
    {
        civilizationInfoArea.SetActive(enable);
        civilizationInfoText.text = infoText;
    }
}
