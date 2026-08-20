using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Threading.Tasks;

public class QuestionView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text questionNumberText;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private Transform answerSlotParent;
    [SerializeField] private AnswerSlot answerSlotPrefab;
    [SerializeField] private Sprite selectedBg;
    public AnswerSlot[] slots;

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
        //if(number==1)
        //    ShowBg();
    }

    //public void ShowBg()
    //{
    //    if (selectedBg != null) 
    //        selectedBg.SetActive(true);
    //}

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

        for (int i = 0; i < 8; i++)
        {
            float offset = i % 2 == 0 ? 12f : -12f;
            transform.localPosition = startPos + new Vector3(offset, 0, 0);
            yield return new WaitForSeconds(0.035f);
        }

        transform.localPosition = startPos;
    }
}