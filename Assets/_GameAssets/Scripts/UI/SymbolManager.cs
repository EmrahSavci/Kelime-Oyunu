using System;
using TMPro;
using UnityEngine;

public class SymbolManager : MonoBehaviour
{
    public static SymbolManager Instance;

    private const string SymbolKey = "SYMBOL";
    public int sembol;
    [SerializeField] private TMP_Text sembolText;

    public Action OnChangeSymbol;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sembol = PlayerPrefs.GetInt(SymbolKey, 0);
        RefreshGoldUI();
    }

    public int GetSymbol()
    {
        return sembol;
    }

    public void AddSymbol(int amount)
    {
        sembol += amount;
        RefreshGoldUI();
        Save();
        SoundManager.Instance.PlayGemSound();
    }

    public bool SpendSymbol(int amount)
    {
        if (sembol < amount)
            return false;

        sembol -= amount;
        RefreshGoldUI();
        Save();
        return true;
    }

    public void RefreshGoldUI()
    {
        if (sembolText != null)
            sembolText.text = sembol.ToString();

        OnChangeSymbol?.Invoke();
    }

    private void Save()
    {
        PlayerPrefs.SetInt(SymbolKey, sembol);
        PlayerPrefs.Save();
    }
}
