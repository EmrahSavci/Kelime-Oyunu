using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public CivilizationType civilizationType;
    public CivilizationLevelSelect levelSelect;

    public CanvasGroup transationImage;
    private void OnEnable()
    {
        OpenCurrentCivilizationLevelSelectPanel();
        LeanTween.value(1, 0, 1f).setOnUpdate((float value) => transationImage.alpha = value).setOnComplete(()=>OpenCurrentCivilizationLevelSelectPanel());
    }
    private void Awake()
    {
        Instance = this;
    }
    public void OpenCurrentCivilizationLevelSelectPanel()
    {
       
        string civilizationName = PlayerPrefs.GetString(SaveData.civilizationNameKey, "Egypt");
        int level = PlayerPrefs.GetInt(civilizationName, 1);
        int civilizationIndex = PlayerPrefs.GetInt(SaveData.civilizationNameKey, 0);

        levelSelect.GetCivilizationData(civilizationName, level, civilizationIndex);
        BannerAdManager.Instance.HideBanner();

    }
    public void GotoMenu()
    {
        Transition(0, 1, OpenCurrentCivilizationLevelSelectPanel);
    }
    public void Transition(
     float firstAlphaValue,
     float secondAlphaValue,
     System.Action onComplete = null)
    {
        LeanTween.value(firstAlphaValue, secondAlphaValue, 1f)
            .setOnUpdate((float value) =>
            {
                transationImage.alpha = value;
            })
            .setOnComplete(() =>
            {
                bool actionCalled = false;

                LeanTween.value(secondAlphaValue, firstAlphaValue, 1f)
                    .setOnUpdate((float value) =>
                    {
                        transationImage.alpha = value;

                        // Alpha 0.3'e geldiğinde Action çalışsın
                        if (!actionCalled && value <= 1f)
                        {
                            actionCalled = true;
                            onComplete?.Invoke();
                        }
                    });
            });
    }
}
