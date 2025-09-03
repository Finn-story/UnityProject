using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject gameOverPanel;
    public GameObject leaderboard;
    private void OnEnable()
    {
        EventHandler.GetPointEvent += OnGetPointEvent;
        EventHandler.GameOverEvent += OnGameOverEvent;
    }

    private void OnDisable()
    {
        EventHandler.GetPointEvent -= OnGetPointEvent;
        EventHandler.GameOverEvent -= OnGameOverEvent;
    }


    // Start is called before the first frame update
    void Start()
    {
        scoreText.text = "00";
        gameOverPanel.SetActive(false);
    }

    private void OnGetPointEvent(int point)
    {
        scoreText.text = point.ToString();
    }
    private void OnGameOverEvent()
    {
        gameOverPanel.SetActive(true);
        if(gameOverPanel.activeInHierarchy)
            Time.timeScale = 0f; // Pause the game
    }
    #region button events
    public void RestartGame()
    {
        AudioManager.instance.PlayUIButtonSound();
        //Time.timeScale = 1f; // Resume the game
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        gameOverPanel.SetActive(false);
        leaderboard.SetActive(false);
        TransitionManager.instance.Transition("GamePlay");
    }
    public void BackToMenu()
    {
        AudioManager.instance.PlayUIButtonSound();
        gameOverPanel.SetActive(false);
        leaderboard.SetActive(false);
        TransitionManager.instance.Transition("Title");
    }
    public void ShowLeaderboard()
    {
        AudioManager.instance.PlayUIButtonSound();
        leaderboard.SetActive(true);
    }
    #endregion
}
