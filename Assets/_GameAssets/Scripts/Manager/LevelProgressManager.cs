using UnityEngine;

public class LevelProgressManager : MonoBehaviour
{
    public static LevelProgressManager Instance { get; private set; }

    private const string CompletedLevelKey = "COMPLETED_LEVEL";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int GetCompletedLevel()
    {
        return PlayerPrefs.GetInt(CompletedLevelKey, 0);
    }

    public void CompleteLevel(int levelNumber)
    {
        int completedLevel = GetCompletedLevel();

        if (levelNumber > completedLevel)
        {
            PlayerPrefs.SetInt(CompletedLevelKey, levelNumber);
            PlayerPrefs.Save();
        }
    }

    public bool IsLevelUnlocked(int levelNumber)
    {
        return levelNumber <= GetCompletedLevel() + 1;
    }
}