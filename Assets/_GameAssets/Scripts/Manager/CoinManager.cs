using UnityEngine;
using TMPro;
using System;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private const string GoldKey = "GOLD";
    public int gold;
    [SerializeField] private TMP_Text goldText;

    public Action OnChangeCoin;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        gold = PlayerPrefs.GetInt(GoldKey, 1000);
        RefreshGoldUI();
    }

    public int GetGold()
    {
        return gold;
    }

    public void AddGold(int amount)
    {
        gold += amount;
        RefreshGoldUI();
        Save();

        
    }

    public bool SpendGold(int amount)
    {
        if (gold < amount)
            return false;

        gold -= amount;
        RefreshGoldUI();
        Save();
        return true;
    }

    public void RefreshGoldUI()
    {
        if (goldText != null)
            goldText.text = gold.ToString();

        OnChangeCoin?.Invoke();
    }

    private void Save()
    {
        PlayerPrefs.SetInt(GoldKey, gold);
        PlayerPrefs.Save();
    }
}