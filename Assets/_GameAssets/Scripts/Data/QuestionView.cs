using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Threading.Tasks;

public class QuestionView : MonoBehaviour
{
    Button questionButton;
    bool isCompletedQuestion = false;
    [Header("UI")]
    [SerializeField] private TMP_Text questionNumberText;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private Transform answerSlotParent;
    [SerializeField] private AnswerSlot answerSlotPrefab;
    [SerializeField] private Sprite selectedBg;
    [SerializeField] private GameObject background;

    [SerializeField] private Image numberBg;
    [SerializeField] private Sprite orangeNumberBg;
    [SerializeField] private Sprite currentNumberBg;
    public AnswerSlot[] slots;

    [Header("Letter Box Colors")]
    [SerializeField] private Color greenColor;
    [SerializeField] private Color redColor;
    [SerializeField] private Color orangeColor;
    [SerializeField] private Color completeColor;
    void Start()
    {
        questionButton=GetComponent<Button>();
        questionButton.onClick.AddListener(SelectQuestion);
    }
    void SelectQuestion()
    {
        if (isCompletedQuestion)
            return;

        int index = transform.GetSiblingIndex();
        GameManager.Instance.SelectQuestionPanel(index);
        ClearAllSlots();
        ShowBg(true);
       
    }
    public void CreateQuestion(int number, string question, int answerLength)
    {
        questionNumberText.text = number.ToString();
        questionText.text = question;

       // ClearOldSlots();

        slots = new AnswerSlot[answerLength];

        for (int i = 0; i < answerLength; i++)
        {
            AnswerSlot slot = Instantiate(answerSlotPrefab, answerSlotParent);
            slot.SetLetter("");
            slots[i] = slot;
        }
        if (number == 1)
            ShowBg(true);
    }

    public void ShowBg(bool enable)
    {
        background.SetActive(enable);
        if (enable)
        {
            numberBg.sprite = orangeNumberBg;
            numberBg.color = orangeColor;
            slots[0].ShowFlowEffect(true);
            LeanTween.scale(numberBg.gameObject, Vector3.one * 1.1f, 0.5f).setEaseLinear().setLoopPingPong();
        }
        else
        {
            numberBg.sprite = currentNumberBg;
            numberBg.color = Color.white;
            LeanTween.cancel(numberBg.gameObject);
            numberBg.transform.localScale = Vector3.one;
        }
    }
    public void SetSlotLetter(int index, string letter)
    {
        if (index < 0 || index >= slots.Length) return;

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].ShowFlowEffect(false);
        }
        slots[index].SetLetter(letter);
        if (index < slots.Length-1)
            slots[index+1].ShowFlowEffect(true);
    }

    public void ClearSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return;
        slots[index].isHaveLetter = false;
        slots[index].SetLetter("");
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].ShowFlowEffect(false);
        }
        if (index >= 0)
            slots[index].ShowFlowEffect(true);
    }

    public void ClearAllSlots()
    {
        foreach (AnswerSlot slot in slots)
        {
            slot.isHaveLetter = false;
            slot.SetLetter("");
            
        }
    }

    public void FillAnswer(string answer)
    {
        ClearAllSlots();

        for (int i = 0; i < answer.Length && i < slots.Length; i++)
        {
            slots[i].SetLetter(answer[i].ToString());
        }
        
    }

    public async Task PlayCorrectAnimation()
    {
        isCompletedQuestion = true;
        questionButton.interactable = false;
       SoundManager.Instance.PlaySuccess();
        StartCoroutine(ScaleRoutine(1.15f));
    }

    public void PlayWrongAnimation()
    {
        SoundManager.Instance.PlayError();
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ScaleRoutine(float targetScale)
    {
        foreach (AnswerSlot slot in slots)
        {
            slot.ScaleAnimation(1.2f);
            slot.PlaySparkEffect();
            slot.ChangeColor(greenColor,35);
            slot.ShowFlowEffect(false);
            yield return new WaitForSeconds(0.1f);
        }


       
        //transform.localScale = Vector3.one * targetScale;
        
        // transform.localScale = Vector3.one;
        foreach (AnswerSlot slot in slots)
        {
            slot.StopSparkEffect();
            slot.ScaleAnimation(1f);
            yield return new WaitForSeconds(0.1f);
        }
       // selectedBg.gameObject.SetActive(false);
       for (int i = 0;i < slots.Length;i++)
        {
            // slots[i].GetComponent<Image>().sprite = selectedBg;
            slots[i].GetComponent<Image>().color = completeColor;
        }
    }

    private IEnumerator ShakeRoutine()
    {
        Vector3 startPos = transform.localPosition;
        foreach (AnswerSlot slot in slots)
        {
            
            slot.ChangeColor(redColor,35);
            slot.ShowFlowEffect(false);
            slot.SetLetter("");
        }
        for (int i = 0; i < 8; i++)
        {
            float offset = i % 2 == 0 ? 12f : -12f;
            transform.localPosition = startPos + new Vector3(offset, 0, 0);
            yield return new WaitForSeconds(0.035f);
        }

        transform.localPosition = startPos;
    }
    public void CloseAllSlotsEffect()
    {
       
        foreach (AnswerSlot slot in slots)
        {
            slot.ShowFlowEffect(false);
           
        }
    }
}