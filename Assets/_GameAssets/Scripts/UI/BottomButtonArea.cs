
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
    [SerializeField] private Button buyCoinButton;
    [SerializeField] private Button playButton;
    [Space(10)]
    [Header("Buttons Animation referance")]
    [SerializeField] private Transform[] ButtonBg;
    [SerializeField] private int currentButtonIndex = 0;
    [SerializeField] private GameObject buttonMoveBg;

    [Space(10)]
    [Header("Panels")]
    [SerializeField] private CanvasGroup[] panels;
    void Start()
    {
        homeButton.onClick.AddListener(() => ClickButton(0));
        shopButton.onClick.AddListener(() => ClickButton(1));
        mapButton.onClick.AddListener(() => ClickButton(2));
        buyCoinButton.onClick.AddListener(() => ClickButton(1));
        playButton.onClick.AddListener(() => ClickButton(3));
    }

    void ClickButton(int index)
    {
        ButtonBg[currentButtonIndex].gameObject.SetActive(false);
        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].blocksRaycasts = false;
        }
        if (panels[index].TryGetComponent<IPanelAnimation>(out var interactable))
        {
            interactable.Animation();
        }
        LeanTween.value(1, 0, 0.3f).setOnUpdate((float value) => panels[currentButtonIndex].alpha = value);
        LeanTween.moveLocal(buttonMoveBg, ButtonBg[index].localPosition, 0.3f).setOnComplete(() =>
        {
            currentButtonIndex = index;
            ButtonBg[currentButtonIndex].gameObject.SetActive(true);
            panels[index].blocksRaycasts = true;
           
        });
        LeanTween.value(0, 1, 0.3f).setOnUpdate((float value) => panels[index].alpha = value);
    }
}
