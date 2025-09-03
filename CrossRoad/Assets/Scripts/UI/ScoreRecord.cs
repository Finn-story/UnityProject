using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreRecord : MonoBehaviour
{
    public Text scoreText;
    public Text playerNameText;
    public void SetScoreText(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
        else
        {
            Debug.LogWarning("ScoreText is not assigned in the ScoreRecord script.");
        }
    }
    public void SetPlayerNameText(string playerName)
    {
        if (playerNameText != null)
        {
            playerNameText.text = playerName;
            if(playerName == PlayFabManager.instance.playerName)
            {
                playerNameText.color = Color.blue; // Highlight own name in green
            }
            else
            {
                playerNameText.color = Color.black; // Default color for other players
            }
        }
        else
        {
            Debug.LogWarning("PlayerNameText is not assigned in the ScoreRecord script.");
        }
    }
}
