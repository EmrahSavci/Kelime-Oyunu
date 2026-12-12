using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class AnswerSlot : MonoBehaviour
{
    Image letterImage;
    public TMP_Text letterText;
    [SerializeField] private ParticleSystem sparkEffect;

    [SerializeField] private Image flowEffect;

    public Image letterBg;
    public bool isHaveLetter;
    public bool isUseHint = false;
    public string Letter => letterText.text;
    public RectTransform RectTransform { get; private set; }
    public int Index;
    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        letterImage = GetComponent<Image>();
        Index = transform.GetSiblingIndex()+1;
        // flowEffect=transform.GetChild(0).gameObject;
    }

    public void SetLetter(string letter)
    {  
        if (isHaveLetter || isUseHint) return;
        if (letter != "")
        {
            isHaveLetter = true;
            letterText.text = letter;
        }
        else
        {
            letterText.text = letter;
            flowEffect.enabled=false;
        }
        
    }
    public void ShowFlowEffect(bool enable)
    {
        flowEffect.enabled = enable;
    }
    public void PlaySparkEffect()
    {
        if (sparkEffect != null)
        {
            sparkEffect.Play();
        }
    }
    public void StopSparkEffect()
    {
        if (sparkEffect != null)
        {
            sparkEffect.Stop();
        }
    }
    public void ScaleAnimation(float scale)
    {
       LeanTween.scale(gameObject, Vector3.one * scale, 0.3f).setEase(LeanTweenType.easeOutBack);
    }
    public async void ChangeColor(Sprite color)
    {
        letterBg.sprite = color;
        // letterBg.color = Color.white;
    }
}