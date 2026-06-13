using UnityEngine;

[CreateAssetMenu(fileName ="Level", menuName = "Civilization Word Game/Level Data")]

//Medeniyetler arası kelime oyununda her bir seviyenin verilerini tutan ScriptableObject sınıfı
public class LevelData : ScriptableObject
{
    public int levelNumber;
    public CivilizationType civilization;

    [Header("Gizli Cümle / Ana Bulmaca")]
    public string secretPhrase;

    [TextArea]
    public string completionInfo;

    [Header("Sorular")]
    public QuestionData[] questions;

    [Header("Ödül")]
    public int goldReward = 50;

    [Header("Tema")]
    public Sprite backgroundSprite;
    public AudioClip ambienceSound;
}