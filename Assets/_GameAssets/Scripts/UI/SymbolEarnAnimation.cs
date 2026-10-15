using System;
using System.Collections;
using UnityEngine;

public class SymbolEarnAnimation : MonoBehaviour
{
    public static SymbolEarnAnimation Instance { get; private set; }

    [Header("Symbol")]
    [SerializeField] private GameObject symbolIcon;

    [Tooltip("Symbolerin hedef olarak gideceği üstteki symbol/altın alanı")]
    [SerializeField] private RectTransform symbolTargetPos;

    [Tooltip("Spawnlanan symbolerın parent objesi")]
    [SerializeField] private RectTransform symbolSpawnParent;

    [Header("Animation Setting")]
    [SerializeField] private int symbolSpawnCount = 10;
    [SerializeField] private float spreadRadius = 90f;
    [SerializeField] private float spreadDuration = 0.35f;
    [SerializeField] private float moveDuration = 0.55f;
    [SerializeField] private float symbolDelay = 0.05f;
    [SerializeField] private float targetScale = 0.25f;

    private Action animationComplete;
    private bool isPlaying;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    /// <summary>
    /// Coin kazanma işlemini başlatır.
    /// </summary>
    public void Play(
        int rewardAmount,
        RectTransform startPosition,
        Action onComplete = null)
    {
        if (isPlaying)
            return;

        StartCoroutine(
            SymbolAnimationRoutine(
                rewardAmount,
                startPosition,
                onComplete
            )
        );
    }

    private IEnumerator SymbolAnimationRoutine(
        int rewardAmount,
        RectTransform startPosition,
        Action onComplete)
    {
        isPlaying = true;

        yield return new WaitForSeconds(0.35f);

        GameObject[] spawnedSymbols = SpawnSymbols(startPosition);

        yield return new WaitForSeconds(spreadDuration + 0.15f);

        for (int i = 0; i < spawnedSymbols.Length; i++)
        {
            if (spawnedSymbols[i] == null)
                continue;

            MoveSingleSymbolToTarget(spawnedSymbols[i]);

            yield return new WaitForSeconds(symbolDelay);
        }

        yield return new WaitForSeconds(moveDuration + 0.1f);

        // Gerçek symbol miktarını ekle
        SymbolManager.Instance.AddSymbol(rewardAmount);

        isPlaying = false;

        onComplete?.Invoke();
    }

    private GameObject[] SpawnSymbols(RectTransform startPosition)
    {
        GameObject[] spawnedSymbols =
            new GameObject[symbolSpawnCount];

        // startPosition world konumunu doğrudan
        // symbolSpawnParent'ın local konumuna çeviriyoruz.
        Vector3 spawnLocalPosition =
            symbolSpawnParent.InverseTransformPoint(
                startPosition.position
            );

        for (int i = 0; i < symbolSpawnCount; i++)
        {
            GameObject symbol =
                Instantiate(
                    symbolIcon,
                    symbolSpawnParent,
                    false
                );

            RectTransform symbolRect =
                symbol.GetComponent<RectTransform>();

            symbol.SetActive(true);

            // Symbol tam olarak satın alınan ürünün
            // gönderdiğimiz startPosition noktasında oluşur.
            symbolRect.localPosition =
                spawnLocalPosition;

            symbolRect.localScale =
                Vector3.zero;

            spawnedSymbols[i] = symbol;

            float angle =
                i * Mathf.PI * 2f /
                symbolSpawnCount;

            Vector2 spreadDirection =
                new Vector2(
                    Mathf.Cos(angle),
                    Mathf.Sin(angle)
                );

            float randomRadius =
                UnityEngine.Random.Range(
                    spreadRadius * 0.5f,
                    spreadRadius
                );

            Vector3 spreadPosition =
                spawnLocalPosition +
                new Vector3(
                    spreadDirection.x * randomRadius,
                    spreadDirection.y * randomRadius,
                    0
                );

            LeanTween.scale(
                    symbolRect,
                    Vector3.one,
                    0.5f
                )
                .setEase(
                    LeanTweenType.easeOutBack
                );

            LeanTween.moveLocal(
                    symbol,
                    spreadPosition,
                    spreadDuration
                )
                .setEase(
                    LeanTweenType.easeOutBack
                );
        }

        return spawnedSymbols;
    }
    private void MoveSingleSymbolToTarget(
        GameObject symbol)
    {
        RectTransform symbolRect =
            symbol.GetComponent<RectTransform>();

        Vector2 targetLocalPosition =
            RectToLocalPosition(
                symbolTargetPos,
                symbolSpawnParent
            );

        LeanTween.move(
                symbolRect,
                targetLocalPosition,
                moveDuration
            )
            .setEase(
                LeanTweenType.easeInBack
            )
            .setOnComplete(() =>
            {
                PlayTargetPunchAnimation();

                Destroy(symbol);
            });

        LeanTween.scale(
                symbolRect,
                Vector3.one,
                moveDuration
            )
            .setEase(
                LeanTweenType.easeInQuad
            );
    }

    private void PlayTargetPunchAnimation()
    {
        if (symbolTargetPos == null)
            return;

        LeanTween.cancel(
            symbolTargetPos.gameObject
        );

        symbolTargetPos.localScale =
            Vector3.one;

        LeanTween.scale(
                symbolTargetPos,
                Vector3.one * 1.15f,
                0.08f
            )
            .setEase(
                LeanTweenType.easeOutBack
            )
            .setOnComplete(() =>
            {
                LeanTween.scale(
                        symbolTargetPos,
                        Vector3.one,
                        0.08f
                    )
                    .setEase(
                        LeanTweenType.easeInBack
                    );
            });
    }

    private Vector2 RectToLocalPosition(
        RectTransform source,
        RectTransform parent)
    {
        Canvas sourceCanvas =
            source.GetComponentInParent<Canvas>();

        Canvas targetCanvas =
            parent.GetComponentInParent<Canvas>();

        Camera sourceCamera = null;
        Camera targetCamera = null;

        if (sourceCanvas != null &&
            sourceCanvas.renderMode !=
            RenderMode.ScreenSpaceOverlay)
        {
            sourceCamera =
                sourceCanvas.worldCamera;
        }

        if (targetCanvas != null &&
            targetCanvas.renderMode !=
            RenderMode.ScreenSpaceOverlay)
        {
            targetCamera =
                targetCanvas.worldCamera;
        }

        Vector2 screenPoint =
            RectTransformUtility.WorldToScreenPoint(
                sourceCamera,
                source.position
            );

        RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                parent,
                screenPoint,
                targetCamera,
                out Vector2 localPoint
            );

        return localPoint;
    }
}
