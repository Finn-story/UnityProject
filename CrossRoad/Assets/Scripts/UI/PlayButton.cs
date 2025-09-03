using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayButton : MonoBehaviour
{
    private Button button;
    public GameObject nameInputPanel;
    public InputField inputField;
    public Button confirmButton;
    private void Awake()
    {
        button = GetComponent<Button>();
        confirmButton.onClick.AddListener(OnConfirmButtonClicked);
        button.onClick.AddListener(StartGame);
    }

    private void OnConfirmButtonClicked()
    {
        PlayFabManager.instance.playerName = inputField.text;
        PlayFabManager.instance.SubmmitName();
        StartGame();
    }

    private void StartGame()
    {
        AudioManager.instance.PlayUIButtonSound();
        if(PlayFabManager.instance.playerName == string.Empty)
        {
            nameInputPanel.SetActive(true);
        }
        else
        {
            nameInputPanel.SetActive(false);
            //SceneManager.LoadScene("GamePlay");
            TransitionManager.instance.Transition("GamePlay");
        }
    }
}
