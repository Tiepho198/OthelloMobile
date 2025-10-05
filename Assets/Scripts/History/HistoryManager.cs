using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class HistoryManager : MonoBehaviour
{
    public static HistoryManager Instance;

    private string savePath;
    public List<MatchResult> history = new();

    public static event Action<List<MatchResult>> OnHistoryUpdated;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        savePath = Application.persistentDataPath + "/history.json";
        LoadHistory();
    }

    public void AddMatch(string mode, string winner, int black, int white, int aiDifficulty = -1)
    {
        var match = new MatchResult(mode, winner, black, white, aiDifficulty);
        history.Insert(0, match);
        SaveHistory();
        OnHistoryUpdated?.Invoke(history);
    }

    public void ClearHistory()
    {
        history.Clear();
        SaveHistory();
        OnHistoryUpdated?.Invoke(history);
    }

    private void SaveHistory()
    {
        string json = JsonUtility.ToJson(new MatchListWrapper { matches = history }, true);
        File.WriteAllText(savePath, json);
    }

    private void LoadHistory()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            var wrapper = JsonUtility.FromJson<MatchListWrapper>(json);
            history = wrapper.matches ?? new();
        }
    }

    [System.Serializable]
    private class MatchListWrapper
    {
        public List<MatchResult> matches;
    }
}
