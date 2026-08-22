using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI loadingText;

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

        int currentSceneIndex =
            SceneManager.GetActiveScene().buildIndex;

        int nextSceneIndex =
            currentSceneIndex + 1;

        await SceneManager
            .LoadSceneAsync(nextSceneIndex)
            .ToUniTask();
    }
   
}
