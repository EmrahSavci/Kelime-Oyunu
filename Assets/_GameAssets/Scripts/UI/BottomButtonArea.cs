
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class BottomButtonArea : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button homeButton;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button mapButton;
    
    [SerializeField] private Button playButton;
    [Space(10)]
    [Header("Buttons Animation referance")]
    [SerializeField] private Transform[] ButtonBg;
    [SerializeField] private int currentButtonIndex = 0;
    [SerializeField] private GameObject buttonMoveBg;

    [Space(10)]
    [Header("Panels")]
    [SerializeField] private CanvasGroup[] panels;
    [SerializeField] private GameObject[] symbolsPanel;
    void Start()
    {
        homeButton.onClick.AddListener(() => UIManager.Instance.Transition(() => symbolsPanel[0].SetActive(true)));
        shopButton.onClick.AddListener(() => UIManager.Instance.Transition(() => symbolsPanel[1].SetActive(true)));
        mapButton.onClick.AddListener(() => UIManager.Instance.Transition(() => symbolsPanel[2].SetActive(true)));
        playButton.onClick.AddListener(() => UIManager.Instance.Transition(() => symbolsPanel[3].SetActive(true)));
    }

    void ClickButton(int index)
    {
        //ButtonBg[currentButtonIndex].gameObject.SetActive(false);
        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].blocksRaycasts = false;
        }
        if (panels[index].TryGetComponent<IPanelAnimation>(out var interactable))
        {
            interactable.Animation();
        }
        LeanTween.value(1, 0, 0.3f).setOnUpdate((float value) => panels[currentButtonIndex].alpha = value);
        //LeanTween.moveLocal(buttonMoveBg, ButtonBg[index].localPosition, 0.3f).setOnComplete(() =>
        //{
        //    currentButtonIndex = index;
        //    ButtonBg[currentButtonIndex].gameObject.SetActive(true);
        //    panels[index].blocksRaycasts = true;
           
        //});
        //if (index == 0)
        //    panels[3].alpha = 0;
       
        LeanTween.value(0, 1, 0.3f).setOnUpdate((float value) => panels[index].alpha = value);
    }
}
