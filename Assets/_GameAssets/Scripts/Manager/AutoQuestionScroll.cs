using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AutoQuestionScroll : MonoBehaviour
{
    [Header("Scroll View")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;

    [Header("Questions")]
    public List<RectTransform> questionItems=new List<RectTransform>();

    [Header("Settings")]
    [SerializeField] private float scrollDuration = 0.35f;
    [SerializeField] private float extraOffset = 80f;

    private Coroutine scrollCoroutine;

    public void ScrollToQuestion(int questionIndex)
    {
        if (scrollRect == null || content == null)
            return;

        if (questionItems == null || questionItems.Count == 0)
            return;

        if (questionIndex < 0 || questionIndex >= questionItems.Count)
            return;

        if (scrollCoroutine != null)
            StopCoroutine(scrollCoroutine);

        scrollCoroutine = StartCoroutine(ScrollToQuestionRoutine(questionIndex));
    }

    private IEnumerator ScrollToQuestionRoutine(int questionIndex)
    {
        yield return null;
        Canvas.ForceUpdateCanvases();

        RectTransform targetQuestion = questionItems[questionIndex];

        float contentHeight = content.rect.height;
        float viewportHeight = scrollRect.viewport.rect.height;

        if (contentHeight <= viewportHeight)
            yield break;

        float targetY = Mathf.Abs(targetQuestion.anchoredPosition.y) - extraOffset;

        float maxScrollY = contentHeight - viewportHeight;
        float normalizedPosition = 1f - Mathf.Clamp01(targetY / maxScrollY);

        float startPosition = scrollRect.verticalNormalizedPosition;
        float timer = 0f;

        while (timer < scrollDuration)
        {
            timer += Time.deltaTime;

            float t = timer / scrollDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            scrollRect.verticalNormalizedPosition = Mathf.Lerp(
                startPosition,
                normalizedPosition,
                t
            );

            yield return null;
        }

        scrollRect.verticalNormalizedPosition = normalizedPosition;
    }
}