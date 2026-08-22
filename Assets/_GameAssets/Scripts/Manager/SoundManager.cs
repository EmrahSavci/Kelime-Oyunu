using UnityEngine;
using System.Collections;
using System;
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sounds;
    [SerializeField] private AudioSource keyClicksounds;
    [SerializeField] private AudioClip keyClickSource;
    [SerializeField] private AudioClip errorSource;
    [SerializeField] private AudioClip successSource;
    [SerializeField] private AudioClip secretSlotSource;
    [SerializeField] private AudioClip completeSource;
    [SerializeField] private AudioClip buttonClickSound;
   
    [SerializeField] private AudioClip coinEarnSound;
    [SerializeField] private AudioClip coinSpendSound;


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
            sounds.mute = true;
            keyClicksounds.mute = true;
        }
        else
        {
            keyClicksounds.mute = false;
            sounds.mute = false;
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

        PlayMusic();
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
        sounds.clip = buttonClickSound;
        sounds.Play();
    }
    public void PlayKeyClick()
    {
        keyClicksounds.clip = keyClickSource;
        keyClicksounds.Play();
        
    }
    public void PlayError()
    {
        sounds.clip=errorSource;
        sounds.Play();
    }
    public void PlaySuccess()
    {
        sounds.clip=successSource;
        sounds.Play();
    }
    public void PlaySecretSlot()
    {
        sounds.clip = secretSlotSource;
        sounds.Play();
    }
    public void PlayLevelComplete()
    {
        sounds.clip=completeSource; 
        sounds.Play();
    }
    public void PlayCoinEarn()
    {
        sounds.clip = coinEarnSound;
        sounds.Play();
    }
    public void PlaCoinSpend()
    {
        sounds.clip = coinSpendSound;
        sounds.Play();
    }
    
    public void PlayMusic()
    {
        
        musicSource.Play();
    }


}
