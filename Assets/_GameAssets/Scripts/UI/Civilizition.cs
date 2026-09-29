using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Civilizition : MonoBehaviour
{
    public CivilizationType civilizationType;
    [Header("Referances")]
    
    [SerializeField] private Sprite openCivilization;
    [SerializeField] private Sprite closeCivilization;
    [SerializeField] private TextMeshProUGUI civilizationNameText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private GameObject completedIcon;
    [SerializeField] private Button button;
    [Header("Civilization Info")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private string civilizationName;
    public int civilizationIndex=10;
    public int civilizationLevel=0;
    void Start()
    {
        civilizationNameText.text = civilizationName.ToString();
        button.onClick.AddListener(OnCivilizationClicked);
    }

    public void SetCivilizationInfo(
    int level,
    bool isUnlocked
)
    {
        civilizationIndex =
            (int)civilizationType;

        bool isCompleted =
            level > 10;

        // Level hiçbir zaman UI'da 10'u geçmesin.
        civilizationLevel =
            Mathf.Clamp(
                level,
                1,
                10
            );

        if (isCompleted)
        {
            levelText.text =
                "Tamamlandı";
        }
        else
        {
            levelText.text =
                "Seviye " +
                civilizationLevel;
        }

        lockIcon.SetActive(
            !isUnlocked
        );

        completedIcon.SetActive(
            isCompleted
        );

        button.interactable =
            isUnlocked;
    }
    public void OnCivilizationClicked()
    {
        if (lockIcon.activeSelf)
        {
            Debug.Log("This civilization is locked.");
            return;
        }
        // GameManager.Instance.StartLevel(civilizationIndex,civilizationLevel-1);
        CivilizationLevelSelect.Instance.GetCivilizationData(civilizationName, civilizationLevel, civilizationIndex);
        CivilizationLevelSelect.Instance.OpenPanel();
    }
}
