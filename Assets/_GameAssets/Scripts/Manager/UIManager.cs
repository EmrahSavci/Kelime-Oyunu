using UnityEngine;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CivilizationType civilizationType;
    public void OpenCurrentCivilizationLevelSelectPanel()
    {
       
        string civilizationName = PlayerPrefs.GetString("CivilizationName", "Egypt");
        int level = PlayerPrefs.GetInt(civilizationName, 1);
        CivilizationLevelSelect.Instance.GetCivilizationData(civilizationName, level, PlayerPrefs.GetInt("Civilization", 0));
        

    }
}
