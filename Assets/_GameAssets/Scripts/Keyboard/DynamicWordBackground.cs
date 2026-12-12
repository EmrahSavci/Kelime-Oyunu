using UnityEngine;
using TMPro;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class DynamicWordBackground : MonoBehaviour
{
    [SerializeField] private TMP_Text letterText;
    [SerializeField] private float horizontalPadding = 30f;
    [SerializeField] private float minWidth = 150f;
    private RectTransform rectTransform;
    private void OnEnable() => RefreshWidth();
    private void LateUpdate() { if (!Application.isPlaying) RefreshWidth(); }
    public void RefreshWidth()
    {
        if (!letterText) return;
        if (!rectTransform) rectTransform = GetComponent<RectTransform>();
        float width = Mathf.Max(minWidth, letterText.preferredWidth + 2f * horizontalPadding);
        if (Mathf.Abs(rectTransform.rect.width - width) > .01f)
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
    }
}
