using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CivilizationType civilizationType;
    public CivilizationLevelSelect levelSelect;
    private void OnEnable()
    {
        OpenCurrentCivilizationLevelSelectPanel();
    }
    public void OpenCurrentCivilizationLevelSelectPanel()
    {
       
        string civilizationName = PlayerPrefs.GetString(SaveData.civilizationNameKey, "Egypt");
        int level = PlayerPrefs.GetInt(civilizationName, 1);
        int civilizationIndex = PlayerPrefs.GetInt(SaveData.civilizationNameKey, 0);

        levelSelect.GetCivilizationData(civilizationName, level, civilizationIndex);
        BannerAdManager.Instance.HideBanner();

    }
}
