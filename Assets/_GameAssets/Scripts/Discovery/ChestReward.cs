using System;
using TMPro;
using UnityEngine;

public class ChestReward : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image rewardImage;
    [SerializeField] private TextMeshProUGUI rewardName;
    [SerializeField] private TextMeshProUGUI rewardCountText;
    [SerializeField] private DiscoveryRewardType rewardType;
    [SerializeField] private int rewardCount;
    public void ResetReveal()
    {
        LeanTween.cancel(gameObject);
        transform.localScale = Vector3.zero;
    }

    public void Init(Sprite rewardSprite, string rewardNameText, int rewardCountValue, DiscoveryRewardType type)
    {
        ResetReveal();
        rewardImage.sprite = rewardSprite;
        rewardName.text = rewardNameText;
        rewardCountText.text = "+" + rewardCountValue;
        rewardType = type;
        rewardCount = rewardCountValue;
         // Örnek olarak sembol türü atandı, ihtiyaca göre değiştirilebilir
    }

    public void Reveal(float duration, Action onComplete)
    {
        LeanTween.scale(gameObject, Vector3.one, Mathf.Max(0.01f, duration))
            .setIgnoreTimeScale(true).setEase(LeanTweenType.easeInOutSine)
            .setOnComplete(() => onComplete?.Invoke());
    }
    public void CollectReward(Action onComplete)
    {
        if(rewardType == DiscoveryRewardType.Coin)
        {
            // Coin ödülünü topla
            Debug.Log("Coin ödülü toplandı!");
            CoinEarnAnimation.Instance.Play(rewardCount, rewardImage.rectTransform,onComplete); // Coin kazanma animasyonunu oynat
            // Ödül miktarını CoinManager'a ekle
        }
        else if (rewardType == DiscoveryRewardType.Symbol)
        {
            // Sembol ödülünü topla
            Debug.Log("Sembol ödülü toplandı!");
            onComplete?.Invoke(); // Sembol kazanma animasyonunu oynat
        }
    }
}
