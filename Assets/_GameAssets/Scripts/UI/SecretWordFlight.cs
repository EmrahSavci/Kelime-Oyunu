using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The result panel stays inactive until the last letter has landed.
internal sealed class SecretWordFlight : IDisposable
{
    private readonly RectTransform row;
    private readonly Transform originalParent;
    private readonly int originalIndex;
    private readonly Image shade;
    private readonly Letter[] letters;

    internal SecretWordFlight(RectTransform panel, RectTransform row, TMP_Text[] sources, TextMeshProUGUI[] targets)
    {
        this.row = row;
        originalParent = row.parent;
        originalIndex = row.GetSiblingIndex();

        // Reproduce only the panel's layout, including its aspect ratio, on the live canvas.
        var layer = CopyFrame(panel, panel.parent);
        layer.gameObject.SetActive(false);
        shade = layer.gameObject.AddComponent<Image>();
        shade.color = Color.clear;
        try
        {
            row.SetParent(CopyParents(originalParent, panel, layer), false);
            layer.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(row);

            letters = new Letter[targets.Length];
            for (int i = 0; i < targets.Length; i++)
                letters[i] = new Letter(sources[i], targets[i]);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private static RectTransform CopyParents(Transform current, Transform panel, RectTransform layer)
    {
        if (current == panel) return layer;
        return CopyFrame((RectTransform)current, CopyParents(current.parent, panel, layer));
    }

    private static RectTransform CopyFrame(RectTransform source, Transform parent)
    {
        var frame = new GameObject(source.name + " Flight", typeof(RectTransform)).GetComponent<RectTransform>();
        frame.SetParent(parent, false);
        frame.anchorMin = source.anchorMin;
        frame.anchorMax = source.anchorMax;
        frame.pivot = source.pivot;
        frame.sizeDelta = source.sizeDelta;
        frame.anchoredPosition3D = source.anchoredPosition3D;
        frame.localScale = source.localScale;
        frame.localRotation = source.localRotation;
        if (source.TryGetComponent<AspectRatioFitter>(out var fit) && fit.enabled)
        {
            var copy = frame.gameObject.AddComponent<AspectRatioFitter>();
            copy.aspectRatio = fit.aspectRatio;
            copy.aspectMode = fit.aspectMode;
        }
        return frame;
    }

    internal void Sample(float progress)
    {
        shade.color = new Color(0.025f, 0.04f, 0.12f, Mathf.SmoothStep(0f, 0.68f, progress * 4f));
        float stagger = 0.56f / Mathf.Max(1, letters.Length - 1);
        for (int i = 0; i < letters.Length; i++)
            letters[i].Move(Mathf.Clamp01((progress - 0.06f - i * stagger) / 0.26f));
    }

    public void Dispose()
    {
        if (letters != null)
            foreach (var letter in letters) letter?.Restore();
        if (row && originalParent)
        {
            row.SetParent(originalParent, false);
            row.SetSiblingIndex(originalIndex);
        }
        if (shade)
        {
            shade.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(shade.gameObject);
        }
    }

    private sealed class Letter
    {
        private readonly TMP_Text source;
        private readonly TextMeshProUGUI target;
        private readonly Image box;
        private readonly Vector2 destination, offset;
        private readonly Vector3 scale;
        private readonly Color color;
        private readonly float sourceAlpha;

        internal Letter(TMP_Text source, TextMeshProUGUI target)
        {
            this.source = source;
            this.target = target;
            var rect = target.rectTransform;
            box = rect.parent.GetComponent<Image>();
            destination = rect.anchoredPosition;
            scale = rect.localScale;
            color = target.color;
            if (!source) return;

            sourceAlpha = source.canvasRenderer.GetAlpha();
            var origin = source.rectTransform;
            var center = origin.TransformPoint(origin.rect.center);
            var scroll = origin.GetComponentInParent<ScrollRect>();
            if (scroll && scroll.viewport)
            {
                var viewport = scroll.viewport;
                var point = viewport.InverseTransformPoint(center);
                point.y = Mathf.Clamp(point.y, viewport.rect.yMin, viewport.rect.yMax);
                center = viewport.TransformPoint(point);
            }
            offset = rect.parent.InverseTransformVector(center - rect.TransformPoint(rect.rect.center));
        }

        internal void Move(float t)
        {
            if (!target) return;
            var rect = target.rectTransform;
            float landing = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.68f, 1f, t));
            if (box) box.canvasRenderer.SetAlpha(landing);
            if (!source)
            {
                // No matching pink slot: reveal this character in place.
                target.alpha = color.a * landing;
                rect.localScale = scale * Mathf.Lerp(0.7f, 1f, landing);
                return;
            }

            if (t > 0f) source.canvasRenderer.SetAlpha(0f);
            float arc = Mathf.Sin(t * Mathf.PI);
            rect.anchoredPosition = destination + offset * (1f - Mathf.SmoothStep(0f, 1f, t)) + Vector2.up * (arc * 110f);
            rect.localScale = scale * (1f + 0.24f * arc);
            target.color = t > 0f ? Color.Lerp(source.color, color, landing) : Color.clear;
        }

        internal void Restore()
        {
            if (source) source.canvasRenderer.SetAlpha(sourceAlpha);
            if (box) box.canvasRenderer.SetAlpha(1f);
            if (!target) return;
            target.color = color;
            target.rectTransform.anchoredPosition = destination;
            target.rectTransform.localScale = scale;
        }
    }
}
