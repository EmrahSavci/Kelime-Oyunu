using UnityEngine;
using TMPro;

public class SecretSlot : MonoBehaviour
{
    [SerializeField] private TMP_Text letterText;
    [SerializeField] private GameObject boxObject;
    [SerializeField] private ParticleSystem sparkEffect;
    private string letter;

    public bool IsRevealed;
    public bool IsSpace;

    public void HideLetter(string value)
    {
        letter = value;
        IsRevealed = false;
        IsSpace = false;

        letterText.text = "";
        boxObject.SetActive(true);
    }

    public void Reveal()
    {
        if (IsSpace) return;

        IsRevealed = true;
        letterText.text = letter;
        SoundManager.Instance.PlaySecretSlot();
        sparkEffect.Play();
        StartCoroutine(RevealAnimation());
    }

    public void SetAsSpace()
    {
        IsSpace = true;
        IsRevealed = true;

        letterText.text = "";
        boxObject.SetActive(false);
    }

    private System.Collections.IEnumerator RevealAnimation()
    {
        transform.localScale = Vector3.one * 1.25f;
        yield return new WaitForSeconds(0.3f);
        transform.localScale = Vector3.one;
    }
}