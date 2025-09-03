using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UI;

public class ToggleButton : MonoBehaviour
{
    private Toggle toggle;
    bool isOn = AudioManager.isOn;
    private void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.isOn = isOn;
    }
    public void UISound()
    {
        AudioManager.instance.PlayUIButtonSound();
    }
    public void ToggleMusic(bool isOn)
    {
        AudioManager.instance.ToggleAudio(isOn);
    }
    
}
