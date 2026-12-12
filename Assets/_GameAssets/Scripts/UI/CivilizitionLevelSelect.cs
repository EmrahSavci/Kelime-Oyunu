using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class CivilizationLevelSelect : MonoBehaviour
{
    public static CivilizationLevelSelect Instance;

    
    [Space(10)]
    [Header("Data Info")]
    [SerializeField] private string civilizationName;
    [SerializeField] private int levelIndex = 0;
    [SerializeField] private int civilizationLevel = 0;

    bool isClicableStartButton = true;

   

    private void Awake()
    {
        Instance = this;
       
    }
    
    public void GetCivilizationData(
    string _civilizationName,
    int currentLevel,
    int civilizationIndex
)
    {
        // menuBackground.sprite = menuBgSprites[civilizationIndex];
        civilizationName =
            _civilizationName;

        levelIndex =
            Mathf.Clamp(
                currentLevel,
                1,
                10
            );

        

      

      

       
       
    }
    
   public void LoadLevel()
    {
        if (isClicableStartButton == false)
            return;

        isClicableStartButton = false;
        UIManager.Instance.Transition(OpenQestionPanel);
    }
    void OpenQestionPanel()
    {
        GameManager.Instance.StartLevel(civilizationLevel, levelIndex - 1);
    }

}
