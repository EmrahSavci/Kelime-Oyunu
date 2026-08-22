using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Coin Setting")]
    [SerializeField] private TextMeshProUGUI rewardCoinText;

    [SerializeField]
    private RectTransform coinAnimationStartPos;

    [Header("Secret Word")]
    
    [SerializeField] private TextMeshProUGUI secretWordText;
    [SerializeField] private TextMeshProUGUI secretWordDescriptionText;
    [SerializeField] private Image secretWordPicture;
   
    private void Start()
    {
        
    }
    public void Init(int rewardCoin,string secretWord,string secretWordDesc,Sprite secretWordSprite)
    {
        gameObject.SetActive(true);
       

        if (rewardCoinText != null)
        {
            rewardCoinText.text = "x" + rewardCoin.ToString();
        }

        secretWordText.text = secretWord;
        secretWordDescriptionText.text= secretWordDesc;
        secretWordPicture.sprite = secretWordSprite;

        SoundManager.Instance.PlayLevelComplete();
        CoinEarnAnimation.Instance.Play(
            rewardCoin,
            coinAnimationStartPos
        );
    }
    
}