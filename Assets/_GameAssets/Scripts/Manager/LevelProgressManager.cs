using UnityEngine;
using System.Collections.Generic;

public class LevelProgressManager : MonoBehaviour
{
    public static LevelProgressManager Instance { get; private set; }

    public List<Civilizition> civilizitions;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetCivilationsLevels();
    }

    /// <summary>
    /// Medeniyette oyuncunun ulaşabildiği level.
    ///
    /// Örnek:
    /// Egypt = 1  -> Level 1 açık
    /// Egypt = 5  -> Level 5'e kadar gelmiş
    /// Egypt = 11 -> 10 level tamamlanmış
    /// </summary>
    public int GetCompletedLevel(string civilizationName)
    {
        if (civilizationName == CivilizationType.Egypt.ToString())
        {
            return PlayerPrefs.GetInt(civilizationName, 1);
        }

        return PlayerPrefs.GetInt(civilizationName, 0);
    }

    public int GetCivilizationIndex()
    {
        return PlayerPrefs.GetInt(
            SaveData.civilization,
            0
        );
    }

    public string GetCivilizationName(string defaultName)
    {
        return PlayerPrefs.GetString(
            SaveData.civilizationNameKey,
            defaultName
        );
    }

    /// <summary>
    /// Mevcut level tamamlandığında çağrılır.
    /// </summary>
    public void CompleteLevel(
        int levelNumber,
        string civilizationName
    )
    {
        int savedLevel = GetCompletedLevel(civilizationName);

        // LevelNumber 1 ise artık level 2 açılmalı.
        int nextLevel = levelNumber + 1;

        if (nextLevel > savedLevel)
        {
            PlayerPrefs.SetInt(
                civilizationName,
                nextLevel
            );
        }

        // Son oynanan medeniyeti kaydet.
        PlayerPrefs.SetString(
            SaveData.civilizationNameKey,
            civilizationName
        );

        PlayerPrefs.Save();

        SetCivilationsLevels();
    }

    /// <summary>
    /// Bir medeniyet tamamen tamamlandığında
    /// sonraki medeniyeti açar.
    /// </summary>
    public void NextCivilization(
        int nextCivilizationIndex,
        string nextCivilizationName
    )
    {
        // Yeni medeniyetin Level 1'ini aç.
        if (PlayerPrefs.GetInt(nextCivilizationName, 0) < 1)
        {
            PlayerPrefs.SetInt(
                nextCivilizationName,
                1
            );
        }

        // Aktif medeniyet index'i.
        PlayerPrefs.SetInt(
            SaveData.civilization,
            nextCivilizationIndex
        );

        // Aktif medeniyet adı.
        PlayerPrefs.SetString(
            SaveData.civilizationNameKey,
            nextCivilizationName
        );

        PlayerPrefs.Save();

        SetCivilationsLevels();

        Debug.Log(
            "Yeni medeniyet açıldı: " +
            nextCivilizationName +
            " Index: " +
            nextCivilizationIndex
        );
    }

    public void SetCivilationsLevels()
    {
        if (civilizitions == null)
            return;

        for (int i = 0; i < civilizitions.Count; i++)
        {
            Civilizition civilization = civilizitions[i];

            string key =
                civilization.civilizationType.ToString();

            int savedLevel;

            // Egypt her zaman başlangıçta açık.
            if (civilization.civilizationType ==
                CivilizationType.Egypt)
            {
                savedLevel =
                    PlayerPrefs.GetInt(key, 1);
            }
            else
            {
                savedLevel =
                    PlayerPrefs.GetInt(key, 0);
            }

            bool isUnlocked =
                civilization.civilizationType ==
                CivilizationType.Egypt ||
                savedLevel >= 1;

            int displayLevel =
                savedLevel <= 0
                ? 1
                : savedLevel;

            civilization.SetCivilizationInfo(
                displayLevel,
                isUnlocked
            );
        }
    }
}