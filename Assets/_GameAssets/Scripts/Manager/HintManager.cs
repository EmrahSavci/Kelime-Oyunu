using UnityEngine;
using TMPro;

public class HintManager : MonoBehaviour
{
    [Header("Costs")]
    [SerializeField] private int revealLetterCost = 20;
    [SerializeField] private int showAnswerCost = 60;

    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text goldText;

    public void RevealOneLetter()
    {
        QuestionData question = gameManager.GetCurrentQuestion();

        if (!CoinManager.Instance.SpendGold(revealLetterCost))
        {
            Debug.Log("Yeterli altın yok.");
            return;
        }

        CoinManager.Instance.RefreshGoldUI(goldText);

        Debug.Log("Harf açma sistemi burada geliştirilebilir.");
    }

    public void ShowAnswer()
    {
        QuestionData question = gameManager.GetCurrentQuestion();

        if (!CoinManager.Instance.SpendGold(showAnswerCost))
        {
            Debug.Log("Yeterli altın yok.");
            return;
        }

        CoinManager.Instance.RefreshGoldUI(goldText);

        gameManager.ForceSetInput(question.answer);
    }
}