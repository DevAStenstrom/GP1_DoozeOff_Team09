using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class Scoreboard : MonoBehaviour
{
    [SerializeField] private Transform bedFolder;

    [SerializeField] private GameObject bedPrefab;
    [SerializeField] private Timer timer;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TransitionEvents transition;
    [SerializeField] private GameObject RetryButton;
    [SerializeField] private GameObject QuitButton;
    [SerializeField] GameObject wonText;
    List<Animator> wonBeds = new List<Animator>();
    private float maxSize = 1.5f;
    private float minSize = 1.0f;
    bool gameEnd;
    PlayerData highestPlayer = new PlayerData();
    private List<(PlayerData, TMP_Text)> scoreAnimList = new List<(PlayerData, TMP_Text)>();
    //first int is id, second is old score, 3rd is new score
    // Dictionary<int, (int,int)> playerScores = new Dictionary<int, (int, int)>();

    float startX = -4.66f;
    float startZ = -2f;
    float xSpacing = 3f;
    float yPos = 0f;

    void Start()
    {
        Init();
    }

    public void Init()
    {
        SpawnBeds();
    }
    void Update()
    {
        timerText.text = timer.GetTime().ToString("0");
        
        if (!gameEnd) return;

        PlayerData playerOne = ScoreManager.Instance.GetPlayerDataByID(1);

        if (playerOne == null || playerOne.device == null) return;

        if (playerOne.device is Gamepad gamepad)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame)
            {
                RetryLobby();
            }

            if (gamepad.buttonEast.wasPressedThisFrame)
            {
                QuitGame();
            }
        }
    }

    private void SpawnBeds()
    {
        wonBeds.Clear();
        foreach(Transform child in bedFolder) Destroy(child.gameObject);

        var playersList = ScoreManager.Instance.GetPlayersByID();
        var ranking = ScoreManager.Instance.GetRanking();

        bool someoneWon = ranking.Count > 0 && ranking[0].score >= ScoreManager.Instance.GetWinScore();
        PlayerData winner = someoneWon ? ranking[0] : null;

        float centerX = startX + (ScoreManager.MaxPlayers - 1) * 0.5f * xSpacing;
        for (int i = 0; i < playersList.Count; i++)
        {
            float x = centerX + (i - (playersList.Count - 1) * 0.5f) * xSpacing;
            Vector3 spawnPos = new Vector3(x, yPos, startZ);
            GameObject playerBed = Instantiate(bedPrefab, spawnPos, Quaternion.identity, bedFolder);

            int startScore = playersList[i].score - ScoreManager.Instance.GetgainedScore(playersList[i].playerID);
            if(startScore < 0) startScore = 0;

            playerBed.transform.Find("BedCanvas/Image/PointsText").GetComponent<TMP_Text>().text = startScore + "";
            SetScale(playerBed.transform.Find("BedCanvas/Image"), playersList[i].score);
            playerBed.GetComponent<LobbyBed>().SetColor(playersList[i].color);

            Animator animator = playerBed.GetComponentInChildren<Animator>();
            if (winner != null && playersList[i] == winner && animator != null) wonBeds.Add(animator);

            scoreAnimList.Add((playersList[i], playerBed.transform.Find("BedCanvas/Image/PointsText").GetComponent<TMP_Text>()));
        }

        transition.OutroFinished -= PlayScoreAnimations;
        transition.OutroFinished += PlayScoreAnimations;

        if (someoneWon)
        {
            highestPlayer = winner;
            // transition.OutroFinished -= WinFanfare;
            // transition.OutroFinished += WinFanfare;
            gameEnd = true;

            RetryButton.SetActive(true);
            QuitButton.SetActive(true);
            timerText.gameObject.SetActive(false);
        }
        else timer.StartTimer();
    }
    private void WinFanfare()
    {
        foreach (var bed in wonBeds)
        {
            if (bed != null) bed.Play("popClip");
        }
        wonText.GetComponent<TMP_Text>().text = $"Spelare {highestPlayer.playerID} vann!";
        wonText.SetActive(true);
    }

    private void PlayScoreAnimations() => StartCoroutine(AllSequences());
    private IEnumerator AllSequences()
    {
        var running = new List<Coroutine>();
        foreach (var (data, text) in scoreAnimList) if (text != null) running.Add(StartCoroutine(ScoreAnimation(data, text)));

        foreach (var c in running) yield return c;

        if (gameEnd) WinFanfare();
    }

    private IEnumerator ScoreAnimation(PlayerData data, TMP_Text scoreText)
    {
        int gained = ScoreManager.Instance.GetgainedScore(data.playerID);
        int from = Mathf.Max(0, data.score - gained);
        int to = data.score;

        float duration = 2f;
        int lastShown = from;

        scoreText.text = from + "";

        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            int shown = Mathf.RoundToInt(Mathf.Lerp(from, to, t / duration));
            if (shown != lastShown)
            {
                scoreText.text = shown + "";
                lastShown = shown;
            }
            yield return null;
        }
        scoreText.text = to + "";
    }

    private void SendToGame()
    {
        MiniGameSwitcher.Instance.StartRandomMinigame();
    }
    private void RetryLobby()
    {
        ScoreManager.Instance.ResetAllScores();
        MiniGameSwitcher.Instance.StartRandomMinigame();
    }
    private void QuitGame()
    {
        ScoreManager.Instance.RemoveAllPlayers();
        SceneManager.LoadScene("RegisterTest");
    }
    void SetScale(Transform image, int score)
    {
        int winScore = ScoreManager.Instance.GetWinScore();
        float progress = winScore > 0 ? Mathf.Clamp01(score / (float)winScore) : 0f;
        image.localScale = Vector3.one * Mathf.Lerp(minSize, maxSize, progress);
    }
    void OnEnable()
    {
        timer.OnTimerFinished += transition.PlayOutroAnimation;
        transition.EntryFinished += SendToGame;
    }
    void OnDisable()
    {
        timer.OnTimerFinished -= transition.PlayOutroAnimation;
        transition.EntryFinished -= SendToGame;
        transition.OutroFinished -= WinFanfare;
    }
}
