
using UnityEngine;
using System.Collections.Generic;
public class LevelProgressManager : MonoBehaviour
{
    public static LevelProgressManager Instance { get; private set; }

    public List<Civilizition> civilizitions;
    

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SetCivilationsLevels();
    }

    public int GetCompletedLevel(string key)
    {
        return PlayerPrefs.GetInt(key,0);
    }
    public int GetCivilizationIndex()
    {
        return PlayerPrefs.GetInt(SaveData.civilization,1 );
    }
    public string GetCivilizationName(string key)
    {
        return PlayerPrefs.GetString(SaveData.civilizationNameKey, key);
    }
    public void CompleteLevel(int levelNumber,string civilationName)
    {
        int completedLevel = GetCompletedLevel(civilationName);
        int completedCivilization = GetCivilizationIndex();
        string civilizationName = GetCivilizationName(civilationName);
        PlayerPrefs.SetString(SaveData.civilizationNameKey, civilizationName);//son girilen medeniyet ismini kaydetmek için
        if (levelNumber >= completedLevel)
        {
            PlayerPrefs.SetInt(civilationName, (levelNumber+1));
            if (levelNumber >= 0 && completedCivilization < PlayerPrefs.GetInt(civilationName, 1))
            {
                PlayerPrefs.SetInt(SaveData.civilization, (completedCivilization + 1));
               
            }
               

            PlayerPrefs.Save();
        }
        SetCivilationsLevels();
    }
   public void SetCivilationsLevels()
    {
        for (int i = 0; i < civilizitions.Count; i++)
        {
            if(PlayerPrefs.GetInt(civilizitions[i].civilizationType.ToString(), 0) >= 1 || civilizitions[i].civilizationType==CivilizationType.Egypt)
            {
                civilizitions[i].SetCivilizationInfo(PlayerPrefs.GetInt(civilizitions[i].civilizationType.ToString(), 1), true);
            }
            else
            {
                civilizitions[i].SetCivilizationInfo(PlayerPrefs.GetInt(civilizitions[i].civilizationType.ToString(), 1), false);
            }
        }
    }
    
}