using System;
using System.Collections.Generic;
using System.Linq;
using MusseTest.Party;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public const int MaxPlayers = 4;
    public int PlayerCount => players.Count;
    public event Action<int, int, int> OnScoreChanged;
    private int gamesPlayed = 0;
    bool gameStarted = false;
    [SerializeField] readonly Dictionary<int, PlayerData> players = new Dictionary<int, PlayerData>();
    readonly Dictionary<int, int> gainedScores = new Dictionary<int, int>();
    [SerializeField] private int winScore;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int RegisterPlayer(InputDevice device)
    {
        if (players.Count >= MaxPlayers) return -1;

        int id = 1;
        while (players.ContainsKey(id)) id++;
        players.Add(id, new PlayerData { playerID = id, device = device });
        gainedScores[id] = 0;
        return id;
    }

    public void AddScore(int playerID, int amount)
    {
        if (!players.TryGetValue(playerID, out PlayerData data))
        {
            Debug.LogWarning($"Player {playerID} not found when adding {amount} points.");
            return;
        }
        gainedScores[playerID] = amount;
        int old = data.score;
        data.score = Mathf.Max(0, old + amount);
        OnScoreChanged?.Invoke(playerID, old, data.score);

        Debug.Log($"Added score to Player {playerID}, {old}->{data.score}");
    }

    public int GetScore(int playerID) =>  players.TryGetValue(playerID, out PlayerData data) ? data.score : 0;
    public bool IsDeviceRegistered(InputDevice device) => players.Values.Any(p => p.device == device);

    public Dictionary<int, int> RemovePlayer(int playerID)
    {
        if(!gameStarted)
        {
            var map = new Dictionary<int, int>();
            if (!players.Remove(playerID)) return map;

            var ordered = players.Values.OrderBy(p => p.playerID).ToList();
            players.Clear();

            for (int i = 0; i < ordered.Count; i++)
            {
                int newID = i + 1;
                if (ordered[i].playerID != newID) map[ordered[i].playerID] = newID;
                ordered[i].playerID = newID;
                players.Add(newID, ordered[i]);
            }
            gainedScores.Clear();
            foreach (PlayerData p in players.Values) gainedScores[p.playerID] = 0;
            return map;
        }
        else return new Dictionary<int, int>(); // just for now

    }
    public void ResetAllScores()
    {
        foreach (PlayerData player in players.Values)
        {
            player.score = 0;
            gainedScores[player.playerID] = 0;
        }
    }
    public void RemoveAllPlayers()
    {
        players.Clear();
        gainedScores.Clear();
    }

    public void IncreaseGamesPlayed()
    {
        gamesPlayed++;
    }

    public int GetPlayerIDByGamepad(InputDevice device)
    {
        if (device == null) return -1;

        foreach (PlayerData p in players.Values)
        {
            if (p.device == device) return p.playerID;
        }
        return -1;
    }

    public int GetgainedScore(int playerID)
    {
        if(gainedScores.TryGetValue(playerID, out int score)) return gainedScores[playerID];
        else return 0;
    }
    public int GetPlayerGainedScore(int playerID)
    {
        if (!gainedScores.TryGetValue(playerID, out int data))
        {
            Debug.LogWarning($"Player {playerID} not found");
            return 0;
        }
        return data;
    }
    public bool HasPlayer(int id) => players.ContainsKey(id);
    public void KeepOnlyPlayer(int keepID)
    {
        var toRemove = players.Keys.Where(k => k != keepID).ToList();
        foreach (int id in toRemove)
        {
            players.Remove(id);
            gainedScores.Remove(id);
        }
    }
    public PlayerData GetPlayerDataByID(int id)
    {
        players.TryGetValue(id, out PlayerData playerData);
        return playerData;
    }

    // public bool TryGetScore(int playerID, out int score) => playerScores.TryGetValue(playerID, out score);

    public List<PlayerData> GetRanking() => players.Values.OrderByDescending(p => p.score).ThenBy(p => p.playerID).ToList();
    public List<PlayerData> GetPlayersByID() => players.Values.OrderBy(p => p.playerID).ToList();
    public int GetWinScore() => winScore;

    public void SetColor(int playerID, int colorIndex, Color color)
    {
        if (!players.TryGetValue(playerID, out PlayerData d)) return;
        d.colorIndex = colorIndex;
        d.color = color;
    }

    public bool AllPlayersHaveColor() => players.Count > 0 && players.Values.All(p => p.colorIndex >= 0);
}
