using UnityEngine;
using System.Collections;
using System;
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioSource buttonClicksounds;
    [SerializeField] private AudioSource closeButtonClicksounds;
    [SerializeField] private AudioSource keyClicksounds;
    

    [SerializeField] private AudioSource errorSounds;
    

    [SerializeField] private AudioSource succesSounds;
    

    [SerializeField] private AudioSource secretSounds;
   
    [SerializeField] private AudioSource completeSounds;

    [SerializeField] private AudioSource rewardShowSound;
    [SerializeField] private AudioSource showAnswerSound;
    [SerializeField] private AudioSource openLetterSound;
    [SerializeField] private AudioSource deleteLetterSound;

    [SerializeField] private AudioSource coinSound;

    [SerializeField] private AudioSource gemSound;

    [SerializeField] private AudioSource[] soundAudioSources;
    public bool soundEnable = true;
    public bool musicEnable = true;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        GetSoundValue();
        GetMusicValue();
    }
    public void GetSoundValue()
    {
        if (PlayerPrefs.GetInt(SaveData.soundKey, 1) == 0)
        {
            SoundOff(true);
        }
        else
            SoundOff(false);
    }
    public void SoundOff(bool enable)
    {
        soundEnable = enable;
        if (soundEnable)
        {
            for (int i = 0; i < soundAudioSources.Length; i++)
                soundAudioSources[i].mute = true;
        }
        else
        {
            for (int i = 0; i < soundAudioSources.Length; i++)
                soundAudioSources[i].mute = false;
        }
            
    }
    public void GetMusicValue()
    {
        if (PlayerPrefs.GetInt(SaveData.musicKey, 1) == 0)
        {
            MusicOff(true);
        }
        else
            MusicOff(false);

       // PlayMusic(null);
    }
    public void MusicOff(bool enable)
    {
        musicEnable = enable;
        if (musicEnable)
        {
            musicSource.mute = true;
        }
        else
            musicSource.mute = false;

    }
    public void GetVibrationValue()
    {
        if (PlayerPrefs.GetInt(SaveData.vibration, 1) == 0)
        {
            Vibration.isVibrateActive=false;
        }
        else
            Vibration.isVibrateActive = true;

       
    }
    public void PlayButtonClick()
    {

        buttonClicksounds.Play();
    }
    public void PlayCloseButtonClick()
    {

        closeButtonClicksounds.Play();
    }
    public void PlayKeyClick()
    {
        
        keyClicksounds.Play();
        
    }
    public void PlayDeleteLetter()
    {

        deleteLetterSound.Play();
    }
    public void PlayError()
    {
        
        errorSounds.Play();
    }
    public void PlaySuccess()
    {
       

        succesSounds.Play();
    }
    public void PlaySecretSlot()
    {
      

        secretSounds.Play();
    }
    public void PlayLevelComplete()
    {
        

        completeSounds.Play();
    }
    public void PlayRewardShow()
    {

        rewardShowSound.Play();
    }
    public void PlayshowAnswerClick()
    {

        showAnswerSound.Play();
    }
    public void PlayOpenLetter()
    {

        openLetterSound.Play();
    }
    public void PlayCoinSound()
    {

        coinSound.Play();
    }
    public void PlayGemSound()
    {

        gemSound.Play();
    }
    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }
    public void PlayMusic(AudioClip backgroundMusic)
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }


}
