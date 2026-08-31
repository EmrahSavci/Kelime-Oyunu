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
    public AnswerSlot[] slots;

    [Header("Letter Box Colors")]
    [SerializeField] private Color greenColor;
    [SerializeField] private Color redColor;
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
    }

    public void SetSlotLetter(int index, string letter)
    {
        if (index < 0 || index >= slots.Length) return;
        slots[index].SetLetter(letter);
    }

    public void ClearSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return;
        slots[index].isHaveLetter = false;
        slots[index].SetLetter("");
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
            slots[i].GetComponent<Image>().sprite = selectedBg;
        }
    }

    private IEnumerator ShakeRoutine()
    {
        Vector3 startPos = transform.localPosition;
        foreach (AnswerSlot slot in slots)
        {
            
            slot.ChangeColor(redColor,35);
            
        }
        for (int i = 0; i < 8; i++)
        {
            float offset = i % 2 == 0 ? 12f : -12f;
            transform.localPosition = startPos + new Vector3(offset, 0, 0);
            yield return new WaitForSeconds(0.035f);
        }

        transform.localPosition = startPos;
    }
}