using UnityEngine;
using UnityEngine.UI;

public class SecretPhraseView : MonoBehaviour
{
    [SerializeField] private Transform slotParent;
    [SerializeField] private SecretSlot secretSlotPrefab;
    [SerializeField] private HorizontalLayoutGroup horizontalLayout;
    private string secretPhrase;
    private SecretSlot[] slots;

    public void CreateSecretPhrase(string phrase)
    {
        secretPhrase = phrase.ToUpper(new System.Globalization.CultureInfo("tr-TR"));

        ClearOldSlots();

        slots = new SecretSlot[secretPhrase.Length];
        //if(slots.Length >8)
        //{
        //    horizontalLayout.childControlWidth = true;
        //    horizontalLayout.childForceExpandWidth = true;
        //}
        //else
        //{
        //    horizontalLayout.childControlWidth = false;
        //    horizontalLayout.childForceExpandWidth = false;
        //}
            
        for (int i = 0; i < secretPhrase.Length; i++)
        {
            SecretSlot slot = Instantiate(secretSlotPrefab, slotParent);

            char character = secretPhrase[i];

            if (character == ' ')
            {
                slot.SetAsSpace();
            }
            else
            {
                slot.HideLetter(character.ToString());
            }

            slots[i] = slot;
            GameManager.Instance.secretSlots.Add(slot);
        }
    }

    public void RevealLetters(int[] indices)
    {
        if (indices == null) return;

        foreach (int index in indices)
        {
            if (index < 0 || index >= slots.Length) continue;

            
            slots[index].Reveal();
        }
    }

    private void ClearOldSlots()
    {
        for (int i = slotParent.childCount - 1; i >= 0; i--)
        {
            Destroy(slotParent.GetChild(i).gameObject);
        }
    }

    public bool IsFullyRevealed()
    {
        foreach (SecretSlot slot in slots)
        {
            if (!slot.IsRevealed && !slot.IsSpace)
                return false;
        }

        return true;
    }
}