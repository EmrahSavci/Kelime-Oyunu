using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Coin Setting")]
    [SerializeField] private TextMeshProUGUI rewardCoinText;
    [SerializeField] private TextMeshProUGUI titleText;
    
    public RectTransform coinAnimationStartPos;
    [SerializeField] private Button continueButton;
    
    [Header("Secret Word")]
    
    [SerializeField] private TextMeshProUGUI secretWordText;
   
    [SerializeField] private TextMeshProUGUI secretWordDescriptionText;
    [SerializeField] private Image secretWordPicture;
    [SerializeField] private Transform secretWordBoxParent;
    [SerializeField] private GameObject secretWordBoxPrefab;
   
    
    

    internal SecretWordFlight PrepareSecretWord(string secretWord, TMP_Text[] sources)
    {
        foreach (Transform child in secretWordBoxParent)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        var targets = new TextMeshProUGUI[secretWord.Length];
        for (int i = 0; i < secretWord.Length; i++)
        {
            var box = Instantiate(secretWordBoxPrefab, secretWordBoxParent);
            targets[i] = box.GetComponentInChildren<TextMeshProUGUI>(true);
            targets[i].text = secretWord[i].ToString();
        }
        return new SecretWordFlight((RectTransform)transform, (RectTransform)secretWordBoxParent, sources, targets);
    }

    public void Init(string title, int rewardCoin, string secretWordLittleDesc, string secretWordDesc, Sprite secretWordSprite)
    {
        gameObject.SetActive(true);

       
        continueButton.interactable = false;
        
        titleText.text = title;
        secretWordText.text = secretWordLittleDesc;
        secretWordDescriptionText.text= secretWordDesc;
       
        secretWordPicture.sprite = secretWordSprite;

        SoundManager.Instance.PlayLevelComplete();
        CoinEarnAnimation.Instance.Play(
            rewardCoin,
            coinAnimationStartPos,
            ButtonActive
        );

       
       
        
    }
    void ButtonActive()
    {
        
        continueButton.interactable = true;
        
    }
    //void OpenDiscoveryPanel()
    //{
    //    discovery.gameObject.SetActive(true);
    //    discovery.Init(GameManager.Instance.currentCivilizationType);
    //}
}
