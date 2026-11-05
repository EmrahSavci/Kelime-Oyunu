using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Coin Setting")]
    [SerializeField] private TextMeshProUGUI rewardCoinText;

    [SerializeField]
    private RectTransform coinAnimationStartPos;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button rewardButton;
    [Header("Secret Word")]
    
    [SerializeField] private TextMeshProUGUI secretWordText;
    [SerializeField] private TextMeshProUGUI secretWordLittleDescriptionText;
    [SerializeField] private TextMeshProUGUI secretWordDescriptionText;
    [SerializeField] private Image secretWordPicture;

    [Header("Treasure Discovery")]
    [SerializeField] private GameObject treasureDiscoveryPanel;
    [SerializeField] private TextMeshProUGUI treasureDiscoveryText;
    [SerializeField] private Image treasureDiscoveryImage;
    [SerializeField] private Button treasureDiscoveryButton;
    [SerializeField] private TextMeshProUGUI sembolCountText;
    [SerializeField]  private RectTransform sembolAnimationStartPos;
    [SerializeField] private int sembolCount;
    [SerializeField] private Discovery discovery;
    

    private void Start()
    {
        
    }
    public void Init(int rewardCoin,string secretWord,string secretWordLittleDesc,string secretWordDesc,Sprite secretWordSprite,Sprite treasureDiscoverySprite,string _treasureDiscoveryText)
    {
        gameObject.SetActive(true);

        treasureDiscoveryButton.interactable = false;
        continueButton.interactable = false;
        rewardButton.interactable = false;
        if (rewardCoinText != null)
        {
            rewardCoinText.text = "x" + rewardCoin.ToString();
        }

        secretWordText.text = secretWord;
        secretWordDescriptionText.text= secretWordDesc;
        secretWordLittleDescriptionText.text = secretWordLittleDesc;
        secretWordPicture.sprite = secretWordSprite;

        treasureDiscoveryImage.sprite = treasureDiscoverySprite;
        treasureDiscoveryText.text = _treasureDiscoveryText;

        SoundManager.Instance.PlayLevelComplete();
        CoinEarnAnimation.Instance.Play(
            rewardCoin,
            coinAnimationStartPos,
            ButtonActive
        );

       
        sembolCountText.text = SymbolManager.Instance.sembol.ToString();
        SymbolEarnAnimation.Instance.Play(
            sembolCount,
            sembolAnimationStartPos
            
        );
        treasureDiscoveryButton.onClick.RemoveAllListeners();
        treasureDiscoveryButton.onClick.AddListener(() =>
        {
            // UIManager.Instance.Transition(OpenDiscoveryPanel);
            OpenDiscoveryPanel();
        });
    }
    void ButtonActive()
    {
        treasureDiscoveryButton.interactable = true;
        continueButton.interactable = true;
        rewardButton.interactable = true;
    }
    void OpenDiscoveryPanel()
    {
        discovery.gameObject.SetActive(true);
        discovery.Init(GameManager.Instance.currentCivilizationType);
    }
}