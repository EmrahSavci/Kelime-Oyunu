using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Loading : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private CanvasGroup transitation;
    void Start()
    {
        NextScene().Forget();
    }
    async UniTask NextScene()
    {
        for (int i = 0; i < 5; i++)
        {
            loadingText.text = "Yükleniyor";
            await UniTask.Delay(200);
            loadingText.text = "Yükleniyor.";
            await UniTask.Delay(200);
            loadingText.text = "Yükleniyor..";
            await UniTask.Delay(200);
            loadingText.text = "Yükleniyor...";
            await UniTask.Delay(200);
        }
       // Transation(0, 1, LoadMainMenu);
       LoadMainMenu();
    }
    async void LoadMainMenu()
    {
        int currentSceneIndex =
           SceneManager.GetActiveScene().buildIndex;

        int nextSceneIndex =
            currentSceneIndex + 1;

        await SceneManager
            .LoadSceneAsync(nextSceneIndex)
            .ToUniTask();
    }
    public void Transation(
     float firstAlphaValue,
     float secondAlphaValue,
     System.Action onComplete = null)
    {

       

        LeanTween.value(firstAlphaValue, secondAlphaValue, 1f)
            .setOnUpdate((float value) =>
            {
                transitation.alpha = value;

               
            }).setOnComplete(() =>
            {
                onComplete?.Invoke();
            });

    }
}
