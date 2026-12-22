using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public CivilizationType civilizationType;
    public CivilizationLevelSelect levelSelect;

    public CloudAnimation CloudAnimation;

    public GameObject[] ClosePanels;
    public MainMenuAnimation mainMenuAnimation;
    private void OnEnable()
    {
        Transition(OpenCurrentCivilizationLevelSelectPanel);
        // LeanTween.value(1, 0, 1f).setOnUpdate((float value) => transationImage.alpha = value).setOnComplete(()=>OpenCurrentCivilizationLevelSelectPanel());
    }
    private void Awake()
    {
        Instance = this;
    }
    public void OpenCurrentCivilizationLevelSelectPanel()
    {
        string civilizationName =
            PlayerPrefs.GetString(
                SaveData.civilizationNameKey,
                CivilizationType.Egypt.ToString()
            );

        int civilizationIndex =
            PlayerPrefs.GetInt(
                SaveData.civilization,
                0
            );

        int level =
            PlayerPrefs.GetInt(
                civilizationName,
                1
            );

        // Medeniyet tamamlandıysa level değeri 11 olabilir.
        // Level Select ekranında 10'dan büyük index kullanmıyoruz.
        int displayedLevel =
            Mathf.Clamp(level, 1, 10);

        levelSelect.GetCivilizationData(
            civilizationName,
            displayedLevel,
            civilizationIndex
        );

        for (int i = 0; i < ClosePanels.Length; i++)
        {
            ClosePanels[i].SetActive(false);
        }
       
        if (BannerAdManager.Instance != null)
        {
            BannerAdManager.Instance.HideBanner();
        }
    }
    public void GotoMenu()
    {
        Transition(OpenCurrentCivilizationLevelSelectPanel);
       mainMenuAnimation.PlayAnimations();
        SoundManager.Instance.PlayMenuMusic();
    }
    public void GoToMenuFromDiscovertSelectPanel(GameObject panel)
    {
        panel.SetActive(false);
        OpenCurrentCivilizationLevelSelectPanel();
        SoundManager.Instance.PlayMenuMusic();
        mainMenuAnimation.PlayAnimations();
    }
    public void Transition(System.Action onComplete=null)
    {
        CloudAnimation.StartAnimation(onComplete);
    }
    //public void Transition(
    // float firstAlphaValue,
    // float secondAlphaValue,
    // System.Action onComplete = null)
    //{
    //    LeanTween.value(firstAlphaValue, secondAlphaValue, 1f)
    //        .setOnUpdate((float value) =>
    //        {
    //            transationImage.alpha = value;
    //        })
    //        .setOnComplete(() =>
    //        {
    //            bool actionCalled = false;

    //            LeanTween.value(secondAlphaValue, firstAlphaValue, 1f)
    //                .setOnUpdate((float value) =>
    //                {
    //                    transationImage.alpha = value;

    //                    // Alpha 0.3'e geldiğinde Action çalışsın
    //                    if (!actionCalled && value <= 1f)
    //                    {
    //                        actionCalled = true;
    //                        onComplete?.Invoke();
    //                    }
    //                });
    //        });
    //}
}
