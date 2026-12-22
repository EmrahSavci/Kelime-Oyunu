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
    public Button LetterButton => hintLetterButton;
    public bool HasFreeLetter { get; private set; }

    private void OnEnable()
    {
        if (CoinManager.Instance != null)
        {
            CoinManager.Instance.OnChangeCoin += ControllButtonSpendValue;
            ControllButtonSpendValue();
        }
    }
    private void OnDisable()
    {
        if(CoinManager.Instance != null)
            CoinManager.Instance.OnChangeCoin -= ControllButtonSpendValue;
    }
    private void Start()
    {
        showAnswerCostText.text =showAnswerCost.ToString();
        ControllButtonSpendValue();
    }

    public void SetFreeLetter(bool available)
    {
        HasFreeLetter = available;
        if (isActiveAndEnabled) ControllButtonSpendValue();
    }

    public void RevealOneLetter()
    {
        if (gameManager.inputLocked) return;

        if (HasFreeLetter)
            SetFreeLetter(false);
        else if (!CoinManager.Instance.SpendGold(revealLetterCost))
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
        revealLetterCostText.text = HasFreeLetter ? "0" : revealLetterCost.ToString();
        hintLetterButton.interactable = HasFreeLetter || currentCoinAmount >= revealLetterCost;
        showAnswerButton.interactable = currentCoinAmount >= showAnswerCost ? true : false;
    }
}
