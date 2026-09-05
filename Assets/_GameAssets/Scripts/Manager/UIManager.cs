using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CivilizationType civilizationType;
    public void OpenCurrentCivilizationLevelSelectPanel()
    {
       
        string civilizationName = PlayerPrefs.GetString(SaveData.civilizationNameKey, "Egypt");
        int level = PlayerPrefs.GetInt(civilizationName, 1);
        int civilizationIndex = PlayerPrefs.GetInt(SaveData.civilizationNameKey, 0);

        CivilizationLevelSelect.Instance.GetCivilizationData(civilizationName, level, civilizationIndex);
        BannerAdManager.Instance.HideBanner();

    }
}
