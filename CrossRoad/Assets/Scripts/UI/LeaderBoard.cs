using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeaderBoard : MonoBehaviour
{
    public List<ScoreRecord> scoreRecords;
    private List<int> scores;
    private List<string> playerNames;
    public Button adsButton;
    private void OnEnable()
    {
        PlayFabManager.instance.GetLeaderBoard();
        scores = PlayFabManager.instance.scoreList;
        adsButton.onClick.AddListener(() =>
        {
            AdsManager.Instance.ShowRewardedAd();
        });
        SetLeaderboardData();
    }
    public void SetLeaderboardData()
    {
        playerNames = PlayFabManager.instance.playerList;
        for (int i = 0; i < scoreRecords.Count; i++) 
        {
            if (i < scores.Count)
            {
                scoreRecords[i].SetScoreText(scores[i]);
                scoreRecords[i].SetPlayerNameText(playerNames[i]);
                scoreRecords[i].gameObject.SetActive(true);
            }
            else
                scoreRecords[i].gameObject.SetActive(false);
        }
    }
}
