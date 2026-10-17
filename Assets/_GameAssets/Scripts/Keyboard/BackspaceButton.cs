using UnityEngine;
using UnityEngine.UI;

// Klavyedeki Backspace tuşunun davranışını kontrol eden sınıf
public class BackspaceButton : MonoBehaviour
{
    [SerializeField] private Button button;

   

    private void Awake()
    {
       
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        GameManager.Instance.OnBackspacePressed();
        SoundManager.Instance.PlayDeleteLetter();
    }
}