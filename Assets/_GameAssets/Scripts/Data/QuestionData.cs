using System;
using UnityEngine;

[Serializable]
public class QuestionData
{
    [TextArea]
    public string question;

    public string answer;
    
    [Header("Gizli cümlede açılacak indexler")]
    public int[] secretRevealIndices;

    [Tooltip("Aynı harf birden fazla tuştaysa cevabın tuş sırası. Sol üst 0, soldan sağa ve yukarıdan aşağıya. Benzersiz harflerde boş bırakılabilir.")]
    public int[] keyboardPath;
}
