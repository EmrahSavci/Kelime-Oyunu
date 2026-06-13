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

    private AnswerSlot[] slots;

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
    }

    private void ClearOldSlots()
    {
        for (int i = answerSlotParent.childCount - 1; i >= 0; i--)
        {
            Destroy(answerSlotParent.GetChild(i).gameObject);
        }
    }

    public void SetSlotLetter(int index, string letter)
    {
        if (index < 0 || index >= slots.Length) return;
        slots[index].SetLetter(letter);
    }

    public void ClearSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return;
        slots[index].SetLetter("");
    }

    public void ClearAllSlots()
    {
        foreach (AnswerSlot slot in slots)
        {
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
        foreach (AnswerSlot slot in slots)
        {
            slot.PlaySparkEffect();
        }
       
        StartCoroutine(ScaleRoutine(1.15f));
    }

    public void PlayWrongAnimation()
    {
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ScaleRoutine(float targetScale)
    {
        foreach (AnswerSlot slot in slots)
        {
            slot.ScaleAnimation(1.2f);
            yield return new WaitForSeconds(0.1f);
        }


       
        //transform.localScale = Vector3.one * targetScale;
        
        // transform.localScale = Vector3.one;
        foreach (AnswerSlot slot in slots)
        {
            slot.ScaleAnimation(1f);
            yield return new WaitForSeconds(0.1f);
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