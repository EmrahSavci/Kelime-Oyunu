using UnityEngine;
using TMPro;
using UnityEngine.UI;

//Klavyedeki her bir tuşun davranışını kontrol eden sınıf
public class KeyboardKey : MonoBehaviour
{
    [SerializeField] private string letter;
    [SerializeField] private TMP_Text letterText;
    [SerializeField] private Button button;

    private GameManager gameManager;

    private void Awake()
    {
       

        button.onClick.AddListener(PressKey);
    }

    private void PressKey()
    {
        GameManager.Instance.OnKeyboardLetterPressed(letter);
        SoundManager.Instance.PlayKeyClick();
    }
}