using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public bool isGlobal;
    public List<int> scoreList;
    private int currentScore;
    private string dataPath;
    private void Awake()
    {
        dataPath = Application.persistentDataPath + "/leaderboard.json";
        //Debug.Log("Data Path: " + dataPath);
        if(instance == null)
            instance = this;
        else
            Destroy(this.gameObject);
        DontDestroyOnLoad(this);
    }
    private void OnEnable()
    {
        EventHandler.GameOverEvent += OnGameOverEvent;
        EventHandler.GetPointEvent += OnGetPointEvent;
    }
    private void Start()
    {
        scoreList = LoadScores();
        //Debug.Log("Loaded Scores: " + string.Join(", ", scoreList));
    }
    private void OnDisable()
    {
        EventHandler.GameOverEvent -= OnGameOverEvent;
        EventHandler.GetPointEvent -= OnGetPointEvent;
    }

    private void OnGetPointEvent(int point)
    {
        currentScore = point;
    }

    private void OnGameOverEvent()
    {
        if (!isGlobal)
        {
            // TODO: add score to list and sort it
            if (!scoreList.Contains(currentScore))
            {
                scoreList.Add(currentScore);
            }
            scoreList.Sort();
            scoreList.Reverse();
            File.WriteAllText(dataPath, JsonConvert.SerializeObject(scoreList));
        }
        else
            PlayFabManager.instance.SendLeaderBoard(currentScore);
    }
    /// <summary>
    /// read scores from file
    /// </summary>
    /// <returns></returns>
    public List<int> LoadScores()
    {
        if (!isGlobal)
        {
            if (File.Exists(dataPath))
            {
                string json = File.ReadAllText(dataPath);
                return JsonConvert.DeserializeObject<List<int>>(json);
            }
            return new List<int>();
        }
        else
            return PlayFabManager.instance.scoreList;
    }
}
