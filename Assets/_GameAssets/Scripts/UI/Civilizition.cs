using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Civilizition : MonoBehaviour
{
    public CivilizationType civilizationType;
    [Header("Referances")]

    [SerializeField] private LevelDataPool UnityLevelData;
    [SerializeField] private TextMeshProUGUI civilizationNameText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private GameObject completedIcon;
    [SerializeField] private Button button;
    [Header("Civilization Info")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private string civilizationName;
    [SerializeField] private Slider proggresSlider;
    public int civilizationIndex=10;
    public int civilizationLevel=0;
    public bool isCompleted = false;
    void Start()
    {
        //civilizationNameText.text = UnityLevelData.CivilizationName.ToString();
        button.onClick.AddListener(OnCivilizationClicked);
        proggresSlider.maxValue = UnityLevelData.datas.Count;
       
    }

    public void SetCivilizationInfo(
    int level,
    bool isUnlocked
)
    {
        civilizationIndex =
            (int)civilizationType;

        bool _isCompleted =
            level > UnityLevelData.datas.Count;

        // Level hiçbir zaman UI'da 10'u geçmesin.
        civilizationLevel =
            Mathf.Clamp(
                level,
                1,
                UnityLevelData.datas.Count
            );

        proggresSlider.maxValue = UnityLevelData.datas.Count;
        if (level<=1)
        {
            proggresSlider.value = level-1;
        }
        else
        {
            proggresSlider.value = level;
        }
        if (_isCompleted)
        {
            levelText.text =
                "Tamamlandı";
            isCompleted = true;
            proggresSlider.value = proggresSlider.maxValue; 
        }
        else
        {
            levelText.text = level + "/" + UnityLevelData.datas.Count + " Bölüm";
               
        }

        //lockIcon.SetActive(
        //    !isUnlocked
        //);

        

        button.interactable =
            isUnlocked;
    }
    public void OnCivilizationClicked()
    {
        if (lockIcon.activeSelf || isCompleted)
        {
            Debug.Log("This civilization is locked.");
            return;
        }
        // GameManager.Instance.StartLevel(civilizationIndex,civilizationLevel-1);
        CivilizationLevelSelect.Instance.GetCivilizationData(civilizationName, civilizationLevel, civilizationIndex);
        CivilizationLevelSelect.Instance.LoadLevel();
    }
}
