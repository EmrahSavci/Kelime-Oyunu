using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class FirstLevelTutorial : MonoBehaviour
{
    [SerializeField] private HintManager hints;
    [SerializeField] private TMP_Text instruction;
    [SerializeField] private TMP_Text letterOrder;
    [SerializeField] private CanvasGroup gesture;
    [SerializeField] private RectTransform handle;
    [SerializeField] private RectTransform glow;
    [SerializeField, Min(.2f)] private float secondsPerLetter = .65f;

    private readonly List<KeyboardKey> activeKeys = new List<KeyboardKey>();
    private readonly List<KeyboardKey> path = new List<KeyboardKey>();
    private GameManager game;
    private WordSwipeKeyboard keyboard;
    private float elapsed;
    private bool pointingAtHint;

    private bool HintAvailable => hints && hints.isActiveAndEnabled &&
        hints.LetterButton && hints.LetterButton.isActiveAndEnabled;
    public bool WaitingForHint => isActiveAndEnabled && HintAvailable && hints.HasFreeLetter;

    public void ShowQuestion(GameManager manager, WordSwipeKeyboard swipeKeyboard)
    {
        game = manager;
        keyboard = swipeKeyboard;
        if (!TryBuildPath(game.GetCurrentQuestion().answer))
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        // Önce sürüklemeyi öğret, ikinci soruda gerçek ipucu düğmesini kullandır.
        if (game.currentQuestionIndex == 1 && HintAvailable)
        {
            hints.SetFreeLetter(true);
            pointingAtHint = true;
            glow.gameObject.SetActive(false);
            instruction.text = "Bir harf açmak için ampule dokun.";
            letterOrder.text = "Ücretsiz ipucu";
            handle.localScale = new Vector3(-1, -1, 1);
            elapsed = 0;
        }
        else ShowSwipe();
    }

    private bool TryBuildPath(string answer)
    {
        path.Clear();
        if (!keyboard || !keyboard.IsReady) return false;

        // PrepareLevel harfleri ve komşuluğu doğrular. Burada sadece kalan tuşları eşleştir.
        keyboard.GetComponentsInChildren(false, activeKeys);
        foreach (char letter in LevelData.NormalizeKeyboardText(answer))
        {
            var key = activeKeys.Find(k => k.IsAvailable && k.Letter[0] == letter);
            if (!key)
            {
                path.Clear();
                return false;
            }
            path.Add(key);
        }
        return path.Count > 0;
    }

    private void ShowSwipe()
    {
        pointingAtHint = false;
        glow.gameObject.SetActive(true);
        handle.localScale = path[0].Rect.localScale;
        instruction.text = "Parmağını doğru harflerin üzerinde sürükle.";
        // İpucuyla açılmış harf de sürüklenen kelimenin bir parçasıdır.
        letterOrder.text = string.Join("  ›  ", path.ConvertAll(key => key.Letter));
        elapsed = 0;
    }

    private void LateUpdate()
    {
        if (!game || !keyboard || path.Count == 0) return;
        if (keyboard.IsBusy || game.inputLocked)
        {
            gesture.alpha = 0;
            elapsed = 0;
            return;
        }

        if (pointingAtHint && !WaitingForHint) ShowSwipe();
        elapsed += Time.unscaledDeltaTime;
        if (pointingAtHint)
        {
            RectTransform button = (RectTransform)hints.LetterButton.transform;
            gesture.alpha = 1;
            handle.localPosition = Center(button) + new Vector2(-40, 28);
            return;
        }

        // İlk ve son harfte kısa süre bekle. Yanlış denemeden sonra başa dön.
        const float hold = .55f;
        const float pause = .45f;
        float end = 2 * hold + (path.Count - 1) * secondsPerLetter;
        float time = elapsed % (end + pause);
        gesture.alpha = Mathf.Clamp01(Mathf.Min(time, end - time) / .15f);
        float progress = Mathf.Clamp((time - hold) / secondsPerLetter, 0, path.Count - 1);
        int from = Mathf.FloorToInt(progress);
        int to = Mathf.Min(from + 1, path.Count - 1);
        float t = Mathf.SmoothStep(0, 1, progress - from);
        Vector2 finger = Vector2.Lerp(Center(path[from].Rect), Center(path[to].Rect), t);
        PointAt(finger + Vector2.down * (22f * handle.localScale.y), path[t < .5f ? from : to].Rect);
    }

    // Tuşlar ve el aynı Canvas'ta, ancak farklı derinliklerde ve farklı ebeveynlerde.
    private Vector2 Center(RectTransform target) =>
        gesture.transform.InverseTransformPoint(target.TransformPoint(target.rect.center));

    private void PointAt(Vector2 position, RectTransform target)
    {
        handle.localPosition = position;
        glow.localPosition = Center(target);
        glow.sizeDelta = Vector2.Scale(target.rect.size, target.localScale);
        glow.localScale = Vector3.one * (1.04f + .04f * Mathf.Sin(elapsed * 7));
    }

    private void OnDisable()
    {
        if (hints && hints.HasFreeLetter) hints.SetFreeLetter(false);
        if (gesture) gesture.alpha = 0;
    }
}
