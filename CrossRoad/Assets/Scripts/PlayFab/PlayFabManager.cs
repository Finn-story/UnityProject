using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayFabManager : MonoBehaviour
{
    public static PlayFabManager instance;
    public List<int> scoreList;
    public List<string> playerList;
    public string playerName;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this.gameObject);
        DontDestroyOnLoad(this);
        Login();
    }
    #region login info
    private void Login()
    {
        if (string.IsNullOrEmpty(PlayFabSettings.staticSettings.TitleId))
        {
            /*
            Please change the titleId below to your own titleId from PlayFab Game Manager.
            If you have already set the value in the Editor Extensions, this can be skipped.
            */
            PlayFabSettings.staticSettings.TitleId = "42";
        }
        var request = new LoginWithCustomIDRequest { CustomId = SystemInfo.deviceUniqueIdentifier, CreateAccount = true };
        request.InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
        {
            GetPlayerProfile = true,
        };
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnFailure);
    }
    private void OnLoginSuccess(LoginResult result)
    {
        //Debug.Log("Congratulations!");
        if (result.InfoResultPayload.PlayerProfile != null)
        {
            playerName = result.InfoResultPayload.PlayerProfile.DisplayName;
            //Debug.Log($"Player Name: {playerName}");
        }
        else
        {
            playerName = string.Empty; // No display name set
            //Debug.Log("No display name found, please set one.");
        }
    }
    #endregion
    #region learderboard request
    private void OnFailure(PlayFabError error)
    {
        Debug.LogError("Here's some debug information:");
        Debug.LogError(error.GenerateErrorReport());
    }
    public void SendLeaderBoard(int score)
    {
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            {
                new StatisticUpdate { StatisticName = "HighScores", Value = score }
            }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request, OnUpdateStatisticsSuccess, OnFailure);
    }

    private void OnUpdateStatisticsSuccess(UpdatePlayerStatisticsResult result)
    {
        //Debug.Log("Player statistics updated successfully.");
        GetLeaderBoard();
    }
    public void GetLeaderBoard()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "HighScores",
            StartPosition = 0,
            MaxResultsCount = 6
        };
        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardSuccess, OnFailure);
    }

    private void OnGetLeaderboardSuccess(GetLeaderboardResult result)
    {
        scoreList = new List<int>();
        playerList = new List<string>();
        foreach (var item in result.Leaderboard)
        {
            //Debug.Log($"Player: {item.DisplayName}, Score: {item.StatValue}, {item.Position}");
            scoreList.Add(item.StatValue);
            playerList.Add(item.DisplayName);
        }
    }
    #endregion
    public void SubmmitName()
    {
        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = playerName
        };
        PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnUpdateDisplayNameSuccess, OnFailure);
    }

    private void OnUpdateDisplayNameSuccess(UpdateUserTitleDisplayNameResult result)
    {
        playerName = result.DisplayName;
        //Debug.Log($"Display name updated successfully: {playerName}");
    }
}