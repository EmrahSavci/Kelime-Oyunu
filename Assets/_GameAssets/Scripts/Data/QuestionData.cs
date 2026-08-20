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
}