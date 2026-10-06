
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Civilization", menuName = "Civilization Word Game/Civilization", order = 1)]
public class LevelDataPool : ScriptableObject
{
    public List<LevelData> datas;

    public string CivilizationName;
    public CivilizationType civilization;

    [Header("Tema")]
    public Sprite backgroundSprite;
    public Sprite TreasureDiscoveryPicture;
    public string treasureDiscoveryText;
    public AudioClip ambienceSound;
}
