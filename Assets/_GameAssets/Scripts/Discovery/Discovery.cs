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
    [SerializeField] private string indexKey = "CurrentDiscoveryIndex_";
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI discoveryTitleText;
    [SerializeField] private GameObject infoArea;
    [SerializeField] private Button discoveryButton;
    [SerializeField] private Button gotoGameButton;
    [SerializeField] private TextMeshProUGUI discoveryBuildText;
    [SerializeField] private GameObject character;
    [SerializeField] private Vector2 characterStartPosition;
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private float characterMoveDuration = 2f;
    [SerializeField] private int totalSymbolCount = 0;
    [SerializeField] private TextMeshProUGUI totalSymbolCountText;
    [SerializeField] private TextMeshProUGUI buildOpenSymbolCountText;
    [SerializeField] private int buildOpenSymbolCount = 0;
    [SerializeField] private OpenChest openChest;
    [SerializeField] private PuzzleManager puzzleManager;

    public TopPanel topPanel;
    void Awake()
    {
        Instance = this;
       
        character.SetActive(true);

    }
    private void OnEnable()
    {
        totalSymbolCount = SymbolManager.Instance.sembol;
        totalSymbolCountText.text = totalSymbolCount.ToString();
        topPanel.gameObject.SetActive(false);
        


    }
    void Start()
    {
       
        discoveryButton.onClick.AddListener(MoveCharacter);
        gotoGameButton.onClick.AddListener(() =>
        {
            // Oyun sahnesine geçiş yap
            topPanel.gameObject.SetActive(true);
            TopPanel.Instance.ShowAllArea();
            gameObject.SetActive(false);
        });

       
    }
    public void Init(CivilizationType civilizationType)
    {
        indexKey = "CurrentDiscoveryIndex_";
        indexKey = indexKey + civilizationType.ToString();
        currentDiscoveryIndex = PlayerPrefs.GetInt(indexKey,0);
        foreach (var discovery in civilizationDiscoveries)
        {
            discovery.gameObject.SetActive(discovery.CivilizationType == civilizationType);
            if (discovery.CivilizationType == civilizationType)
            {
                currentCivilizationDiscoveri = discovery;
               
                discoveryTitleText.text = discovery.CivilizationName;
                discoveryBuildText.text = discovery.civilizationBuilds[currentDiscoveryIndex].description;
                ShowDiscoveryInfo();
                CharactersStartPosition();
            }
        }
       
    }
    public void ShowDiscoveryInfo()
    {
        infoArea.SetActive(true);
        totalSymbolCount = SymbolManager.Instance.sembol;
        buildOpenSymbolCount = currentCivilizationDiscoveri.civilizationBuilds[currentDiscoveryIndex].OpenSymbolCount;
        buildOpenSymbolCountText.text = buildOpenSymbolCount + "/" + totalSymbolCount;

        discoveryButton.gameObject.SetActive(buildOpenSymbolCount<=totalSymbolCount && totalSymbolCount >= buildOpenSymbolCount ? true : false);
        gotoGameButton.gameObject.SetActive(buildOpenSymbolCount > totalSymbolCount ? true : false);
        
    }
    void CharactersStartPosition()
    {
        if(currentDiscoveryIndex > 0)
        {
            character.transform.position = currentCivilizationDiscoveri.GetCharacterStartPosition(currentDiscoveryIndex-1);
            character.transform.localScale= Vector3.one * currentCivilizationDiscoveri.civilizationBuilds[currentDiscoveryIndex - 1].characterSize;
        }
        else
        {
            character.transform.localPosition = new Vector3(0,-1286,0);
            character.transform.localScale = Vector3.one;
        }
    }
    public async void MoveCharacter()
    {
        characterAnimator.Play("Move");
        Vector3 targetPosition = currentCivilizationDiscoveri.GetCharacterMovePosition(); // Hedef pozisyonu belirleyin
        LeanTween.move(character, targetPosition, characterMoveDuration).setOnComplete(() =>
        {
            characterAnimator.Play("Idle");
            currentCivilizationDiscoveri.NextBuild();
        });

        float targetScale=currentCivilizationDiscoveri.GetCharacterScale();

        LeanTween.scale(character, Vector3.one * targetScale, characterMoveDuration);
        await UniTask.Delay((int)(characterMoveDuration * 1000)+1000);// Karakterin hareket süresi kadar bekle
        SymbolManager.Instance.SpendSymbol(buildOpenSymbolCount);
        if (currentDiscoveryIndex <currentCivilizationDiscoveri.civilizationBuilds.Length-1)
            OpenChestAnimation();
        else
        {
            puzzleManager.gameObject.SetActive(true);
            puzzleManager.GetPuzzleInfo(currentCivilizationDiscoveri.CivilizationType);
        }
            
        
    }
   public void OpenChestAnimation()
    {
        // Sandık açma animasyonunu başlat
        puzzleManager.gameObject.SetActive(false);
        if (openChest != null)
        {
            openChest.gameObject.SetActive(true);
            for (int i = 0; i < currentCivilizationDiscoveri.civilizationBuilds[currentDiscoveryIndex].buildRewards.Length; i++)
            {
                openChest.SetBuildRewards(currentCivilizationDiscoveri.civilizationBuilds[currentDiscoveryIndex].buildRewards[i]);
            }
            currentDiscoveryIndex++;
            PlayerPrefs.SetInt(indexKey, currentDiscoveryIndex);
            if (currentDiscoveryIndex >= currentCivilizationDiscoveri.civilizationBuilds.Length)
            {
                currentDiscoveryIndex = 0;
                PlayerPrefs.SetInt(indexKey, currentDiscoveryIndex);
            }
            PlayerPrefs.Save();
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