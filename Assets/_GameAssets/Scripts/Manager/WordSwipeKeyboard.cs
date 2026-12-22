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
    [SerializeField] private RectTransform keyboardBackground;
    [SerializeField] private KeyboardKey keyPrefab;
    [Tooltip("Dilimli arka planın her kenarındaki şeffaf alan ve çerçeve payı (X, Y).")]
    [SerializeField] private Vector2 framePadding = new Vector2(86f, 101f);
    [SerializeField] private RectTransform questionPanel;

    private Vector2 designPanelSize;
    private Vector2 designKeyboardPosition;
    private float questionLift;
    private float cellScale = 1f;
    private int rows = 3, columns = 3;
    public int Rows => rows;
    public int Columns => columns;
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
        if (!grid && keyRoot) grid = keyRoot.GetComponent<GridLayoutGroup>();
        if (lineLayer && lineLayer.parent == keyRoot)
        {
            var layout = lineLayer.GetComponent<LayoutElement>();
            if (!layout) layout = lineLayer.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;
            lineLayer.SetAsFirstSibling();
        }
        if (lineLayer && keyRoot && lineLayer.parent == keyRoot.parent)
            lineLayer.SetAsFirstSibling();
        MakeNonBlocking(lineLayer);
        MakeNonBlocking(flightLayer);
        ClearVisuals();
    }

    private static void MakeNonBlocking(RectTransform layer)
    {
        if (!layer) return;
        var group = layer.GetComponent<CanvasGroup>();
        if (!group) group = layer.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
    }

    // Her level kendi satir/sutun sayisini kullanir. Mevcut kutular havuz olarak
    // korunur. Grid runtime'da sadece tasarim ayarlarini saglar; pozisyonlar sabittir.
    public bool PrepareLevel(LevelData level)
    {
        EnsureInitialized();
        CancelSelection();
        IsReady = false;
        keys.Clear();
        if (!keyboardBackground && keyRoot)
            keyboardBackground = keyRoot.parent as RectTransform;
        if (!keyRoot || !grid || !level || !keyboardBackground ||
            keyRoot.parent != keyboardBackground || grid.transform != keyRoot)
        { Debug.LogError("WordSwipeKeyboard: LetterBoxes (Grid) dogrudan KeyboardBackground altinda olmali.", this); return false; }
        if (!level.TryGetKeyboardCounts(out int[] counts, out string error))
        { Debug.LogError($"{level.name}: {error}", level); return false; }

        int nextRows = level.keyboardRows, nextColumns = level.keyboardColumns;
        int keyCount = counts.Length;
        RectOffset padding = grid.padding;
        // Grid cellSize ve spacing degistirilmez: buyuk levelden sonra 3x3'e
        // donuldugunde orijinal boyutlar tekrar kullanilir.
        Vector2 baseCell = grid.cellSize;
        Vector2 baseSpacing = grid.spacing;
        float contentWidth = nextColumns * baseCell.x + (nextColumns - 1) * baseSpacing.x;
        float contentHeight = nextRows * baseCell.y + (nextRows - 1) * baseSpacing.y;
        if (baseCell.x <= 0f || baseCell.y <= 0f || baseSpacing.x < 0f || baseSpacing.y < 0f ||
            padding.left < 0 || padding.right < 0 || padding.top < 0 || padding.bottom < 0)
        { Debug.LogError("Grid: Cell Size pozitif, Spacing ve Padding negatif olmamali.", this); return false; }
        var pool = new List<KeyboardKey>();
        // Inaktif/tukenmis kutular da dahil. Sibling sirasi sabit tutulur.
        foreach (Transform child in keyRoot)
            if (child.TryGetComponent<KeyboardKey>(out var key)) pool.Add(key);
        if (pool.Count < keyCount && !keyPrefab)
        { Debug.LogError($"{keyCount} kutu gerekli, sahnede {pool.Count} var. Key Prefab atanmali.", this); return false; }

        // Once layout'u kapat. Kutu kapaninca veya acilinca reflow olmasin.
        grid.enabled = false;
        while (pool.Count < keyCount)
        {
            KeyboardKey key = Instantiate(keyPrefab, keyRoot, false);
            key.name = $"Letter ({pool.Count})";
            pool.Add(key);
        }
        rows = nextRows;
        columns = nextColumns;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.childAlignment = TextAnchor.MiddleCenter;

        // İlk ölçü sahnedeki üst sınırdır. Önceki bölümün daralmış panelini kullanma.
        if (designPanelSize == Vector2.zero)
        {
            designPanelSize = keyboardBackground.rect.size;
            designKeyboardPosition = keyboardBackground.anchoredPosition;
            if (!questionPanel && keyboardBackground.parent && keyboardBackground.parent.parent)
                questionPanel = keyboardBackground.parent.parent.Find("Question_Panel") as RectTransform;
        }

        // Sliced görselin şeffaf kenarları, tuşlarla birlikte küçülmez.
        Vector2 frame = Vector2.Max(framePadding, Vector2.zero);
        Vector2 insets = frame * 2f + new Vector2(padding.horizontal, padding.vertical);
        Vector2 available = designPanelSize - insets;
        if (keyboardBackground.parent is RectTransform area && area.rect.width > 0 && area.rect.height > 0)
            available = Vector2.Min(available, area.rect.size);

        bool fullSize = (rows == 2 && columns == 5) || (rows == 5 && columns == 2);
        cellScale = fullSize ? 1f : Mathf.Min(1f, available.x / contentWidth, available.y / contentHeight);
        if (cellScale <= 0f)
        {
            Debug.LogError("KeyboardBackground boyutu çerçeve ve Grid boşluklarından büyük olmalı.", this);
            return false;
        }
        Vector2 cell = baseCell * cellScale;
        Vector2 spacing = baseSpacing * cellScale;
        Vector2 panelSize = new Vector2(contentWidth, contentHeight) * cellScale + insets;
        keyboardBackground.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, panelSize.x);
        keyboardBackground.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, panelSize.y);
        PositionKeyboard(fullSize, panelSize, frame.y + padding.bottom);
        StretchToParent(keyRoot);
        if (lineLayer && (lineLayer.parent == keyboardBackground || lineLayer.parent == keyRoot))
        {
            StretchToParent(lineLayer);
            lineLayer.SetAsFirstSibling();
        }

        for (int i = 0; i < pool.Count; i++)
        {
            KeyboardKey key = pool[i];
            if (i >= keyCount)
            {
                key.gameObject.SetActive(false);
                continue;
            }
            // GridLayoutGroup ile ayni satir-oncelikli koordinatlar. Pivot farkli
            // olsa bile kutu sol ust konumu degismez. Driven layout gerekmez.
            RectTransform rect = key.Rect;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            // Harf ve sayacı kutuyla aynı oranda ölçekle, prefab ölçülerini koru.
            rect.localScale = Vector3.one * cellScale;
            rect.sizeDelta = baseCell;
            int row = i / columns, column = i % columns;
            rect.anchoredPosition = new Vector2(
                frame.x + padding.left + column * (cell.x + spacing.x) + cell.x * rect.pivot.x,
                -frame.y - padding.top - row * (cell.y + spacing.y) - cell.y * (1f - rect.pivot.y));
            keys.Add(key);
            key.gameObject.SetActive(true);
            key.Initialize(this, LevelData.NormalizeKeyboardText(level.keyboardLetters[i]), counts[i]);
        }
        Canvas.ForceUpdateCanvases();
        IsReady = true;
        return true;
    }

    private void PositionKeyboard(bool fullSize, Vector2 panelSize, float bottomInset)
    {
        Vector2 position = designKeyboardPosition;
        if (fullSize && keyboardBackground.parent is RectTransform area)
        {
            // LetterBoxArea merkezden kayık olsa da geniş klavyeyi soruyla ortala.
            if (questionPanel)
            {
                Vector3 center = area.InverseTransformPoint(questionPanel.TransformPoint(questionPanel.rect.center));
                position.x = center.x - area.rect.xMin - area.rect.width * keyboardBackground.anchorMin.x;
            }
            // Alt sırayı LetterBoxArea'nın alt kenarına hizala.
            position.y = panelSize.y * keyboardBackground.pivot.y - bottomInset
                         - area.rect.height * keyboardBackground.anchorMin.y;
        }
        keyboardBackground.anchoredPosition = position;

        // Uzun klavyeye yer açarken kaydırma alanının üst kenarını sabit tut.
        float lift = fullSize ? Mathf.Max(0f, position.y - designKeyboardPosition.y
            + (panelSize.y - designPanelSize.y) * (1f - keyboardBackground.pivot.y)) : 0f;
        if (Mathf.Approximately(lift, questionLift)) return;
        Vector2 change = Vector2.up * (lift - questionLift);
        if (questionPanel) questionPanel.offsetMin += change;
        if (wordBackground) wordBackground.anchoredPosition += change;
        questionLift = lift;
    }

    private static void StretchToParent(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    // Tekil klavye harfleri sayesinde cevap->kutu eslemesi kesin.
    // Swipe, tum cevabi goster ve son harf ipucu ayni metodu kullanir.
    public bool ConsumeAnswer(string answer) => ConsumeAnswer(answer, null);

    public bool ConsumeAnswer(string answer, int[] keyboardPath)
    {
        if (!IsReady) return false;
        var used = new List<KeyboardKey>();
        string word = LevelData.NormalizeKeyboardText(answer);
        bool usePath = keyboardPath != null && keyboardPath.Length > 0;
        if (usePath && keyboardPath.Length != word.Length) return false;
        for (int i = 0; i < word.Length; i++)
        {
            // Charge the authored route even when a hint or another valid swipe spelled the word.
            string letter = word[i].ToString();
            if (usePath && (keyboardPath[i] < 0 || keyboardPath[i] >= keys.Count)) return false;
            var key = usePath ? keys[keyboardPath[i]] : keys.Find(k => k.Letter == letter);
            if (usePath && (!key || key.Letter != letter)) return false;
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
        if (i < 0 || j < 0) return false;
        int dx = Mathf.Abs(i / columns - j / columns);
        int dy = Mathf.Abs(i % columns - j % columns);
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
        rect.sizeDelta = new Vector2(delta.magnitude, lineWidth * cellScale);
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
