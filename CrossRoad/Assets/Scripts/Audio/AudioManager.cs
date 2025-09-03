using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;
    public static bool isOn = true; // default value for toggle
    [Header("Audio Clips")]
    public AudioClip BGM;
    public AudioClip Jump;
    public AudioClip BigJump;
    public AudioClip Lose;
    public AudioClip ButtonClick;
    [Header("Audio Sources")]
    public AudioSource BGMSource;
    public AudioSource SFXSource;
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }
        BGMSource.clip = BGM;
        PlayMusic();
    }
    private void OnEnable()
    {
        EventHandler.GameOverEvent += OnGameOverEvent;
    }


    private void OnDisable()
    {
        EventHandler.GameOverEvent -= OnGameOverEvent;
    }
    /// <summary>
    /// set jump clips
    /// </summary>
    /// <param name="type">0 small jump, 1 big jump</param>
    public void SetJumpClip(int type)
    {
        SFXSource.clip = type == 0 ? Jump : BigJump;
    }
    public void SFXSourcePlay()
    {
        SFXSource.Play();
    }
    public void PlayMusic()
    {
        if (!BGMSource.isPlaying)
        {
            BGMSource.Play();
        }
    }
    private void OnGameOverEvent()
    {
        SFXSource.clip = Lose;
        SFXSource.Play();
    }
    public void PlayUIButtonSound()
    {
        SFXSource.clip = ButtonClick;
        SFXSource.Play();
    }
    public void ToggleAudio(bool isOn)
    {
        AudioManager.isOn = isOn;
        if (isOn)
        {
            audioMixer.SetFloat("MasterVolume", 0f);
        }
        else
        {
            audioMixer.SetFloat("MasterVolume", -80f);
        }
    }
}

