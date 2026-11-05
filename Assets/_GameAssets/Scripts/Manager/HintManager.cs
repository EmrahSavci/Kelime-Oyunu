using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HintManager : MonoBehaviour
{
    [Header("Costs")]
    [SerializeField] private int revealLetterCost = 1;
    [SerializeField] private int showAnswerCost = 1;
    [SerializeField] private TextMeshProUGUI revealLetterCostText;
    [SerializeField] private TextMeshProUGUI showAnswerCostText;
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Button hintLetterButton;
    [SerializeField] private Button showAnswerButton;
    int currentCoinAmount;

    private void OnEnable()
    {
        if (CoinManager.Instance != null)
            CoinManager.Instance.OnChangeCoin += ControllButtonSpendValue;
    }
    private void OnDisable()
    {
        if(CoinManager.Instance != null)
            CoinManager.Instance.OnChangeCoin -= ControllButtonSpendValue;
    }
    private void Start()
    {
        revealLetterCostText.text = revealLetterCost.ToString();
        showAnswerCostText.text =showAnswerCost.ToString();
        ControllButtonSpendValue();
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

        ControllButtonSpendValue();
    }

    public void ShowAnswer()
    {
        
        if (gameManager.inputLocked || gameManager.currentQuestionViewList[gameManager.currentQuestionIndex].isCompletedQuestion) return;
        QuestionData question = gameManager.GetCurrentQuestion();

        if (!CoinManager.Instance.SpendGold(showAnswerCost))
        {
            Debug.Log("Yeterli altın yok.");
            return;
        }

       

        gameManager.ForceSetInput(question.answer);

        ControllButtonSpendValue();
    }
    void ControllButtonSpendValue()
    {
        currentCoinAmount = CoinManager.Instance.GetGold();
        hintLetterButton.interactable = currentCoinAmount >= revealLetterCost ? true : false;
        showAnswerButton.interactable = currentCoinAmount >= showAnswerCost ? true : false;
    }
}