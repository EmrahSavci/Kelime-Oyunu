using UnityEngine;

public static class SaveData
{
    [Header("Level save key")]
    public static string civilizationNameKey = "CivilizationName";
    public static string civilization = "Civilization";


    [Header("Sound Keys")]
    public static string musicKey = "Music";
    public static string soundKey = "Sound";
    public static string vibration = "Vibration";


    [Header("Daily Reward Keys")]
    public static string ClaimedCountKey = "DailyReward_ClaimedCount";
    public static string LastClaimDateKey = "DailyReward_LastClaimDate";
}
