using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SymbolPanel : MonoBehaviour
{
    public static SymbolPanel Instance;
    [SerializeField] private TextMeshProUGUI totalEarnSymbolCountText;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button gotoGameButton;

    public Action<int> totalSymbolCount;
    int totalEarnSymbolCount;
    private void OnEnable()
    {
        totalEarnSymbolCount = 0;
       

        closeButton.onClick.AddListener(() =>
        {
            UIManager.Instance.Transition(() =>
            {
                gameObject.SetActive(false);
            });
        });
        gotoGameButton.onClick.AddListener(() =>
        {
            UIManager.Instance.Transition(() =>
            {
                gameObject.SetActive(false);
            });
        });
    }
    void OnDisable()
    {
        
    }
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
       
    }
    public void SetTotalEarnSymbolCount(int count)
    {
        totalEarnSymbolCount += count;
        totalEarnSymbolCountText.text ="Toplam Hazine:"+ totalEarnSymbolCount.ToString()+"/15";
    }
}
