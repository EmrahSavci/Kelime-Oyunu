using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private readonly LevelAnalytics levelAnalytics = new LevelAnalytics(); // Başlanan levelın GA olaylarını ve tek seferlik tamamlanmasını takip eder.
    [Header("Level")]
    [SerializeField] private GameObject GameArea;
    [SerializeField] private List<LevelDataPool> levelDataPool;
    [SerializeField] private LevelData currentLevel;
    public CivilizationType currentCivilizationType;
    [Header("UI")]
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private TMP_Text civilizationNameText;
    [SerializeField] private Transform questionViewParent;
    [SerializeField] private QuestionView questionView;
   public List<QuestionView> currentQuestionViewList;
    [SerializeField] private SecretPhraseView secretPhraseView;
    public List<SecretSlot> secretSlots;
    [SerializeField] private LevelCompletePanel levelCompletePanel;
    [SerializeField] private TMP_Text completionInfoText;
    [SerializeField] private AutoQuestionScroll autoQuestionScroll;

    [SerializeField] private CivilizationCompletePanel civilizationCompletePanel;
    [Header("Effects")]
    [SerializeField] private ParticleSystem correctAnswerEffect;

    public int CivilizationIndex = 0;
    public int CivilizationLevelIndex = 0;
    public int currentQuestionIndex;
    public int correctAnswerCount = 0;
    public string currentInput = "";
    public bool inputLocked;

    public bool isNewCivilizationOpen;
    public bool isTestLevel = false;
    public int testLevelIndex = 0;
    public int interstitialAdsShowCount = 0;
    
    [SerializeField] private int interstitialMaxAdsShowCount = 2;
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
        LevelAnalytics.Initialize(); // Oyun açılışında platform ayarlarındaki GameAnalytics SDK oturumunu başlatır.
    }

    public void StartLevel(int _civilizationIndex,int _civilizationLevelIndex)
    {
        CivilizationIndex = _civilizationIndex;
        if(isTestLevel)
            CivilizationLevelIndex = testLevelIndex;
        else
            CivilizationLevelIndex= _civilizationLevelIndex;
        currentLevel = levelDataPool[CivilizationIndex].datas[CivilizationLevelIndex];
        currentCivilizationType = levelDataPool[CivilizationIndex].civilization;
        background.sprite = levelDataPool[CivilizationIndex].backgroundSprite;
        currentQuestionIndex = 0;
        correctAnswerCount = 0;
        currentInput = "";
        inputLocked = false;

        levelText.text = "SEVİYE " + currentLevel.levelNumber;
        civilizationNameText.text=levelDataPool[CivilizationIndex].CivilizationName;
        //levelCompletePanel.SetActive(false);
       // hintText.text = currentLevel.Hint;

       secretSlots.Clear();

        secretPhraseView.CreateSecretPhrase(currentLevel.secretPhrase);
        levelAnalytics.StartLevel(currentCivilizationType, CivilizationLevelIndex + 1, isTestLevel); // Açılan medeniyetin 1 tabanlı level numarası için GA Start olayını kaydeder.
        LoadCurrentQuestion();
        GameArea.gameObject.SetActive(true);
        autoQuestionScroll.ScrollToQuestion(currentQuestionIndex);

        TopPanel.Instance.OnGameInInfoPanel?.Invoke(true);
        SoundManager.Instance.PlayMusic(levelDataPool[CivilizationIndex].ambienceSound);
        BannerAdManager.Instance.ShowBanner();
    }
    //Soru panellerini oluşturur ve gösterir
    private void LoadCurrentQuestion()
    {
        if (correctAnswerCount >= currentLevel.questions.Length)
        {
            CompleteLevel();
            return;
        }
        foreach (Transform child in questionViewParent)
        {
            Destroy(child.gameObject);
        }
        autoQuestionScroll.questionItems.Clear();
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
            autoQuestionScroll.questionItems.Add(_questionView.GetComponent<RectTransform>());
            
        }
        
    }
   public void NextQuestion()
    {
        if(!isNewCivilizationOpen)
        StartLevel(CivilizationIndex, CivilizationLevelIndex);
        else
        {
            isNewCivilizationOpen = false;
            civilizationCompletePanel.gameObject.SetActive(true);
            civilizationCompletePanel.ShowCivilizationCompletePanel(levelDataPool[CivilizationIndex - 1].civilization);
        }
    }
    public void SelectQuestionPanel(int index)
    {
        currentQuestionViewList[currentQuestionIndex].ShowBg(false);
        currentQuestionIndex = index;
        currentInput = "";
        autoQuestionScroll.ScrollToQuestion(currentQuestionIndex);

        for (int i = 0; i < currentQuestionViewList.Count; i++)
        {
            currentQuestionViewList[i].CloseAllSlotsEffect();
        }

    }
    public void OnKeyboardLetterPressed(string letter)
    {
        if (inputLocked)
            return;

        Vibration.VibratePop();

        QuestionView currentView =
            currentQuestionViewList[currentQuestionIndex];

        // Soldan başlayarak ilk boş slotu bul.
        int emptySlotIndex =
            currentView.GetFirstEmptySlotIndex();

        // Boş slot kalmadıysa cevabı kontrol et.
        if (emptySlotIndex == -1)
        {
            if (currentView.AreAllSlotsFilled())
            {
                CheckAnswer();
            }

            return;
        }

        string normalizedLetter =
            NormalizeText(letter);

        // Harfi doğrudan ilk boş slota yaz.
        currentView.SetSlotLetter(
            emptySlotIndex,
            normalizedLetter
        );

        // currentInput artık slotların gerçek sırasından oluşturuluyor.
        currentInput =
            currentView.GetCurrentAnswer();

        // Bütün kutular dolduysa cevabı kontrol et.
        if (currentView.AreAllSlotsFilled())
        {
            CheckAnswer();
        }
    }

    public void OnBackspacePressed()
    {
        if (inputLocked)
            return;

        QuestionView currentView =
            currentQuestionViewList[currentQuestionIndex];

        // Kullanıcının doldurduğu en sağdaki slot.
        // Hint slotları atlanır.
        int lastIndex =
            currentView.GetLastEditableFilledSlotIndex();

        if (lastIndex == -1)
            return;

        currentView.ClearSlot(lastIndex);

        currentInput =
            currentView.GetCurrentAnswer();
    }

    private void CheckAnswer()
    {

        QuestionData question =
        currentLevel.questions[currentQuestionIndex];

        QuestionView currentView =
            currentQuestionViewList[currentQuestionIndex];

        // Bütün slotlar dolmadan cevap kontrol edilmesin.
        if (!currentView.AreAllSlotsFilled())
            return;

        currentInput =
            currentView.GetCurrentAnswer();

        string normalizedInput =
            NormalizeText(currentInput);

        string normalizedAnswer =
            NormalizeText(question.answer);

        if (normalizedInput == normalizedAnswer)
        {
            CorrectAnswerRoutine(question);
        }
        else
        {
            StartCoroutine(WrongAnswerRoutine());
            Vibration.VibratePeek();
        }
    }

    private async void CorrectAnswerRoutine(QuestionData question)
    {
        if (currentQuestionViewList[currentQuestionIndex].isCompletedQuestion)
            return;
        inputLocked = true;
        currentInput ="";
       await currentQuestionViewList[currentQuestionIndex].PlayCorrectAnimation();

        if (correctAnswerEffect != null)
            correctAnswerEffect.Play();

        for (int i = 0; i < question.secretRevealIndices.Length;)
        {
            SecretKeyAnimation.Instance.SpawnSecretLetterBox(
    question.answer[question.secretRevealIndices[i]].ToString(),
    currentQuestionViewList[currentQuestionIndex].slots[question.secretRevealIndices[i]].RectTransform,
    GetSecretBoxIndex(question.answer[question.secretRevealIndices[i]].ToString()),
    () =>
    {
        secretSlots[GetSecretBoxIndex(question.answer[question.secretRevealIndices[i]].ToString())].Reveal();
        i++;
    });
            await UniTask.Delay(1000);
        }
        

        //secretPhraseView.RevealLetters(question.secretRevealIndices);

        await UniTask.Delay(700);
        inputLocked = false;
        currentQuestionViewList[currentQuestionIndex].ShowBg(false);

        currentQuestionIndex++;
        if (currentQuestionIndex >= currentLevel.questions.Length)
            currentQuestionIndex = currentLevel.questions.Length - 1;

            correctAnswerCount++;
        if (correctAnswerCount >= currentLevel.questions.Length)
            inputLocked = true;
        else
            currentQuestionViewList[currentQuestionIndex].ShowBg(true);

        //autoQuestionScroll.ScrollToQuestion(currentQuestionIndex);

       
        if(correctAnswerCount >= currentLevel.questions.Length)
            CompleteLevel();
        
            
    }
    int GetSecretBoxIndex(string letter)
    {
        for(int i=0;i<currentLevel.secretPhrase.Length;i++)
        {
            if(currentLevel.secretPhrase[i].ToString().ToUpper(trCulture) == letter.ToUpper(trCulture) && secretSlots[i].IsRevealed==false)
            {
                return i;
                
            }
        }
        return 0;
    }
    private IEnumerator WrongAnswerRoutine()
    {
        inputLocked = true;

        
        currentQuestionViewList[currentQuestionIndex].PlayWrongAnimation();
        SoundManager.Instance.PlayError();
        yield return new WaitForSeconds(0.4f);

        currentInput = "";
        currentQuestionViewList[currentQuestionIndex].ClearAllSlots();

        inputLocked = false;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
            CompleteLevel();
    }
    public void CompleteLevel()
    {
        levelAnalytics.CompleteLevel(); // Medeniyet ve level indeksleri ilerletilmeden GA Complete olayını yalnızca bir kez kaydeder.
        inputLocked = true;

        interstitialAdsShowCount++;

        if (BannerAdManager.Instance != null)
        {
            BannerAdManager.Instance.HideBanner();
        }

        if (InterstitialAdManager.Instance != null &&
            interstitialAdsShowCount >= interstitialMaxAdsShowCount)
        {
            InterstitialAdManager.Instance.ShowAd();

            interstitialAdsShowCount = 0;
        }

        // Level Complete panel
        levelCompletePanel.Init(
            currentLevel.goldReward,
            currentLevel.secretPhrase,
            currentLevel.littleDescription,
            currentLevel.completionInfo,
            currentLevel.secretPhrasePicture,
            levelDataPool[CivilizationIndex].TreasureDiscoveryPicture,
            levelDataPool[CivilizationIndex].treasureDiscoveryText
        );

        levelCompletePanel.gameObject.SetActive(true);


        // ---------------------------------------------------
        // CURRENT CIVILIZATION SAVE
        // ---------------------------------------------------

        string currentCivilizationName =
            levelDataPool[CivilizationIndex]
            .civilization
            .ToString();

        // Leveli HER ZAMAN kaydet.
        // 10. level de burada kaydedilecek.
        LevelProgressManager.Instance.CompleteLevel(
            currentLevel.levelNumber,
            currentCivilizationName
        );


        // ---------------------------------------------------
        // NEXT LEVEL CONTROL
        // ---------------------------------------------------

        int nextLevelIndex =
            CivilizationLevelIndex + 1;

        bool hasNextLevel =
            nextLevelIndex <
            levelDataPool[CivilizationIndex].datas.Count;


        if (hasNextLevel)
        {
            // Aynı medeniyette sonraki level.
            CivilizationLevelIndex =
                nextLevelIndex;

            Debug.Log(
                currentCivilizationName +
                " sonraki level: " +
                (CivilizationLevelIndex + 1)
            );

            return;
        }


        // ---------------------------------------------------
        // CIVILIZATION COMPLETED
        // ---------------------------------------------------

        Debug.Log(
            currentCivilizationName +
            " medeniyetinin tüm bölümleri tamamlandı."
        );


        int nextCivilizationIndex =
            CivilizationIndex + 1;


        // Başka medeniyet var mı?
        if (nextCivilizationIndex <
            levelDataPool.Count)
        {
            CivilizationIndex =
                nextCivilizationIndex;

            // ÇOK ÖNEMLİ:
            // Yeni medeniyet Level 1'den başlamalı.
            CivilizationLevelIndex = 0;


            string nextCivilizationName =
                levelDataPool[CivilizationIndex]
                .civilization
                .ToString();


            LevelProgressManager.Instance
                .NextCivilization(
                    CivilizationIndex,
                    nextCivilizationName
                );


            Debug.Log(
                "Yeni medeniyete geçildi: " +
                nextCivilizationName +
                " Level 1"
               
            );
            isNewCivilizationOpen = true;
            PlayerPrefs.SetInt("CurrentDiscoveryIndex", 0);
        }
        else
        {
            Debug.Log(
                "Oyundaki tüm medeniyetler tamamlandı."
            );
        }
    }

    public QuestionData GetCurrentQuestion()
    {
        return currentLevel.questions[currentQuestionIndex];
    }

    public void ForceSetInput(string answer)
    {
        if (inputLocked || currentQuestionViewList[currentQuestionIndex].isCompletedQuestion) return;
        currentInput = NormalizeText(answer);
        currentQuestionViewList[currentQuestionIndex].FillAnswer(answer);
        SoundManager.Instance.PlayshowAnswerClick();
        CheckAnswer();
    }
    public void AddRandomLetter()
    {
        if (inputLocked)
            return;

        Vibration.VibratePop();

        QuestionData question =
            currentLevel.questions[currentQuestionIndex];

        QuestionView currentView =
            currentQuestionViewList[currentQuestionIndex];

        List<int> emptyIndices =
            new List<int>();


        // Gerçek slotlara bakıyoruz.
        for (int i = 0; i < currentView.slots.Length; i++)
        {
            AnswerSlot slot =
                currentView.slots[i];

            if (!slot.isHaveLetter &&
                !slot.isUseHint)
            {
                emptyIndices.Add(i);
            }
        }


        if (emptyIndices.Count == 0)
            return;


        // Rastgele BOŞ slot seç.
        int randomIndex =
            emptyIndices[
                Random.Range(
                    0,
                    emptyIndices.Count
                )
            ];


        string letterToAdd =
            question.answer[randomIndex]
            .ToString();


        // Harfi slota yaz.
        currentView.SetSlotLetter(
            randomIndex,
            letterToAdd
        );


        // Bu slot artık hint slotu.
        currentView.slots[randomIndex]
            .isUseHint = true;


        // Flow effect tekrar hesaplanır.
        // Rastgele açılan slotun sonrasına değil,
        // ilk boş slota gider.
        currentView.RefreshFlowEffect();


        currentInput =
            currentView.GetCurrentAnswer();

        SoundManager.Instance.PlayOpenLetter();
        // Hint son boş kutuyu da doldurduysa
        // cevap tamamlanmış olabilir.
        if (currentView.AreAllSlotsFilled())
        {
            CheckAnswer();
        }
    }
    public string NormalizeText(string value)
    {
        return value
            .Trim()
            .ToUpper(trCulture)
            .Replace(" ", "");
    }
}