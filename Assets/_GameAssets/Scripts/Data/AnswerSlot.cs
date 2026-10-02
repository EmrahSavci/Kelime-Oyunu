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

    [SerializeField] private GameObject flowEffect;

    public Image letterBg;
    public bool isHaveLetter;
    public bool isUseHint = false;
    public string Letter => letterText.text;
    public RectTransform RectTransform { get; private set; }
    public int Index => transform.GetSiblingIndex();
    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        letterImage = GetComponent<Image>();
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
            flowEffect.SetActive(false);
        }
            
    }
    public void ShowFlowEffect(bool enable)
    {
        flowEffect.SetActive(enable);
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
            letterBg.color = color;
            await UniTask.Delay(duration);
            
        }
        letterBg.color = Color.white;
    }
}