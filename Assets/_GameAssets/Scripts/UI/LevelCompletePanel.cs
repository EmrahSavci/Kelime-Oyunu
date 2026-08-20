using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Coin Setting")]
    [SerializeField] private TextMeshProUGUI rewardCoinText;
    [SerializeField] private GameObject coinIcon;

    [Tooltip("Coinlerin ilk spawn olacağı alan")]
    [SerializeField] private RectTransform coinMovePos;

    [Tooltip("Coinlerin hedef olarak gideceği üstteki coin/altın alanı")]
    [SerializeField] private RectTransform coinTargetPos;

    [Tooltip("Spawnlanan coinlerin parent objesi.")]
    [SerializeField] private RectTransform coinSpawnParent;

    [Header("Animation Setting")]
    [SerializeField] private int coinSpawnCount = 10;
    [SerializeField] private float spreadRadius = 90f;
    [SerializeField] private float spreadDuration = 0.35f;
    [SerializeField] private float moveDuration = 0.55f;
    [SerializeField] private float coinDelay = 0.05f;
    [SerializeField] private float targetScale = 0.25f;

    [Header("Secret Word")]
    
    [SerializeField] private TextMeshProUGUI secretWordText;
    [SerializeField] private TextMeshProUGUI secretWordDescriptionText;
    [SerializeField] private Image secretWordPicture;
    private int rewardCoinValue;
    private GameObject[] spawnedCoins;
    private void Start()
    {
        
    }
    public void Init(int rewardCoin,string secretWord,string secretWordDesc,Sprite secretWordSprite)
    {
        gameObject.SetActive(true);
        rewardCoinValue = rewardCoin;

        if (rewardCoinText != null)
        {
            rewardCoinText.text = "+" + rewardCoin.ToString() + " ALTIN";
        }

        secretWordText.text = secretWord;
        secretWordDescriptionText.text= secretWordDesc;
        secretWordPicture.sprite = secretWordSprite;

        SoundManager.Instance.PlayLevelComplete();
        StartCoroutine(MoveCoinToTargetRoutine());
    }

    private IEnumerator MoveCoinToTargetRoutine()
    {
        yield return new WaitForSeconds(0.35f);

        SpawnCoins();

        yield return new WaitForSeconds(spreadDuration + 0.15f);

        for (int i = 0; i < spawnedCoins.Length; i++)
        {
            if (spawnedCoins[i] == null)
                continue;

            MoveSingleCoinToTarget(spawnedCoins[i], i);

            yield return new WaitForSeconds(coinDelay);
        }

        yield return new WaitForSeconds(moveDuration + 0.1f);

        AddRewardCoinToTopBar();
    }

    private void SpawnCoins()
    {
        spawnedCoins = new GameObject[coinSpawnCount];

        for (int i = 0; i < coinSpawnCount; i++)
        {
            GameObject coin = Instantiate(coinIcon, coinSpawnParent);
            RectTransform coinRect = coin.GetComponent<RectTransform>();

            coin.SetActive(true);

            Vector2 spawnLocalPosition = WorldToLocalPosition(
                coinSpawnParent,
                coinMovePos.position
            );

            coinRect.anchoredPosition = spawnLocalPosition;
            coinRect.localScale = Vector3.zero;

            spawnedCoins[i] = coin;

            float angle = i * Mathf.PI * 2f / coinSpawnCount;
            Vector2 spreadDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 spreadPosition = spawnLocalPosition + spreadDirection * Random.Range(spreadRadius * 0.5f, spreadRadius);

            LeanTween.scale(coinRect, Vector3.one, 0.5f)
                .setEase(LeanTweenType.easeOutBack);

            LeanTween.move(coinRect, spreadPosition, spreadDuration)
                .setEase(LeanTweenType.easeOutBack);
        }
    }

    private void MoveSingleCoinToTarget(GameObject coin, int index)
    {
        RectTransform coinRect = coin.GetComponent<RectTransform>();

        Vector2 targetLocalPosition = WorldToLocalPosition(
            coinSpawnParent,
            coinTargetPos.position
        );

        LeanTween.move(coinRect, targetLocalPosition, moveDuration)
            .setEase(LeanTweenType.easeInBack)
            .setOnComplete(() =>
            {
                coin.SetActive(false);
                Destroy(coin, 0.1f);

                PlayTargetPunchAnimation();
            });

        LeanTween.scale(coinRect, Vector3.one * targetScale, moveDuration)
            .setEase(LeanTweenType.easeInQuad);

        //LeanTween.rotateAround(coin, Vector3.forward, 360f, moveDuration);
    }

    private void AddRewardCoinToTopBar()
    {

        CoinManager.Instance.AddGold(rewardCoinValue);
        
    }

    private void PlayTargetPunchAnimation()
    {
        if (coinTargetPos == null)
            return;

        LeanTween.cancel(coinTargetPos.gameObject);

        coinTargetPos.localScale = Vector3.one;

        LeanTween.scale(coinTargetPos, Vector3.one * 1.15f, 0.08f)
            .setEase(LeanTweenType.easeOutBack)
            .setOnComplete(() =>
            {
                LeanTween.scale(coinTargetPos, Vector3.one, 0.08f)
                    .setEase(LeanTweenType.easeInBack);
            });
    }

    private Vector2 WorldToLocalPosition(RectTransform parent, Vector3 worldPosition)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent,
            RectTransformUtility.WorldToScreenPoint(null, worldPosition),
            null,
            out Vector2 localPoint
        );

        return localPoint;
    }
}