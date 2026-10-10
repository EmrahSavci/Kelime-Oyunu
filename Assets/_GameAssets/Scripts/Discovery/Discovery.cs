using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Discovery : MonoBehaviour
{
    public static Discovery Instance { get; private set; }

    [SerializeField] private CivilizationDiscovery[] civilizationDiscoveries;
    [SerializeField] private CivilizationDiscovery currentCivilizationDiscoveri;
    [SerializeField] private int currentDiscoveryIndex = 0;
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI discoveryTitleText;
    [SerializeField] private GameObject infoArea;
    [SerializeField] private Button discoveryButton;
    [SerializeField] private Button gotoGameButton;

    [SerializeField] private GameObject character;
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private float characterMoveDuration = 1f;

    [SerializeField] private OpenChest openChest;
    void Awake()
    {
        Instance = this;
        ShowDiscoveryInfo();
        character.SetActive(true);

    }
    void Start()
    {
       
        discoveryButton.onClick.AddListener(MoveCharacter);
        gotoGameButton.onClick.AddListener(() =>
        {
            // Oyun sahnesine geçiş yap
            gameObject.SetActive(false);
        });
    }
    public void Init(CivilizationType civilizationType)
    {
        foreach (var discovery in civilizationDiscoveries)
        {
            discovery.gameObject.SetActive(discovery.CivilizationType == civilizationType);
            if (discovery.CivilizationType == civilizationType)
            {
                currentCivilizationDiscoveri = discovery;
                discoveryTitleText.text = discovery.CivilizationName;
            }
        }
    }
    public void ShowDiscoveryInfo()
    {
        infoArea.SetActive(true);
        discoveryButton.gameObject.SetActive(true);
        gotoGameButton.gameObject.SetActive(false);
        
    }
    public async void MoveCharacter()
    {
        characterAnimator.Play("Move");
        Vector3 targetPosition = currentCivilizationDiscoveri.GetCharacterMovePosition(); // Hedef pozisyonu belirleyin
        LeanTween.move(character, targetPosition, characterMoveDuration).setOnComplete(() =>
        {
            characterAnimator.Play("Idle");
            
        });

        float targetScale=currentCivilizationDiscoveri.GetCharacterScale();

        LeanTween.scale(character, Vector3.one * targetScale, characterMoveDuration);
        await UniTask.Delay((int)(characterMoveDuration * 1000)+1000); // Karakterin hareket süresi kadar bekle
        OpenChestAnimation();
    }
    void OpenChestAnimation()
    {
        // Sandık açma animasyonunu başlat
       
        if (openChest != null)
        {
            openChest.gameObject.SetActive(true);
            for (int i = 0; i < currentCivilizationDiscoveri.civilizationBuilds[currentDiscoveryIndex].buildRewards.Length; i++)
            {
                openChest.SetBuildRewards(currentCivilizationDiscoveri.civilizationBuilds[currentDiscoveryIndex].buildRewards[i]);
            }
        }
    }
}

public enum DiscoveryRewardType
{
    Coin,
    Symbol,
    OpenLetter,
    ShowAnswer
   
}