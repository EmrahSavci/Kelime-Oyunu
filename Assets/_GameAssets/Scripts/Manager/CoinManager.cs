using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    private const string GoldKey = "GOLD";
    private int gold;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        gold = PlayerPrefs.GetInt(GoldKey, 0);
    }

    public int GetGold()
    {
        return gold;
    }

    public void AddGold(int amount)
    {
        gold += amount;
        Save();
    }

    public bool SpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        Save();
        return true;
    }

    public void RefreshGoldUI(TMP_Text goldText)
    {
        if (goldText != null)
            goldText.text = gold.ToString();
    }

    private void Save()
    {
        PlayerPrefs.SetInt(GoldKey, gold);
        PlayerPrefs.Save();
    }
}