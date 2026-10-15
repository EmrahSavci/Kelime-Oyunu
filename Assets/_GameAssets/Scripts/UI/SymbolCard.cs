using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SymbolCard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI symbolNameText;
    [SerializeField] Image symbolImage;
    [SerializeField] Image iconImage;
    [SerializeField] Sprite completeIcon;
    [SerializeField] Sprite lockIcon;

    public void SetSymbolData(SymbolCardInfo symbolData, bool isUnlocked)
    {
        symbolNameText.text = symbolData.symbolName;
        symbolImage.sprite = symbolData.symbolSprite;
        iconImage.sprite = isUnlocked ? completeIcon : lockIcon;
    }
}
