using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestReward : MonoBehaviour
{
    [SerializeField] private Image rewardImage;
    [SerializeField] private TextMeshProUGUI rewardName;
    [SerializeField] private TextMeshProUGUI rewardCount;
    void Start()
    {
        transform.localScale = Vector3.zero;
    }
    public void Init(Sprite rewardSprite, string rewardNameText, int rewardCountValue)
    {
        rewardImage.sprite = rewardSprite;
        rewardName.text = rewardNameText;
        rewardCount.text = "+" + rewardCountValue.ToString();
        LeanTween.scale(gameObject, Vector3.one, 0.5f).setEase(LeanTweenType.easeOutBack);
    }

}
