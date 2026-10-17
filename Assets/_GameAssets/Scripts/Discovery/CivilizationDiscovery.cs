using TMPro;
using UnityEngine;

public class CivilizationDiscovery : MonoBehaviour
{
    public CivilizationType CivilizationType;
    public CivilizationBuild[] civilizationBuilds;
    public string CivilizationName;
    public  string CivilizationBuildsKey;
    public  string CivilizationSymbolsKey;
    public TextMeshProUGUI CivilizitaionBuildDescText;
    public int openBuildCount = 0;
    void Start()
    {
        CivilizationBuildsKey = "CivilizationBuilds_" + CivilizationType.ToString();
        CivilizationSymbolsKey = "CivilizationSymbols_" + CivilizationType.ToString();
        openBuildCount=PlayerPrefs.GetInt(CivilizationBuildsKey, 0);
        foreach (var build in civilizationBuilds)
        {
            SetBuilInfo(build);
        }
    }
    public void SetBuilInfo(CivilizationBuild builInfo)
    {
        builInfo.NameText.text = builInfo.name;
        builInfo.LockIcon.SetActive(PlayerPrefs.GetInt(CivilizationBuildsKey + "_" + builInfo.name, 0) <= 0);
        builInfo.CompleteIcon.SetActive(PlayerPrefs.GetInt(CivilizationBuildsKey + "_" + builInfo.name, 0) > 0);
    }

    //Bu alan, buildIndex parametresi ile belirtilen yapıyı kilidini açar ve PlayerPrefs'e kaydeder. Ayrıca, ilgili build bilgilerini günceller.
    //sandık açma animasyonundan sonra burası çağırabiiliriz
    public void UnlockBuild()
    {
        int buildIndex= PlayerPrefs.GetInt(CivilizationBuildsKey, 0); //PlayerPrefs.SetInt(CivilizationBuildsKey, 0);
        foreach (var build in civilizationBuilds)
        {
            if (build.buildIndex == buildIndex)
            {
                SetBuilInfo(build);
                break;
            }
        }
    }
    public Vector3 GetCharacterMovePosition()
    {
        int buildIndex = PlayerPrefs.GetInt(CivilizationBuildsKey, 0);
        foreach (var build in civilizationBuilds)
        {
            if (build.buildIndex == buildIndex)
            {
                return build.characterMovePos.position;
            }
        }
        return Vector3.zero; // Eğer belirtilen buildIndex bulunamazsa, varsayılan olarak Vector3.zero döndürülür.
    }
    public float GetCharacterScale()
    {
        int buildIndex = PlayerPrefs.GetInt(CivilizationBuildsKey, 0);
        foreach (var build in civilizationBuilds)
        {
            if (build.buildIndex == buildIndex)
            {
                return build.characterSize;
            }
        }
        return 1f; // Eğer belirtilen buildIndex bulunamazsa, varsayılan olarak 1f döndürülür.
    }
    public Vector3 GetCharacterStartPosition(int MovePosIndex)
    {
        int buildIndex = PlayerPrefs.GetInt(CivilizationBuildsKey, 0);
        foreach (var build in civilizationBuilds)
        {
            if (build.buildIndex == MovePosIndex)
            {
                return build.characterMovePos.position;
            }
        }
        return new Vector3(0,-1286,0); // Eğer belirtilen buildIndex bulunamazsa, varsayılan olarak Vector3.zero döndürülür.
    }
    public void NextBuild()
    {
        int buildIndex = PlayerPrefs.GetInt(CivilizationBuildsKey, 0);

        //Önceki CivilizationBuild'ün kilidini açıyoruz ve PlayerPrefs'e kaydediyoruz.
        CivilizationBuild civilizationBuild =civilizationBuilds[buildIndex];
        PlayerPrefs.SetInt(CivilizationBuildsKey + "_" + civilizationBuild.name, 1);
        SoundManager.Instance.PlaySuccess();
        SetBuilInfo(civilizationBuild);

        //BuildIndex'i artırarak bir sonraki yapıyı açıyoruz.
        foreach (var build in civilizationBuilds)
        {
            if (build.buildIndex == buildIndex)
            {
                PlayerPrefs.SetInt(CivilizationBuildsKey, buildIndex + 1);
                PlayerPrefs.SetInt(CivilizationSymbolsKey, PlayerPrefs.GetInt(CivilizationSymbolsKey, 0) + 1);
                break;
            }
        }
    }
}
[System.Serializable]
public class CivilizationBuild
{
    public string name;
    public string description;
    public TextMeshProUGUI NameText;
    public int buildIndex;
    public GameObject LockIcon;

    public GameObject CompleteIcon;
    public int OpenSymbolCount;
    public RectTransform characterMovePos;
    public float characterSize;
    public BuildRewardData[] buildRewards;
}
[System.Serializable]
public class  BuildRewardData
{
    public string rewardName;
    public int rewardCount;
    public Sprite rewardIcon;
    public DiscoveryRewardType rewardType;
}