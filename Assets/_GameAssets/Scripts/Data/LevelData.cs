using UnityEngine;

[CreateAssetMenu(fileName ="Level", menuName = "Civilization Word Game/Level Data")]

//Medeniyetler arası kelime oyununda her bir seviyenin verilerini tutan ScriptableObject sınıfı
public class LevelData : ScriptableObject
{
    public int levelNumber;
    

    [Header("Gizli Cümle / Ana Bulmaca")] 
    public string secretPhrase;
    
    [TextArea]
    public string completionInfo;
    public Sprite secretPhrasePicture;
    public string littleDescription;
    [Header("Sorular")]
    public QuestionData[] questions;

    [Header("Ödül")]
    public int goldReward = 50;

    
}