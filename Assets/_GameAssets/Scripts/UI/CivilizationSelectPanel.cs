using Cysharp.Threading.Tasks;
using UnityEngine;

public class CivilizationSelectPanel : MonoBehaviour,IPanelAnimation
{
    [SerializeField] private Transform[] shopItemsPanel;
    [SerializeField] private CanvasGroup levelPlayCanvas;
    public async void Animation()
    {
        for (int i = 0; i < shopItemsPanel.Length; i++)
        {
            shopItemsPanel[i].GetComponent<Animator>().enabled = false;
            shopItemsPanel[i].localScale = Vector3.zero;

        }
        await UniTask.Delay(200);
        for (int i = 0; i < shopItemsPanel.Length; i++)
        {
            shopItemsPanel[i].GetComponent<Animator>().enabled = true;
            shopItemsPanel[i].GetComponent<Animator>().Play("Enter");
            await UniTask.Delay(200);
        }
    }
    public void OpenSelectLevelCanvas(int EndValue)
    {
        float currentValue = levelPlayCanvas.alpha;
        LeanTween.value(currentValue, EndValue, 0.3f).setOnUpdate((float value) => levelPlayCanvas.alpha = value);
        levelPlayCanvas.blocksRaycasts = true;
    }
}
