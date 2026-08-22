using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button soundButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button vibrationButton;
    [SerializeField] private Button privacyButton;

    [Header("Button Texts")]
    [SerializeField] private TextMeshProUGUI soundButtonText;
    [SerializeField] private TextMeshProUGUI musicButtonText;
    [SerializeField] private TextMeshProUGUI vibrationButtonText;
    [SerializeField] private Color openTextColor;
    [SerializeField] private Color closeTextColor;

    [SerializeField] private string url = "";
    [SerializeField] private GameObject menuButton;

    private void OnEnable()
    {
       
    }
    void Start()
    {
        GetSoundValue();
        GetMusicValue();
        GetVibrationValue();

        soundButton.onClick.AddListener(SoundOff);
        musicButton.onClick.AddListener(MusicOff);
        vibrationButton.onClick.AddListener(VibrationOff);

        privacyButton.onClick.AddListener(OpenPrivacyUrl);
    }
    #region Settings Buttons
    #region SOUND
    void SoundOff()
    {
        if (PlayerPrefs.GetInt(SaveData.soundKey, 1) == 1)
        {
            PlayerPrefs.SetInt(SaveData.soundKey, 0);
        }
        else
        {
            PlayerPrefs.SetInt(SaveData.soundKey, 1);
        }
        PlayerPrefs.Save();
        GetSoundValue();
        SoundManager.Instance.GetSoundValue();
    }
    void GetSoundValue()
    {
        if(PlayerPrefs.GetInt(SaveData.soundKey,1) == 1)
        {
            soundButtonText.text = "Açık";
            soundButtonText.color = openTextColor;
        }
        else
        {
            soundButtonText.text = "Kapalı";
            soundButtonText.color = closeTextColor;
        }
    }
    #endregion

    #region MUSIC
    void MusicOff()
    {
        if (PlayerPrefs.GetInt(SaveData.musicKey, 1) == 1)
        {
            PlayerPrefs.SetInt(SaveData.musicKey, 0);
        }
        else
        {
            PlayerPrefs.SetInt(SaveData.musicKey, 1);
        }
        PlayerPrefs.Save();
        GetMusicValue();
        SoundManager.Instance.GetMusicValue();
    }
    void GetMusicValue()
    {
        if (PlayerPrefs.GetInt(SaveData.musicKey, 1) == 1)
        {
            musicButtonText.text = "Açık";
            musicButtonText.color = openTextColor;
        }
        else
        {
            musicButtonText.text = "Kapalı";
            musicButtonText.color = closeTextColor;
        }
    }
    #endregion
    #region VIBRATION
    void VibrationOff()
    {
        if (PlayerPrefs.GetInt(SaveData.vibration, 1) == 1)
        {
            PlayerPrefs.SetInt(SaveData.vibration, 0);
            Vibration.isVibrateActive = false;
        }
        else
        {
            PlayerPrefs.SetInt(SaveData.vibration, 1);
            Vibration.isVibrateActive = true;
        }
        PlayerPrefs.Save();
        GetVibrationValue();
        
    }
    void GetVibrationValue()
    {
        if (PlayerPrefs.GetInt(SaveData.vibration, 1) == 1)
        {
            vibrationButtonText.text = "Açık";
            vibrationButtonText.color = openTextColor;
        }
        else
        {
            vibrationButtonText.text = "Kapalı";
            vibrationButtonText.color = closeTextColor;
        }
    }
    #endregion
    #endregion
    public void OpenPrivacyUrl()
    {
        Application.OpenURL(url);
    }
}
