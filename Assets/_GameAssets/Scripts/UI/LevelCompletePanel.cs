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
   
    
    

    private void Start()
    {
        
    }
    public void Init(string title, int rewardCoin,string secretWord,string secretWordLittleDesc,string secretWordDesc,Sprite secretWordSprite)
    {
        gameObject.SetActive(true);

       
        continueButton.interactable = false;
        
        titleText.text = title;
        secretWordText.text = secretWordLittleDesc;
        secretWordDescriptionText.text= secretWordDesc;
       
        secretWordPicture.sprite = secretWordSprite;

        //Secret Word Box Spawn
        foreach (Transform child in secretWordBoxParent)
        {
            Destroy(child.gameObject);
        }
        for (int i = 0; i < secretWord.Length; i++)
        {
            GameObject box = Instantiate(secretWordBoxPrefab, secretWordBoxParent);
            box.GetComponentInChildren<TextMeshProUGUI>().text = secretWord[i].ToString();
        }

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