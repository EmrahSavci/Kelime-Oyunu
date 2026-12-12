using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization;

[CreateAssetMenu(fileName ="Level", menuName = "Civilization Word Game/Level Data")]

//Medeniyetler arası kelime oyununda her bir seviyenin verilerini tutan ScriptableObject sınıfı
public class LevelData : ScriptableObject
{
    public int levelNumber;

    public Sprite LevelBackground;
    [Header("Gizli Cümle / Ana Bulmaca")] 
    public string secretPhrase;
    
    [TextArea]
    public string completionInfo;
    public Sprite secretPhrasePicture;
    public string littleDescription;
    [Header("Sorular")]
    public QuestionData[] questions;

    [Header("Ortak 3x3 klavye - soldan saga, yukaridan asagiya")]
    public string[] keyboardLetters = new string[9];

    private static readonly CultureInfo Turkish = new CultureInfo("tr-TR");
    public static string NormalizeKeyboardText(string text)
    {
        return (text ?? "").Trim().ToUpper(Turkish).Replace(" ", "");
    }

    // Her kutu farkli bir harftir. Bu tasarimda bir cevap icinde tekrar yoktur.
    // Her cevabin yatay/dikey komsu kutulardan olustugunu da dogrular.
    // Sayaclar asset'e yazilmaz; her level baslangicinda yeniden hesaplanir.
    public bool TryGetKeyboardCounts(out int[] counts, out string error)
    {
        counts = new int[9];
        error = "";
        if (keyboardLetters == null || keyboardLetters.Length != 9)
        { error = "Tam 9 klavye harfi gerekli."; return false; }
        var positions = new Dictionary<char, int>();
        const string alphabet = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ";
        for (int i = 0; i < 9; i++)
        {
            string letter = NormalizeKeyboardText(keyboardLetters[i]);
            if (letter.Length != 1 || alphabet.IndexOf(letter[0]) < 0 || positions.ContainsKey(letter[0]))
            { error = $"Kutu {i + 1}: tek ve benzersiz Turkce harf gerekli."; return false; }
            positions.Add(letter[0], i);
        }
        if (questions == null || questions.Length == 0)
        { error = "Soru tanimlanmamis."; return false; }
        for (int q = 0; q < questions.Length; q++)
        {
            string answer = NormalizeKeyboardText(questions[q].answer);
            if (answer.Length < 3 || answer.Length > 9)
            { error = $"Soru {q + 1}: cevap 3-9 harf olmali."; return false; }
            var used = new HashSet<int>();
            int previous = -1;
            foreach (char letter in answer)
            {
                if (!positions.TryGetValue(letter, out int index) || !used.Add(index))
                { error = $"Soru {q + 1} ({answer}): harf eksik veya ayni kutu tekrar kullaniliyor."; return false; }
                if (previous >= 0 && Math.Abs(previous / 3 - index / 3) + Math.Abs(previous % 3 - index % 3) != 1)
                { error = $"Soru {q + 1} ({answer}): {previous + 1} ve {index + 1} komsu degil."; return false; }
                counts[index]++;
                previous = index;
            }
        }
        for (int i = 0; i < 9; i++)
            if (counts[i] == 0)
            { error = $"Kutu {i + 1} ({keyboardLetters[i]}) hic kullanilmiyor."; return false; }
        return true;
    }

    [ContextMenu("Klavye dizilimini ve sayaclari kontrol et")]
    private void ValidateKeyboard()
    {
        if (TryGetKeyboardCounts(out int[] counts, out string error))
            Debug.Log($"{name}: gecerli klavye. Sayaclar: {string.Join(", ", counts)}", this);
        else Debug.LogError($"{name}: {error}", this);
    }

    [Header("Ödül")]
    public int goldReward = 50;

    
}