using UnityEngine;
using TMPro;

public class HintManager : MonoBehaviour
{
    [Header("Costs")]
    [SerializeField] private int revealLetterCost = 20;
    [SerializeField] private int showAnswerCost = 60;
    [SerializeField] private TextMeshProUGUI revealLetterCostText;
    [SerializeField] private TextMeshProUGUI showAnswerCostText;
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private void Start()
    {
        revealLetterCostText.text = revealLetterCost.ToString();
        showAnswerCostText.text =showAnswerCost.ToString();
    }
    public void RevealOneLetter()
    {
        if (gameManager.inputLocked) return;

        QuestionData question = gameManager.GetCurrentQuestion();

        if (!CoinManager.Instance.SpendGold(revealLetterCost))
        {
            Debug.Log("Yeterli altın yok.");
            return;
        }


        gameManager.AddRandomLetter();
        Debug.Log("Harf açma sistemi burada geliştirilebilir.");
    }

    public void ShowAnswer()
    {
        if (gameManager.inputLocked) return;
        if (gameManager.inputLocked) return;
        QuestionData question = gameManager.GetCurrentQuestion();

        if (!CoinManager.Instance.SpendGold(showAnswerCost))
        {
            Debug.Log("Yeterli altın yok.");
            return;
        }

       

        gameManager.ForceSetInput(question.answer);
    }
}