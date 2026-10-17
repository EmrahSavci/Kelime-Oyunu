using TMPro;
using UnityEngine;

public class SymbolData : MonoBehaviour
{
    [SerializeField] private CivilizationType civilizationType;
    [SerializeField] private string CivilizationName;
    [SerializeField] private TextMeshProUGUI symbolNameText;
    [SerializeField] private TextMeshProUGUI totalSymbolCounText;
    [SerializeField] private SymbolCard[] symbolCards;
    public SymbolCardInfo[] symbolCardInfos;
    public  string CivilizationSymbolsKey;
   [SerializeField] private SymbolPanel symbolPanel;
    int totalSymbolCount = 0;
    public void SetSymbolData(SymbolCardInfo[] symbolCardInfos)
    {
       
        for (int i = 0; i < symbolCards.Length; i++)
        {
            if (PlayerPrefs.GetInt(CivilizationSymbolsKey, 0)>i)
            {
                symbolCards[i].SetSymbolData(symbolCardInfos[i], true);
            }
            else
            {
                symbolCards[i].SetSymbolData(symbolCardInfos[i], false);
            }
        }
       
    }
    private void OnEnable()
    {
        CivilizationSymbolsKey = "CivilizationSymbols_" + civilizationType.ToString();
         totalSymbolCount = PlayerPrefs.GetInt(CivilizationSymbolsKey, 0);
        totalSymbolCounText.text = totalSymbolCount + "/" + symbolCards.Length;
        symbolNameText.text = CivilizationName;
        symbolPanel.SetTotalEarnSymbolCount(totalSymbolCount);
        SetSymbolData(symbolCardInfos);
        
        
    }
}
[System.Serializable]
public class SymbolCardInfo
{
    
    public string symbolName;
    public Sprite symbolSprite;
    public bool isUnlocked;
}