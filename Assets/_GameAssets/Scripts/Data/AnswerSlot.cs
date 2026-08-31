using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class AnswerSlot : MonoBehaviour
{
    Image letterImage;
    [SerializeField] private TMP_Text letterText;
    [SerializeField] private ParticleSystem sparkEffect;
    public bool isHaveLetter;
    public RectTransform RectTransform { get; private set; }
    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        letterImage = GetComponent<Image>();
    }

    public void SetLetter(string letter)
    {  
        if (isHaveLetter) return;
        if(letter!="")
        isHaveLetter = true;
        letterText.text = letter;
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
    public async void ChangeColor(Color color,int duration)
    {
        for (int i = 0; i < 10; i++)
        {
            letterImage.color = color;
            await UniTask.Delay(duration);
            
        }
        letterImage.color = Color.white;
    }
}