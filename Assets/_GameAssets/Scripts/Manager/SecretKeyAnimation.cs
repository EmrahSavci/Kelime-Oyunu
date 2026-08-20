using TMPro;
using UnityEngine;

public class SecretKeyAnimation : MonoBehaviour
{
    public static SecretKeyAnimation Instance;

    [Header("Prefab")]
    [SerializeField] private GameObject letterBox;

    [Header("Parents")]
    [SerializeField] private RectTransform secretSlotParent;
    [SerializeField] private RectTransform letterBoxSpawnParent;

    [Header("Animation Settings")]
    [SerializeField] private float moveDuration = 0.75f;
    [SerializeField] private LeanTweenType moveEase = LeanTweenType.easeInOutQuad;
    [SerializeField] private float startScale = 1f;
    [SerializeField] private float endScale = 1.15f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Soru içindeki cevap kutusundan, üstteki gizli kelime kutusuna harf animasyonu gönderir.
    /// </summary>
    public void SpawnSecretLetterBox(string letter, RectTransform answerLetterSlot, int secretBoxIndex, System.Action onComplete)
    {
        if (letterBox == null || secretSlotParent == null || letterBoxSpawnParent == null || answerLetterSlot == null)
            return;

        if (secretBoxIndex < 0 || secretBoxIndex >= secretSlotParent.childCount)
            return;

        RectTransform targetSecretSlot = secretSlotParent.GetChild(secretBoxIndex).GetComponent<RectTransform>();

        GameObject spawnedLetterBox = Instantiate(letterBox, letterBoxSpawnParent);
        RectTransform spawnedRect = spawnedLetterBox.GetComponent<RectTransform>();

        TMP_Text letterText = spawnedLetterBox.GetComponentInChildren<TMP_Text>();
        if (letterText != null)
            letterText.text = letter;

        Vector2 startAnchoredPosition = WorldToLocalPosition(letterBoxSpawnParent, answerLetterSlot.position);
        Vector2 targetAnchoredPosition = WorldToLocalPosition(letterBoxSpawnParent, targetSecretSlot.position);

        spawnedRect.anchoredPosition = startAnchoredPosition;
        spawnedRect.localScale = Vector3.one;

        LeanTween.move(spawnedRect, targetAnchoredPosition, moveDuration)
            .setEase(moveEase)
            .setOnComplete(() =>
            {
                onComplete?.Invoke();
                Destroy(spawnedLetterBox);
                Vibration.VibratePop();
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