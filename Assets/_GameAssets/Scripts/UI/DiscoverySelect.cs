using System;
using TMPro;

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DiscoverySelect : MonoBehaviour
{
    [SerializeField] private CivilizationType civilizationType;
    [SerializeField] private string discoveryName;
    [SerializeField] private TextMeshProUGUI discoveryNameText;

    [Header("Close Area")]
    [SerializeField] private GameObject closeArea;
    [SerializeField] private string previousCivilizationName;
    [SerializeField] private TextMeshProUGUI previousCivilizationNameText;

    [Space(10)]
    [Header("Open Area")]
    [SerializeField] private GameObject openArea;
    [SerializeField] private Button discoveryButton;
    [SerializeField] private TextMeshProUGUI openAreaCountText;
    [SerializeField] private Image[] openSliderImage;
    [SerializeField] private Sprite fullBarImage;
    [SerializeField] private Sprite emptyBarImage;
    [SerializeField] private Discovery discovery;
    void Start()
    {
        discoveryNameText.text = discoveryName;
        previousCivilizationNameText.text = previousCivilizationName;
    }

    private void OnEnable()
    {
        int index = PlayerPrefs.GetInt("CivilizationBuilds_" + civilizationType.ToString(), 0);
        if (index > 0 || civilizationType==CivilizationType.Egypt)
        {
            OpenArea(index);
        }
        else
        {
            openArea.SetActive(false);
            closeArea.SetActive(true);
        }

        discoveryButton.onClick.RemoveAllListeners();
        discoveryButton.onClick.AddListener(() => UIManager.Instance.Transition(() =>
        {
            
            discovery.gameObject.SetActive(true);
            discovery.Init(civilizationType);

        }));
    }
    void OpenArea(int openCount)
    {
        openArea.SetActive(true);
        closeArea.SetActive(false);
        for (int i = 0; i < openCount; i++)
        {
            openSliderImage[i].sprite = fullBarImage;
        }
        openAreaCountText.text = "Keşfedilen alan:" + openCount + "/3";
        if (openCount >= openSliderImage.Length)
            discoveryButton.gameObject.SetActive(false);
    }
}
