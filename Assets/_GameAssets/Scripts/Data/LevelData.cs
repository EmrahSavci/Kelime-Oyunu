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

    [Header("Ortak klavye - soldan saga, yukaridan asagiya")]
    [Min(1)] public int keyboardRows = 3;
    [Min(1)] public int keyboardColumns = 3;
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
        counts = Array.Empty<int>();
        error = "";
        const string alphabet = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ";
        long total = (long)keyboardRows * keyboardColumns;
        if (keyboardRows < 1 || keyboardColumns < 1 || total > alphabet.Length)
        { error = "Klavye boyutu pozitif olmali ve benzersiz harf sayisi 29'u asmamalidir."; return false; }
        int keyCount = (int)total;
        if (keyboardLetters == null || keyboardLetters.Length != keyCount)
        { error = $"{keyboardRows}x{keyboardColumns} icin tam {keyCount} klavye harfi gerekli."; return false; }
        counts = new int[keyCount];
        var positions = new Dictionary<char, int>();
        bool usePaths = questions != null && Array.Exists(questions, item => item?.keyboardPath?.Length > 0);
        for (int i = 0; i < keyCount; i++)
        {
            string letter = NormalizeKeyboardText(keyboardLetters[i]);
            if (letter.Length != 1 || alphabet.IndexOf(letter[0]) < 0 || (!usePaths && positions.ContainsKey(letter[0])))
            { error = $"Kutu {i + 1}: tek ve benzersiz Turkce harf gerekli."; return false; }
            if (!usePaths) positions.Add(letter[0], i);
        }
        if (questions == null || questions.Length == 0)
        { error = "Soru tanimlanmamis."; return false; }
        for (int q = 0; q < questions.Length; q++)
        {
            string answer = NormalizeKeyboardText(questions[q].answer);
            if (answer.Length < 3 || answer.Length > keyCount)
            { error = $"Soru {q + 1}: cevap 3-{keyCount} harf olmali."; return false; }
            var used = new HashSet<int>();
            int previous = -1;
            int[] path = questions[q].keyboardPath;
            if (usePaths && (path == null || path.Length != answer.Length))
            { error = $"Soru {q + 1} ({answer}): her harf için bir tuş indeksi gerekli."; return false; }
            for (int j = 0; j < answer.Length; j++)
            {
                int index;
                if (usePaths)
                {
                    index = path[j];
                    if (index < 0 || index >= keyCount || NormalizeKeyboardText(keyboardLetters[index])[0] != answer[j])
                    { error = $"Soru {q + 1} ({answer}): {j + 1}. harfin tuşu hatalı."; return false; }
                }
                else if (!positions.TryGetValue(answer[j], out index))
                { error = $"Soru {q + 1} ({answer}): {answer[j]} harfi klavyede yok."; return false; }
                if (!used.Add(index))
                { error = $"Soru {q + 1} ({answer}): harf eksik veya ayni kutu tekrar kullaniliyor."; return false; }
                if (previous >= 0 && Math.Abs(previous / keyboardColumns - index / keyboardColumns) + Math.Abs(previous % keyboardColumns - index % keyboardColumns) != 1)
                { error = $"Soru {q + 1} ({answer}): {previous + 1} ve {index + 1} komsu degil."; return false; }
                counts[index]++;
                previous = index;
            }
        }
        for (int i = 0; i < keyCount; i++)
            if (counts[i] == 0)
            { error = $"Kutu {i + 1} ({keyboardLetters[i]}) hic kullanilmiyor."; return false; }
        return true;
    }

    [ContextMenu("Klavye dizilimini ve sayaclari kontrol et")]
    private void ValidateKeyboard()
    {
        if (TryGetKeyboardCounts(out int[] counts, out string error))
            Debug.Log($"{name}: gecerli {keyboardRows}x{keyboardColumns} klavye. Sayaclar: {string.Join(", ", counts)}", this);
        else Debug.LogError($"{name}: {error}", this);
    }

    [Header("Ödül")]
    public int goldReward = 50;

    
}
