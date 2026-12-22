using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Events;

// Mevcut KeyboardKey.cs dosyasinin yerine kullanilir.
public class KeyboardKey : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
    IDragHandler, IInitializePotentialDragHandler
{
    [SerializeField] private string letter;
    [SerializeField] private TMP_Text letterText;
    [SerializeField] private Button button;
    [SerializeField] private Image keyImage;
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Color selectedImageColor = new Color32(224, 132, 70, 255);
    [SerializeField] private Color selectedTextColor = Color.white;

    [Header("Kullanim sayaci")]
    [SerializeField] private TMP_Text countText;
    [SerializeField] private UnityEvent onDepleted;
    [SerializeField] private GameObject breakAnimation;
    public int RemainingUses { get; private set; }
    public bool IsAvailable => RemainingUses > 0 && gameObject.activeInHierarchy;
    public event System.Action<KeyboardKey> Depleted;
    private bool cached;
    private Color normalCountColor;
    private Vector3 breakPosition, breakScale;
    private bool breakDetached;

    private WordSwipeKeyboard keyboard;
    private Sprite normalSprite;
    private Color normalImageColor, normalTextColor;
    public string Letter => letter;
    public TMP_Text LetterText => letterText;
    public RectTransform Rect => (RectTransform)transform;
    public bool IsSelected { get; private set; }

    private void Awake() => CacheReferences();

    private void CacheReferences()
    {
        if (cached) return;
        cached = true;
        if (!button) button = GetComponent<Button>();
        if (!keyImage) keyImage = GetComponent<Image>();
        if (!letterText) letterText = GetComponentInChildren<TMP_Text>();
        // Button.onClick ve Button renk gecisleri artik kullanilmaz.
        if (button) button.enabled = false;
        keyImage.raycastTarget = true;
        letterText.raycastTarget = false;
        normalSprite = keyImage.sprite;
        normalImageColor = keyImage.color;
        normalTextColor = letterText.color;
        if (countText)
        {
            normalCountColor = countText.color;
            countText.raycastTarget = false;
        }
        else Debug.LogWarning("KeyboardKey: Count Text atanmamis.", this);
        if (string.IsNullOrEmpty(letter)) letter = letterText.text;
        keyboard = GetComponentInParent<WordSwipeKeyboard>();
    }

    public void Initialize(WordSwipeKeyboard owner, string value, int uses)
    {
        CacheReferences();
        keyboard = owner;
        letter = value;
        RemainingUses = Mathf.Max(0, uses);
        UpdateCounter();
        letterText.text = value;
        SetSelected(false);
    }

    private void UpdateCounter()
    {
        if (countText) countText.text = RemainingUses.ToString();
    }

    // Yalnizca dogru cevap onaylandiginda WordSwipeKeyboard cagirir.
    public void ConsumeOneUse()
    {
        if (RemainingUses <= 0) return;
        RemainingUses--;
        UpdateCounter();
        if (RemainingUses != 0) return;
        SetSelected(false);
        // Particle efektini daha sonra buradan veya Inspector eventinden tetikle.
        // Efekt kaybolan kutunun child'i olmamali.
        if (breakAnimation && breakAnimation.transform.parent == transform)
        {
            breakPosition = breakAnimation.transform.localPosition;
            breakScale = breakAnimation.transform.localScale;
            breakAnimation.transform.SetParent(transform.parent, true);
            breakDetached = true;
        }
        Depleted?.Invoke(this);
        onDepleted?.Invoke();
        gameObject.SetActive(false);
    }

    // Yeni dizilimde efekt de kendi tuşuyla birlikte taşınmalı ve ölçeklenmeli.
    internal void RestoreBreakEffect()
    {
        if (!breakDetached || !breakAnimation) return;
        breakAnimation.SetActive(false);
        breakAnimation.transform.SetParent(transform, false);
        breakAnimation.transform.localPosition = breakPosition;
        breakAnimation.transform.localScale = breakScale;
        breakDetached = false;
    }

    public void SetSelected(bool value)
    {
        IsSelected = value;
        keyImage.sprite = value && selectedSprite ? selectedSprite : normalSprite;
        keyImage.color = value ? selectedImageColor : normalImageColor;
        letterText.color = value ? selectedTextColor : normalTextColor;
        if (countText) countText.color = value ? selectedTextColor : normalCountColor;
    }

    public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;
    public void OnPointerDown(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left && keyboard)
            keyboard.BeginSelection(this, e);
    }
    public void OnDrag(PointerEventData e)
    {
        if (keyboard) keyboard.DragSelection(e);
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (keyboard) keyboard.EndSelection(e);
    }
}
