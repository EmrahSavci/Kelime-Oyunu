using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WordSwipeKeyboard : MonoBehaviour
{
    [Header("Grid")]
    [SerializeField] private RectTransform keyRoot;
    [SerializeField] private GridLayoutGroup grid;
    private const int rows = 3;
    private const int KeyCount = 9;
    [Header("Selected word")]
    [SerializeField] private RectTransform wordBackground;
    [SerializeField] private TMP_Text wordText;
    [SerializeField] private Image wordBackgroundImage;
    [SerializeField] private Sprite normalWordSprite;
    [SerializeField] private Sprite wrongWordSprite;
    [SerializeField] private Sprite correctWordSprite;
    [SerializeField] private Color wrongTextColor = new Color32(225, 55, 55, 255);
    [SerializeField, Min(0)] private float wrongDelay = 1f;
    [Header("Connection")]
    [SerializeField] private RectTransform lineLayer;
    [SerializeField] private Color lineColor = new Color32(224, 132, 70, 255);
    [SerializeField, Min(1)] private float lineWidth = 24f;
    [SerializeField] private bool showPointerLine = true;
    [Header("Flying letters")]
    [SerializeField] private RectTransform flightLayer;
    [SerializeField, Min(.05f)] private float flightDuration = .35f;
    [SerializeField, Min(0)] private float flightStagger = .055f;
    [SerializeField, Min(0)] private float arcHeight = 65f;

    private readonly List<KeyboardKey> keys = new List<KeyboardKey>();
    private readonly List<KeyboardKey> selected = new List<KeyboardKey>();
    private readonly List<Image> lines = new List<Image>();
    private readonly List<RaycastResult> raycasts = new List<RaycastResult>();
    private CancellationTokenSource gestureCts;
    private bool dragging, submitting, initialized;
    private int pointerId, version;
    private Vector2 pointerPosition;
    private Color normalWordColor;
    public bool IsReady { get; private set; }
    public int RemainingTotal { get { int total = 0; foreach (var k in keys) total += k.RemainingUses; return total; } }
    public bool IsDragging => dragging;
    public bool IsBusy => dragging || submitting;

    private void Awake() => EnsureInitialized();

    private void EnsureInitialized()
    {
        if (initialized) return;
        initialized = true;
        normalWordColor = wordText.color;
        wordText.raycastTarget = false;
        if (!wordBackgroundImage) wordBackgroundImage = wordBackground.GetComponent<Image>();
        if (!normalWordSprite && wordBackgroundImage) normalWordSprite = wordBackgroundImage.sprite;
        var bg = wordBackground.GetComponent<Graphic>();
        if (bg) bg.raycastTarget = false;
        if (!grid) grid = keyRoot.GetComponent<GridLayoutGroup>();
        if (lineLayer.parent == keyRoot)
        {
            var layout = lineLayer.GetComponent<LayoutElement>();
            if (!layout) layout = lineLayer.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;
            lineLayer.SetAsFirstSibling();
        }
        if (lineLayer.parent == keyRoot.parent)
            lineLayer.SetAsFirstSibling();
        MakeNonBlocking(lineLayer);
        MakeNonBlocking(flightLayer);
        ClearVisuals();
    }

    private static void MakeNonBlocking(RectTransform layer)
    {
        var group = layer.GetComponent<CanvasGroup>();
        if (!group) group = layer.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    // Bir level boyunca ayni dokuz kutu. Sadece level basinda dizilim ve sayaclar yenilenir.
    public bool PrepareLevel(LevelData level)
    {
        EnsureInitialized();
        CancelSelection();
        IsReady = false;
        keys.Clear();
        if (!keyRoot || !grid || !level)
        { Debug.LogError("WordSwipeKeyboard: Level, Key Root ve Grid atanmali.", this); return false; }
        if (!level.TryGetKeyboardCounts(out int[] counts, out string error))
        { Debug.LogError($"{level.name}: {error}", level); return false; }

        // Onceden tukenen INAKTIF kutular da toplanir; indisler degismez.
        foreach (Transform child in keyRoot)
            if (child.TryGetComponent<KeyboardKey>(out var key)) keys.Add(key);
        if (keys.Count != KeyCount)
        { Debug.LogError($"LetterBoxes altinda tam 9 KeyboardKey gerekli: {keys.Count}", this); keys.Clear(); return false; }

        grid.enabled = true;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 3;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        for (int i = 0; i < KeyCount; i++)
        {
            keys[i].gameObject.SetActive(true);
            keys[i].Initialize(this, LevelData.NormalizeKeyboardText(level.keyboardLetters[i]), counts[i]);
        }
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(keyRoot);
        // Grid kapaninca kutularin yerleri sabit kalir. Silinen kutu bosluk birakir.
        var positions = new Vector2[KeyCount];
        var sizes = new Vector2[KeyCount];
        for (int i = 0; i < KeyCount; i++)
        { positions[i] = keys[i].Rect.anchoredPosition; sizes[i] = keys[i].Rect.sizeDelta; }
        grid.enabled = false;
        for (int i = 0; i < KeyCount; i++)
        { keys[i].Rect.anchoredPosition = positions[i]; keys[i].Rect.sizeDelta = sizes[i]; }
        IsReady = true;
        return true;
    }

    // Tekil klavye harfleri sayesinde cevap->kutu eslemesi kesin.
    // Swipe, tum cevabi goster ve son harf ipucu ayni metodu kullanir.
    public bool ConsumeAnswer(string answer)
    {
        if (!IsReady) return false;
        var used = new List<KeyboardKey>();
        foreach (char c in LevelData.NormalizeKeyboardText(answer))
        {
            var key = keys.Find(k => k.Letter == c.ToString());
            if (!key || !key.IsAvailable || used.Contains(key)) return false;
            if (used.Count > 0 && !AreAdjacent(used[used.Count - 1], key)) return false;
            used.Add(key);
        }
        if (used.Count == 0) return false;
        // Ilk once tamamini dogrula, sonra sayaclari degistir (kismi tuketim yok).
        foreach (var key in used) key.ConsumeOneUse();
        return true;
    }

    public void BeginSelection(KeyboardKey key, PointerEventData e)
    {
        if (!IsReady || !key.IsAvailable || IsBusy || !GameManager.Instance || !GameManager.Instance.CanStartSwipe() || !keys.Contains(key)) return;
        ClearVisuals();
        dragging = true;
        pointerId = e.pointerId;
        pointerPosition = e.position;
        TrySelect(key);
        RefreshLines();
    }

    public void DragSelection(PointerEventData e)
    {
        if (!dragging || e.pointerId != pointerId) return;
        // Hizli suruklemede aradan gecilen tuslarin atlanmasini azaltir.
        Vector2 from = pointerPosition;
        float step = 8f;
        int samples = Mathf.Clamp(Mathf.CeilToInt(Vector2.Distance(from, e.position) / step), 1, 150);
        for (int i = 1; i <= samples; i++)
        {
            var key = FindKey(Vector2.Lerp(from, e.position, i / (float)samples), e);
            if (key) TrySelect(key);
        }
        pointerPosition = e.position;
        RefreshLines();
    }

    private KeyboardKey FindKey(Vector2 screenPoint, PointerEventData original)
    {
        if (!EventSystem.current) return null;
        var query = new PointerEventData(EventSystem.current) { position = screenPoint, pointerId = original.pointerId };
        raycasts.Clear();
        EventSystem.current.RaycastAll(query, raycasts);
        // En ustte baska bir UI varsa arkasindaki harfi secme.
        if (raycasts.Count == 0) return null;
        var key = raycasts[0].gameObject.GetComponentInParent<KeyboardKey>();
        return key && key.IsAvailable && keys.Contains(key) ? key : null;
    }

    private void TrySelect(KeyboardKey key)
    {
        if (!key.IsAvailable) return;
        int n = selected.Count;
        if (n > 0 && selected[n - 1] == key) return;
        if (n > 1 && selected[n - 2] == key)
        {
            selected[n - 1].SetSelected(false);
            selected.RemoveAt(n - 1);
            UpdateWord();
            return;
        }
        if (selected.Contains(key)) return;
        if (n > 0 && !AreAdjacent(selected[n - 1], key)) return;
        selected.Add(key);
        key.SetSelected(true);
        Vibration.VibratePop();
        if (SoundManager.Instance != null) SoundManager.Instance.PlayKeyClick();
        UpdateWord();
    }

    private bool AreAdjacent(KeyboardKey a, KeyboardKey b)
    {
        int i = keys.IndexOf(a), j = keys.IndexOf(b);
        int dx = Mathf.Abs(i / rows - j / rows);
        int dy = Mathf.Abs(i % rows - j % rows);
        return dx + dy == 1; // Belgedeki yatay/dikey yol kurali.
    }

    private string BuildWord()
    {
        var result = new StringBuilder();
        foreach (var key in selected) result.Append(key.Letter);
        return GameManager.Instance.NormalizeText(result.ToString());
    }

    private void UpdateWord()
    {
        wordBackground.gameObject.SetActive(selected.Count > 0);
        wordText.text = BuildWord();
        wordText.color = normalWordColor;
        SetWordSprite(normalWordSprite);
        var dynamicBg = wordBackground.GetComponent<DynamicWordBackground>();
        if (dynamicBg) dynamicBg.RefreshWidth();
    }

    public void EndSelection(PointerEventData e)
    {
        if (!dragging || e.pointerId != pointerId) return;
        DragSelection(e);
        dragging = false;
        RefreshLines();
        if (selected.Count == 0) { ClearVisuals(); return; }
        submitting = true;
        gestureCts = new CancellationTokenSource();
        SubmitAsync(BuildWord(), version, gestureCts).Forget();
    }

    private async UniTask SubmitAsync(string word, int myVersion, CancellationTokenSource cts)
    {
        try { await GameManager.Instance.SubmitSwipeAnswerAsync(word, this, cts.Token); }
        catch (OperationCanceledException) { }
        catch (Exception ex) { Debug.LogException(ex, this); }
        finally
        {
            if (myVersion == version)
            {
                submitting = false;
                gestureCts = null;
                ClearVisuals();
            }
            cts.Dispose();
        }
    }

    private void SetWordSprite(Sprite sprite)
    {
        if (wordBackgroundImage && sprite) wordBackgroundImage.sprite = sprite;
    }

    public async UniTask ShowWrongAsync(CancellationToken token)
    {
        SetWordSprite(wrongWordSprite);
        wordText.color = wrongTextColor;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayError();
        Vibration.VibratePeek();
        await UniTask.Delay(TimeSpan.FromSeconds(wrongDelay), ignoreTimeScale: true, cancellationToken: token);
    }

    public void CancelSelection()
    {
        if (!initialized) return;
        version++;
        dragging = false;
        submitting = false;
        var cts = gestureCts;
        gestureCts = null;
        cts?.Cancel(); // SubmitAsync kendi CTS'sini dispose eder.
        ClearVisuals();
    }

    public void ClearVisuals()
    {
        if (!initialized) return;
        foreach (var key in selected) if (key) key.SetSelected(false);
        selected.Clear();
        foreach (var line in lines) if (line) line.gameObject.SetActive(false);
        if (wordText) { wordText.text = ""; wordText.color = normalWordColor; }
        SetWordSprite(normalWordSprite);
        if (wordBackground) wordBackground.gameObject.SetActive(false);
    }

    private void OnDisable() => CancelSelection();
    private void OnApplicationFocus(bool focus) { if (!focus && dragging) CancelSelection(); }

    private static Camera CanvasCamera(RectTransform rect)
    {
        var canvas = rect.GetComponentInParent<Canvas>();
        if (!canvas) return null;
        canvas = canvas.rootCanvas;
        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }

    private static Vector2 WorldToLocal(RectTransform source, Vector3 world, RectTransform destination)
    {
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(CanvasCamera(source), world);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(destination, screen, CanvasCamera(destination), out Vector2 local);
        return local;
    }

    private Vector2 KeyCenter(KeyboardKey key) => WorldToLocal(key.Rect, key.Rect.TransformPoint(key.Rect.rect.center), lineLayer);

    private void RefreshLines()
    {
        int count = 0;
        for (int i = 1; i < selected.Count; i++) DrawLine(count++, KeyCenter(selected[i - 1]), KeyCenter(selected[i]));
        if (showPointerLine && dragging && selected.Count > 0)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(lineLayer, pointerPosition, CanvasCamera(lineLayer), out Vector2 end);
            DrawLine(count++, KeyCenter(selected[selected.Count - 1]), end);
        }
        for (int i = count; i < lines.Count; i++) lines[i].gameObject.SetActive(false);
    }

    private void DrawLine(int index, Vector2 a, Vector2 b)
    {
        if (index >= lines.Count)
        {
            var obj = new GameObject("Connection", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            obj.transform.SetParent(lineLayer, false);
            var image = obj.GetComponent<Image>();
            image.raycastTarget = false;
            lines.Add(image);
        }
        var line = lines[index];
        line.gameObject.SetActive(true);
        line.color = lineColor;
        var rect = line.rectTransform;
        rect.anchorMin = rect.anchorMax = lineLayer.pivot;
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = (a + b) * .5f;
        Vector2 delta = b - a;
        rect.sizeDelta = new Vector2(delta.magnitude, lineWidth);
        rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
    }

    private sealed class FlyingLetter
    {
        public TextMeshProUGUI text;
        public Vector2 start, end;
        public float delay;
    }

    // Harfler gecici UI objeleri olarak ucar. Gercek slotlari GameManager doldurur.
    public async UniTask FlyLettersAsync(QuestionView view, string word, CancellationToken token)
    {
        SetWordSprite(correctWordSprite);
        if (!flightLayer) return;
        var flying = new List<FlyingLetter>();
        int flightVersion = version;
        Canvas.ForceUpdateCanvases();
        wordText.ForceMeshUpdate();
        var info = wordText.textInfo;
        try
        {
            for (int i = 0; i < word.Length && i < view.slots.Length; i++)
            {
                if (view.slots[i].isHaveLetter || view.slots[i].isUseHint) continue;
                var obj = new GameObject("FlyingLetter", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                obj.transform.SetParent(flightLayer, false);
                var text = obj.GetComponent<TextMeshProUGUI>();
                text.font = wordText.font;
                text.fontSize = wordText.fontSize;
                text.fontStyle = wordText.fontStyle;
                text.alignment = TextAlignmentOptions.Center;
                text.color = normalWordColor;
                text.raycastTarget = false;
                text.text = word[i].ToString();
                var rect = text.rectTransform;
                rect.anchorMin = rect.anchorMax = flightLayer.pivot;
                rect.pivot = new Vector2(.5f, .5f);
                rect.sizeDelta = Vector2.one * Mathf.Max(100, wordText.fontSize * 2f);
                Vector3 origin = wordText.rectTransform.TransformPoint(wordText.rectTransform.rect.center);
                if (i < info.characterCount && info.characterInfo[i].isVisible)
                {
                    var c = info.characterInfo[i];
                    origin = wordText.rectTransform.TransformPoint((c.bottomLeft + c.topRight) * .5f);
                }
                RectTransform target = view.slots[i].letterText.rectTransform;
                var f = new FlyingLetter { text = text,
                    start = WorldToLocal(wordText.rectTransform, origin, flightLayer),
                    end = WorldToLocal(target, target.TransformPoint(target.rect.center), flightLayer),
                    delay = flying.Count * flightStagger };
                rect.anchoredPosition = f.start;
                flying.Add(f);
            }
            // Ucan harflerin kopyalari var; kelime metnini gizle.
            wordText.color = new Color(normalWordColor.r, normalWordColor.g, normalWordColor.b, 0);
            if (flying.Count == 0) return;
            float duration = Mathf.Max(.05f, flightDuration);
            float total = duration + flying[flying.Count - 1].delay;
            float elapsed = 0;
            while (elapsed < total)
            {
                token.ThrowIfCancellationRequested();
                foreach (var f in flying)
                {
                    float t = Mathf.Clamp01((elapsed - f.delay) / duration);
                    float eased = t * t * (3f - 2f * t);
                    f.text.rectTransform.anchoredPosition = Vector2.Lerp(f.start, f.end, eased) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * arcHeight);
                }
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                elapsed += Time.unscaledDeltaTime;
            }
            foreach (var f in flying) if (f.text) f.text.rectTransform.anchoredPosition = f.end;
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
        finally
        {
            foreach (var f in flying) if (f.text) { f.text.gameObject.SetActive(false); Destroy(f.text.gameObject); }
            if (wordText && flightVersion == version) wordText.color = normalWordColor;
        }
    }
}
