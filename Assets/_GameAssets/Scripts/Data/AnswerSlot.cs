using UnityEngine;
using TMPro;
using System;

public class AnswerSlot : MonoBehaviour
{
    [SerializeField] private TMP_Text letterText;
    [SerializeField] private ParticleSystem sparkEffect; 
    public void SetLetter(string letter)
    {
        letterText.text = letter;
    }
    public void PlaySparkEffect()
    {
        if (sparkEffect != null)
        {
            sparkEffect.Play();
        }
    }
    public void ScaleAnimation(float scale)
    {
       LeanTween.scale(gameObject, Vector3.one * scale, 0.3f).setEase(LeanTweenType.easeOutBack);
    }
}