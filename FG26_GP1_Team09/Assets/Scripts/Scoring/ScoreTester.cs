using System;
using UnityEngine;

public class ScoreTester : MonoBehaviour
{
    [ContextMenu("Run Score Test")]
    void RunTest()
    {
        var sm = ScoreManager.Instance;
        sm.OnScoreChanged += (id, old, now) => Debug.Log($"Player {id}: {old} -> {now}");

        int p1 = sm.RegisterPlayer(null);
        int p2 = sm.RegisterPlayer(null);

        sm.AddScore(0, 10);
        sm.AddScore(1, 5);
        sm.AddScore(0, -50);
        sm.AddScore(7, 3);

        Debug.Log($"P0 = {sm.GetScore(0)}, P1 = {sm.GetScore(1)}");
    }

    [SerializeField] private Scoreboard scoreboard;

    void Start()
    {
        var sm = ScoreManager.Instance;
        sm.OnScoreChanged += (id, old, now) => Debug.Log($"Player {id}: {old} -> {now}");

        int p1 = sm.RegisterPlayer(null);
        int p2 = sm.RegisterPlayer(null);
        // int p3 = sm.RegisterPlayer(null);
        // int p4 = sm.RegisterPlayer(null);

        sm.AddScore(1, 10);
        sm.AddScore(2, 15);
        // sm.AddScore(2, 3);
        // sm.AddScore(3, 12);

         if (scoreboard != null) scoreboard.Init();
    }
}