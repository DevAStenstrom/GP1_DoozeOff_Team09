using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class AutoRunSetup : MonoBehaviour
{
    [SerializeField] SplitScreen splitScreen;
    [SerializeField] Camera[] cameras;
    [SerializeField] GameObject trackPrefab;
    [SerializeField] float trackSpacing = 100f;
    [SerializeField] Timer timerRef;
    [SerializeField] int[] pointsByPlacement = {5, 3, 2, 1};
    [SerializeField] string scoreSceneName = "ScoreManager";
    [SerializeField] float delayBeforeScoreScene = 3f;
    [SerializeField] TMP_Text countdownTimerText;
    [SerializeField] float countdownTimerSteps = 1f;
    [SerializeField] ShapesConnectedToColors playerVisuals;
    

    int playersOut;
    bool roundOver;

    Dictionary<int, AutoRunDistance> distanceRanByPlayer = new Dictionary<int, AutoRunDistance>();
    
    void Start()
    {
        if (ScoreManager.Instance.PlayerCount == 0)
        {
            foreach (Gamepad pad in Gamepad.all)
            {
                ScoreManager.Instance.RegisterPlayer(pad);
            }
        }

        List<PlayerData> players = ScoreManager.Instance.GetPlayersByID();

        for(int i = 0; i < players.Count; i++)
        {
            Vector3 offset = new Vector3(i * trackSpacing, 0f, 0f);
            GameObject track = Instantiate(trackPrefab, offset, Quaternion.identity);
            
            AutoRunPlayerColor playerColor = track.GetComponentInChildren<AutoRunPlayerColor>();
            Color color = players[i].colorIndex >= 0 ? players[i].color : Color.white;
            playerColor.SetPlayerIdLabel(players[i].playerID, color);
            Sprite shape = playerVisuals.GetShape(players[i].colorIndex);
            playerColor.SetShape(shape, color);

            if (players[i].colorIndex >= 0)
            {
                playerColor.ApplyColor(players[i].color);
            }

            track.GetComponentInChildren<AutoRunPlayerMovement>().Init(players[i].device as Gamepad, offset.x);

            AutoRunPlayerCollision collision = track.GetComponentInChildren<AutoRunPlayerCollision>();
            collision.Init(players[i].playerID);
            collision.OnPlayerOut += HandlePlayerOut;

            cameras[i].transform.position += offset;

            Canvas canvas = track.GetComponentInChildren<Canvas>();
            canvas.worldCamera = cameras[i];
            canvas.planeDistance = 1f;
            
            AutoRunDistance distance = track.GetComponentInChildren<AutoRunDistance>();
            distance.SetLayout(players.Count > 1);
            distanceRanByPlayer.Add(players[i].playerID, distance);
        }

        splitScreen.Apply(players.Count);

        timerRef.OnTimerFinished += EndRound;
        StartCoroutine(CountdownBeforeStart());
    }

    // Enumerator that handles a starting countdown before the game starts (3, 2, 1, GO! countdown).
    IEnumerator CountdownBeforeStart()
    {
        Time.timeScale = 0;
        countdownTimerText.gameObject.SetActive(true);

        for (int i = 3; i > 0; i--)
        {
            countdownTimerText.text = i.ToString();
            yield return new WaitForSecondsRealtime(countdownTimerSteps);
        }

        countdownTimerText.text = "KÖR!";
        Time.timeScale = 1f;
        timerRef.StartTimer();

        yield return new WaitForSecondsRealtime(0.75f);
        countdownTimerText.gameObject.SetActive(false);
    }

    void HandlePlayerOut()
    {
        playersOut++;

        if (playersOut >= distanceRanByPlayer.Count)
        {
            EndRound();
        }
    }

    void EndRound()
    {
        if (roundOver)
        {
            return;
        }

        roundOver = true;
        foreach(AutoRunDistance d in distanceRanByPlayer.Values)
        {
            d.IsRunning = false;
        }

        AwardPoints();
        Time.timeScale = 0f;
        StartCoroutine(LoadScoreSceneAfterDelay());
    }

    IEnumerator LoadScoreSceneAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delayBeforeScoreScene);

        Time.timeScale = 1f;
        SceneManager.LoadScene(scoreSceneName);
    }

    void AwardPoints()
    {
        var ranking = distanceRanByPlayer.OrderByDescending(pair => pair.Value.Distance).ToList();

        int place = 0;
        float previousDistance = -1f;

        for(int i = 0; i < ranking.Count; i++)
        {
            float distance = Mathf.Floor(ranking[i].Value.Distance);

            if(distance != previousDistance)
            {
                place = i;
            }
            previousDistance = distance;

            ScoreManager.Instance.AddScore(ranking[i].Key, pointsByPlacement[place]);
        }
    }


    void OnDestroy()
    {
        timerRef.OnTimerFinished -= EndRound;        
    }
}
