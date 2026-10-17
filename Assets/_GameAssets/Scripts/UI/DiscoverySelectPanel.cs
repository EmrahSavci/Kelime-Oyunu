using UnityEngine;
using UnityEngine.UI;

public class DiscoverySelectPanel : MonoBehaviour
{
    [SerializeField] private GameObject topPanel;
    [SerializeField] private Button mainMenuButton;
    void Start()
    {
        mainMenuButton.onClick.AddListener(() => UIManager.Instance.Transition(() =>
        {
            gameObject.SetActive(false);
            UIManager.Instance.GotoMenu();
            topPanel.SetActive(true);
        }));
    }
    private void OnEnable()
    {
        topPanel.SetActive(false);
    }
    
}
