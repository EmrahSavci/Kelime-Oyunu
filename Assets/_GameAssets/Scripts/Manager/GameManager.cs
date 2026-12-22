using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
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
    [SerializeField] private TextMeshProUGUI questionText;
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
    [Header("Swipe Keyboard")]
    [SerializeField] private WordSwipeKeyboard swipeKeyboard;
    [SerializeField] private FirstLevelTutorial tutorial;
    private int levelVersion;
    private bool levelCompleted;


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
        if (tutorial) tutorial.gameObject.SetActive(false);
        levelVersion++;
        levelCompleted = false;
        if (swipeKeyboard) swipeKeyboard.CancelSelection();
        CivilizationIndex = _civilizationIndex;
        if(isTestLevel)
            CivilizationLevelIndex = testLevelIndex;
        else
            CivilizationLevelIndex= _civilizationLevelIndex;
        currentLevel = levelDataPool[CivilizationIndex].datas[CivilizationLevelIndex];
        currentCivilizationType = levelDataPool[CivilizationIndex].civilization;
        if (swipeKeyboard && !currentLevel.TryGetKeyboardCounts(out _, out string keyboardError))
        {
            inputLocked = true;
            Debug.LogError($"{currentLevel.name}: {keyboardError}", currentLevel);
            return;
        }
        background.sprite = currentLevel.LevelBackground;
        currentQuestionIndex = 0;
        correctAnswerCount = 0;
        currentInput = "";
        inputLocked = false;

        levelText.text = "Bölüm " + currentLevel.levelNumber;
        civilizationNameText.text=levelDataPool[CivilizationIndex].CivilizationName;
        //levelCompletePanel.SetActive(false);
       // hintText.text = currentLevel.Hint;

       secretSlots.Clear();

        secretPhraseView.CreateSecretPhrase(currentLevel.secretPhrase);
        UpdateQuestionAlignment();
        LoadCurrentQuestion();
        GameArea.gameObject.SetActive(true);
        if (swipeKeyboard && !swipeKeyboard.PrepareLevel(currentLevel))
        {
            inputLocked = true;
            return; // Gecersiz level datasiyla oyunu baslatma.
        }
        levelAnalytics.StartLevel(currentCivilizationType, CivilizationLevelIndex + 1, isTestLevel);
        autoQuestionScroll.ScrollToQuestion(currentQuestionIndex);
        ShowCurrentQuestion();
        TopPanel.Instance.OnGameInInfoPanel?.Invoke(true);
        SoundManager.Instance.PlayMusic(levelDataPool[CivilizationIndex].ambienceSound);
        if (BannerAdManager.Instance != null) BannerAdManager.Instance.ShowBanner();
    }

    private bool IsTutorialLevel => currentCivilizationType == CivilizationType.Egypt && CivilizationLevelIndex == 0;

    private void UpdateQuestionAlignment()
    {
        if (questionViewParent.TryGetComponent<VerticalLayoutGroup>(out var layout))
            layout.childAlignment = IsTutorialLevel ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
    }

    private void ShowCurrentQuestion()
    {
        questionText.text = GetCurrentQuestion().question;
        if (tutorial && swipeKeyboard && IsTutorialLevel)
            tutorial.ShowQuestion(this, swipeKeyboard);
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
            child.gameObject.SetActive(false);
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
            // Yeni sistemde sorular sirayla cevaplanir. Eski satir tiklamasi slotlari temizleyebilir.
            if (swipeKeyboard && _questionView.TryGetComponent<Button>(out var rowButton))
            {
                rowButton.transition = Selectable.Transition.None;
                rowButton.interactable = false;
            }
            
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
        if (swipeKeyboard || inputLocked || index < 0 || index >= currentQuestionViewList.Count) return;
        currentQuestionViewList[currentQuestionIndex].ShowBg(false);
        currentQuestionIndex = index;
        currentInput = "";
        autoQuestionScroll.ScrollToQuestion(currentQuestionIndex);
        questionText.text = currentLevel.questions[currentQuestionIndex].question;
        for (int i = 0; i < currentQuestionViewList.Count; i++)
        {
            currentQuestionViewList[i].CloseAllSlotsEffect();
        }

    }
    public void OnKeyboardLetterPressed(string letter)
    {
        if (swipeKeyboard) return; // Eski klavye icin geriye uyumluluk.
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
        if (swipeKeyboard) return; // Geri surukleme ile son harf kaldirilir.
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
            CorrectAnswerRoutine(question).Forget();
        }
        else
        {
            StartCoroutine(WrongAnswerRoutine());
            Vibration.VibratePeek();
        }
    }

    public bool CanStartSwipe()
    {
        return !inputLocked && !levelCompleted && currentLevel != null &&
            (!tutorial || !tutorial.WaitingForHint) &&
            (!swipeKeyboard || swipeKeyboard.IsReady) &&
            GameArea.activeInHierarchy && currentQuestionViewList != null &&
            currentQuestionIndex >= 0 && currentQuestionIndex < currentQuestionViewList.Count &&
            currentQuestionViewList[currentQuestionIndex] != null &&
            !currentQuestionViewList[currentQuestionIndex].isCompletedQuestion;
    }

    // Parmağın kalktığı anda çağrılır. Yanlış cevaplar üst slotlara hiç yazılmaz.
    public async UniTask SubmitSwipeAnswerAsync(string word, WordSwipeKeyboard keyboard, CancellationToken token)
    {
        if (!CanStartSwipe()) return;
        int myVersion = levelVersion;
        int questionIndex = currentQuestionIndex;
        var question = currentLevel.questions[questionIndex];
        var view = currentQuestionViewList[questionIndex];
        string answer = NormalizeText(question.answer);
        string submitted = NormalizeText(word);
        inputLocked = true;
        currentInput = submitted;
        try
        {
            if (submitted != answer || answer.Length != view.slots.Length)
            {
                await keyboard.ShowWrongAsync(token);
                return;
            }
            await keyboard.FlyLettersAsync(view, answer, token);
            token.ThrowIfCancellationRequested();
            if (myVersion != levelVersion || levelCompleted || !view) return;
            // Uçuş tamamlanmadan gerçek kutulara dokunma; ipuçlarını koru.
            for (int i = 0; i < answer.Length; i++)
                if (!view.slots[i].isHaveLetter && !view.slots[i].isUseHint)
                    view.SetSlotLetter(i, answer[i].ToString());
            keyboard.ClearVisuals();
            await CorrectAnswerRoutine(question);
        }
        finally
        {
            if (myVersion == levelVersion && !levelCompleted && questionIndex == currentQuestionIndex)
            {
                currentInput = "";
                inputLocked = false;
            }
        }
    }

    private async UniTask CorrectAnswerRoutine(QuestionData question)
    {
        int myVersion = levelVersion;
        int index = currentQuestionIndex;
        var view = currentQuestionViewList[index];
        if (view.isCompletedQuestion || levelCompleted) return;
        inputLocked = true;
        // Dogru cevabin tum giris yollari (swipe / ipucu / cevabi goster) burada tuketilir.
        if (swipeKeyboard && !swipeKeyboard.ConsumeAnswer(question.answer, question.keyboardPath))
        {
            Debug.LogError("Klavye sayaclari cevapla uyusmuyor: " + question.answer, this);
            inputLocked = true;
            return;
        }
        currentInput = "";
        try
        {
            // Mevcut QuestionView.PlayCorrectAnimation(int) API'si korunur.
            // Gizli harf olmayan sorularda 0 kullanilir; mevcut level verilerinde
            // en az bir gecerli gizli harf indeksi bulunmasi beklenir.
            int secretIndexForAnimation = 0;
            if (question.secretRevealIndices != null && question.secretRevealIndices.Length > 0)
                secretIndexForAnimation = Mathf.Clamp(question.secretRevealIndices[0], 0, view.slots.Length - 1);
            await view.PlayCorrectAnimation(secretIndexForAnimation);
            if (myVersion != levelVersion || levelCompleted || !view) return;
            if (correctAnswerEffect != null) correctAnswerEffect.Play();
            await UniTask.Delay(100 * view.slots.Length);
            if (myVersion != levelVersion || levelCompleted || !view) return;
            if (question.secretRevealIndices != null)
                foreach (int secretIndex in question.secretRevealIndices)
                    if (secretIndex >= 0 && secretIndex < view.slots.Length && view.slots[secretIndex].isHaveLetter)
                    {
                        view.slots[secretIndex].ChangeColor(view.pinkSlotSprite);
                        view.slots[secretIndex].letterText.color = Color.white;
                    }
            await UniTask.Delay(700);
            if (myVersion != levelVersion || levelCompleted || !view) return;
            view.ShowBg(false);
            correctAnswerCount++;
            if (correctAnswerCount >= currentLevel.questions.Length)
            {
                if (swipeKeyboard && swipeKeyboard.RemainingTotal != 0)
                    Debug.LogError("Level sonunda tum klavye sayaclari sifir olmali.", this);
                CompleteLevel();
                return;
            }
            currentQuestionIndex = Mathf.Min(index + 1, currentLevel.questions.Length - 1);
            ShowCurrentQuestion();
            currentQuestionViewList[currentQuestionIndex].ShowBg(true);
            // Yeni soruda klavye degismez. Kalan sayaclarla devam edilir.
        }
        finally
        {
            if (myVersion == levelVersion && !levelCompleted) inputLocked = false;
        }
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
    private TMP_Text[] GetSecretLetterSources()
    {
        string phrase = currentLevel.secretPhrase;
        var sources = new TMP_Text[phrase.Length];
        for (int q = 0; q < currentLevel.questions.Length && q < currentQuestionViewList.Count; q++)
        {
            var view = currentQuestionViewList[q];
            var indices = currentLevel.questions[q].secretRevealIndices;
            if (!view || view.slots == null || indices == null) continue;

            foreach (int index in indices)
            {
                if (index < 0 || index >= view.slots.Length) continue;
                var slot = view.slots[index];
                if (slot == null || !slot.isHaveLetter || !slot.letterText) continue;
                var source = slot.letterText;
                if (Array.IndexOf(sources, source) >= 0) continue;

                // Cevap sırası gizli kelime sırasından farklı olabilir.
                string letter = LevelData.NormalizeKeyboardText(source.text);
                for (int i = 0; i < phrase.Length; i++)
                {
                    if (sources[i] || char.IsWhiteSpace(phrase[i])) continue;
                    if (LevelData.NormalizeKeyboardText(phrase[i].ToString()) != letter) continue;
                    sources[i] = source;
                    break;
                }
            }
        }
        return sources;
    }

    public async void CompleteLevel()
    {
        if (levelCompleted) return;
        levelCompleted = true;
        if (tutorial) tutorial.gameObject.SetActive(false);
        if (swipeKeyboard) swipeKeyboard.CancelSelection();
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

        string title =
            levelDataPool[CivilizationIndex]
            .civilization
            .ToString()+" . Bölüm "+currentLevel.levelNumber;
        int completedVersion = levelVersion;
        const float revealDuration = 3f;
        using (var flight = levelCompletePanel.PrepareSecretWord(currentLevel.secretPhrase, GetSecretLetterSources()))
        {
            float elapsed = 0f;
            while (elapsed < revealDuration)
            {
                flight.Sample(elapsed / revealDuration);
                await UniTask.Yield(PlayerLoopTiming.Update);
                if (!this || completedVersion != levelVersion || !levelCompleted || !levelCompletePanel) return;
                elapsed += Time.deltaTime;
            }
        }

        levelCompletePanel.Init(
            title,
            currentLevel.goldReward,
            currentLevel.littleDescription,
            currentLevel.completionInfo,
            currentLevel.secretPhrasePicture
            
        );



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
        if (inputLocked || levelCompleted || (swipeKeyboard && (swipeKeyboard.IsBusy || !CanStartSwipe())) || currentQuestionViewList[currentQuestionIndex].isCompletedQuestion) return;
        currentInput = NormalizeText(answer);
        if (swipeKeyboard)
        {
            var view = currentQuestionViewList[currentQuestionIndex];
            if (currentInput != NormalizeText(GetCurrentQuestion().answer) || currentInput.Length != view.slots.Length) return;
            for (int i = 0; i < currentInput.Length; i++)
                if (!view.slots[i].isHaveLetter && !view.slots[i].isUseHint)
                    view.SetSlotLetter(i, currentInput[i].ToString());
        }
        else currentQuestionViewList[currentQuestionIndex].FillAnswer(answer);
        SoundManager.Instance.PlayshowAnswerClick();
        CheckAnswer();
    }
    public void AddRandomLetter()
    {
        if (inputLocked || levelCompleted || (swipeKeyboard && (swipeKeyboard.IsBusy || !CanStartSwipe())))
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
        return LevelData.NormalizeKeyboardText(value);
    }
}
