using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class CivilizationLevelSelect : MonoBehaviour, IPanel
{
    public static CivilizationLevelSelect Instance;

    [SerializeField] private TopPanel topPanel;
    [SerializeField] private CanvasGroup myCanvasGroup;
    [SerializeField] private Button levelStartButton;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI civilizationNameText;
    [SerializeField] private Image menuBackground;
    [SerializeField] private Sprite[] menuBgSprites;
    [Space(10)]
    [Header("Data Info")]
    [SerializeField] private string civilizationName;
    [SerializeField] private int levelIndex = 0;
    [SerializeField] private int civilizationLevel = 0;

    bool isClicableStartButton = true;

    public void ShowTopArea()
    {
        //topPanel.OnInfoPanel?.Invoke(true, civilizationName);
        topPanel.ShowCivilizationArea(true, civilizationName);
    }

    private void Awake()
    {
        Instance = this;
        int index = PlayerPrefs.GetInt(SaveData.civilization, 0);

        civilizationName = PlayerPrefs.GetString(SaveData.civilizationNameKey, "Egypt");
        civilizationNameText.text = civilizationName;
        menuBackground.sprite = menuBgSprites[index];
    }
    void Start()
    {
        levelStartButton.onClick.RemoveAllListeners();
        levelStartButton.onClick.AddListener(LoadLevel);
    }
    public void GetCivilizationData(
    string _civilizationName,
    int currentLevel,
    int civilizationIndex
)
    {
        menuBackground.sprite = menuBgSprites[civilizationIndex];
        civilizationName =
            _civilizationName;

        levelIndex =
            Mathf.Clamp(
                currentLevel,
                1,
                10
            );

        civilizationLevel =
            civilizationIndex;

        levelText.text =
            "Seviye " +
            levelIndex;

        civilizationNameText.text = civilizationName;

        isClicableStartButton = true;

        ShowTopArea();
        OpenPanel();
        myCanvasGroup.blocksRaycasts =
            true;
    }
    public void OpenPanel()
    {
        LeanTween.value(0, 1, 0.3f).setOnUpdate((float value) => myCanvasGroup.alpha = value);
        myCanvasGroup.blocksRaycasts = true;
    }
    void LoadLevel()
    {
        if (isClicableStartButton == false)
            return;

        isClicableStartButton = false;
        UIManager.Instance.Transition(OpenQestionPanel);
    }
    void OpenQestionPanel()
    {
        GameManager.Instance.StartLevel(civilizationLevel, levelIndex - 1);
    }

}
