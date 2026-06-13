using System.Collections;
using System.Globalization;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Level")]
    [SerializeField] private LevelData currentLevel;

    [Header("UI")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Transform questionViewParent;
    [SerializeField] private QuestionView questionView;
    [SerializeField] private List<QuestionView> currentQuestionViewList;
    [SerializeField] private SecretPhraseView secretPhraseView;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TMP_Text completionInfoText;

    [Header("Effects")]
    [SerializeField] private ParticleSystem correctAnswerEffect;

    public int currentQuestionIndex;
    private string currentInput = "";
    private bool inputLocked;

    private readonly CultureInfo trCulture = new CultureInfo("tr-TR");

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        StartLevel(currentLevel);
    }

    public void StartLevel(LevelData level)
    {
        currentLevel = level;
        currentQuestionIndex = 0;
        currentInput = "";
        inputLocked = false;

        levelText.text = "SEVİYE " + level.levelNumber;
        //levelCompletePanel.SetActive(false);

       // CoinManager.Instance.RefreshGoldUI(goldText);

        secretPhraseView.CreateSecretPhrase(level.secretPhrase);
        LoadCurrentQuestion();
    }
    //Soru panellerini oluşturur ve gösterir
    private void LoadCurrentQuestion()
    {
        if (currentQuestionIndex >= currentLevel.questions.Length)
        {
            CompleteLevel();
            return;
        }
        foreach (Transform child in questionViewParent)
        {
            Destroy(child.gameObject);
        }
        currentQuestionViewList.Clear();
        for (int i = 0; i < currentLevel.questions.Length; i++)
        {
            QuestionData question = currentLevel.questions[i];
            currentInput = "";
            inputLocked = false;
            QuestionView _questionView =Instantiate(questionView,questionViewParent);
           currentQuestionViewList.Add(_questionView);
            _questionView.CreateQuestion(
                i + 1,
                question.question,
                question.answer.Length
            );
        }
        
    }

    public void OnKeyboardLetterPressed(string letter)
    {
        if (inputLocked) return;

        QuestionData question = currentLevel.questions[currentQuestionIndex];

        if (currentInput.Length >= question.answer.Length)
            return;

        currentInput += NormalizeText(letter);
        currentQuestionViewList[currentQuestionIndex].SetSlotLetter(currentInput.Length - 1, letter);

        if (currentInput.Length == question.answer.Length)
        {
            CheckAnswer();
        }
    }

    public void OnBackspacePressed()
    {
        if (inputLocked) return;
        if (currentInput.Length <= 0) return;

        int lastIndex = currentInput.Length - 1;
        currentInput = currentInput.Substring(0, lastIndex);
        currentQuestionViewList[currentQuestionIndex].ClearSlot(lastIndex);
    }

    private void CheckAnswer()
    {
        QuestionData question = currentLevel.questions[currentQuestionIndex];

        string normalizedInput = NormalizeText(currentInput);
        string normalizedAnswer = NormalizeText(question.answer);

        if (normalizedInput == normalizedAnswer)
        {
            StartCoroutine(CorrectAnswerRoutine(question));
        }
        else
        {
            StartCoroutine(WrongAnswerRoutine());
        }
    }

    private IEnumerator CorrectAnswerRoutine(QuestionData question)
    {
        
        currentInput="";
        currentQuestionViewList[currentQuestionIndex].PlayCorrectAnimation();

        if (correctAnswerEffect != null)
            correctAnswerEffect.Play();

        secretPhraseView.RevealLetters(question.secretRevealIndices);

        yield return new WaitForSeconds(0.7f);

        currentQuestionIndex++;
        if (currentQuestionIndex >= currentLevel.questions.Length)
            inputLocked = true;
        // LoadCurrentQuestion();
    }

    private IEnumerator WrongAnswerRoutine()
    {
        inputLocked = true;

        currentQuestionViewList[currentQuestionIndex].PlayWrongAnimation();

        yield return new WaitForSeconds(0.4f);

        currentInput = "";
        currentQuestionViewList[currentQuestionIndex].ClearAllSlots();

        inputLocked = false;
    }

    private void CompleteLevel()
    {
        inputLocked = true;

        CoinManager.Instance.AddGold(currentLevel.goldReward);
        CoinManager.Instance.RefreshGoldUI(goldText);

        levelCompletePanel.SetActive(true);

        if (completionInfoText != null)
            completionInfoText.text = currentLevel.completionInfo;

        LevelProgressManager.Instance.CompleteLevel(currentLevel.levelNumber);
    }

    public QuestionData GetCurrentQuestion()
    {
        return currentLevel.questions[currentQuestionIndex];
    }

    public void ForceSetInput(string answer)
    {
        currentInput = NormalizeText(answer);
        currentQuestionViewList[currentQuestionIndex].FillAnswer(answer);
        CheckAnswer();
    }

    public string NormalizeText(string value)
    {
        return value
            .Trim()
            .ToUpper(trCulture)
            .Replace(" ", "");
    }
}