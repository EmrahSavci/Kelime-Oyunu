using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class WepPersTimer : MonoBehaviour
{
    [SerializeField] private Image fillImage;  // cropped white translucent fill sprite
    [SerializeField] private Sprite[] fillSprite;  // cropped white translucent fill sprite
    [SerializeField] private float durationSeconds = 60f;
    [SerializeField] private UnityEvent onTimeExpired;
    private float remaining;
    private bool running;
    private readonly Color cyan = new Color32(15,222,211,255);
    private readonly Color yellow = new Color32(246,184,52,255);
    private readonly Color red = new Color32(240,67,67,255);

    private void Start() {  }
    public void RestartTimer() { remaining = durationSeconds; running = true; Render(); }
    public void PauseTimer() { running = false; }
    public void ResumeTimer() { if (remaining > 0) running = true; }
    public void StopTimer() { running = false; }
    private void Update()
    {
        if (!running) return;
        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        Render();
        if (remaining <= 0f) { running = false; onTimeExpired?.Invoke(); }
    }
    
    private void Render()
    {
        if (!fillImage) return;
        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Vertical;
        fillImage.fillOrigin = (int)Image.OriginVertical.Bottom;
        fillImage.fillAmount = Mathf.Clamp01(remaining / durationSeconds);
        if (remaining > 21f)fillImage.sprite = fillSprite[0];
        else if (remaining > 19f) fillImage.sprite = fillSprite[0]; //fillImage.color = Color.Lerp(yellow, cyan, (remaining-19f)/2f);
        else if (remaining > 11f) fillImage.sprite = fillSprite[1];
        else if (remaining > 9f) fillImage.sprite = fillSprite[2];
        else fillImage.sprite = fillSprite[3];
    }
}
