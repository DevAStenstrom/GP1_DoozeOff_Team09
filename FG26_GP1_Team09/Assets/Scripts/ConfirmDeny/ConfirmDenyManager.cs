using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ConfirmDenyManager : MonoBehaviour
{

    private List<int> savedCandidates = new List<int>();
    private Dictionary<PlayerData, int> scoreDict = new Dictionary<PlayerData, int>();
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject[] confirmObjs;
    [SerializeField] private GameObject[] denyObjs;
    [SerializeField] private Transform[] playerSpawns;
    [SerializeField] private Timer timer;
    [SerializeField] private SplitScreen splitScreen;
    [SerializeField] private CDUIManager cDUIManager;
    [SerializeField] StartCountdown countdown;
    [SerializeField] TransitionEvents transition;
    [SerializeField] private GameObject playerCanvas;
    private Dictionary<int, TMP_Text> playerTextScores = new Dictionary<int, TMP_Text>();
    static readonly int[] PlacementPoints = { 5, 3, 2, 1 };
    private bool gameStarted;
    // [SerializeField] private LayerMask confirmLayer, denyLayer;

    // on initialization, make a list of like 100 ints that are randomly 1 or 0, 0 being confirm 1 being deny.
    // the list might be subject to change, however i want players to have the same order of items so i dont want to do it in their controllers.
    // in the cd player the player is handed a copied list of that with its initialization.
    // the player will check the first item in the list when they press A, depengin on the int the outcome changes.
    // when the player clears one item, an item will then be instantiated as to not have 400 different GOs.
    // A timer will tick down during the game max 1m min 30s.

    void Start()
    {
        Initialize();
    }

    
    private void Initialize()
    {
        var players = ScoreManager.Instance.GetPlayersByID();
        List<int> candidates = new List<int>();
        for (int i = 0; i < 400; i++) candidates.Add(Random.Range(0, 2));
        savedCandidates = candidates;
        var cameras = splitScreen.GetCameras();

        for (int i = 0; i < players.Count; i++)
        {
            // spawn the player onto the scene with its prefab and paired gamepad
            PlayerInput pi = PlayerInput.Instantiate
            (
                playerPrefab,
                playerIndex: players[i].playerID - 1,
                controlScheme: "Gamepad",
                pairWithDevice: players[i].device
            );

            // move the player to its position on the map
            pi.transform.position = playerSpawns[i].transform.position;
            pi.transform.rotation = playerSpawns[i].rotation;
            pi.transform.SetParent(playerSpawns[i],true);



            //Instantiate the players UI and set it to the correct players camera.
            GameObject playerUI = Instantiate(playerCanvas);
            playerUI.GetComponent<Canvas>().worldCamera = cameras[i];
            playerUI.GetComponent<Canvas>().planeDistance = 1;
            playerUI.transform.Find("Shape/PlayerIDText").GetComponent<TMP_Text>().text = $"P{players[i].playerID}";
            playerUI.transform.Find("Shape/PlayerIDText").GetComponent<TMP_Text>().color = players[i].color;
            playerTextScores.Add(players[i].playerID, playerUI.transform.Find("Image/ScoreText").GetComponent<TMP_Text>());
            playerUI.transform.Find("Image/ScoreText").GetComponent<TMP_Text>().text = "" + 0;
            playerUI.transform.Find("Image").GetComponent<Image>().color = players[i].color;
            playerUI.transform.SetParent(pi.transform);            
            
            // Initialize the player with its player data, the manager code and the list of 1 and 0s that'll be used to spawn
            // identical objects for all players so theres no unfair play.
            pi.GetComponent<CDPlayer>().Initatialize(players[i], this, new List<int>(savedCandidates), playerUI);
            // Add the player to the scoreDict, which will keep track of playerpoints during the game and to give out score at the end.
            scoreDict.Add(players[i],0);
        }
        // Initialize the uiManager and splitscreen which are dynamic depending on player count;
        splitScreen.Apply(players.Count);
        cDUIManager.Initialize(timer, this);
        cDUIManager.ApplyPlayers(players.Count);
    }

    public void AddPoints(PlayerData data, int amount)
    {
        //In case you try and give points to a data that isnt registered then return
        if(!scoreDict.TryGetValue(data, out int old))
        {
            Debug.LogWarning("Couldnt add points to " + data.playerID + " because they do not exist");
            return;
        }            

        // else hand out the points and change tht players score text to increase so its tracked in UI;
        int updated = Mathf.Max(0, old + amount);
        scoreDict[data] = updated;
        if(!playerTextScores.TryGetValue(data.playerID, out TMP_Text text))
        {
            Debug.LogWarning("Couldnt change the score ui because the player id does not exist");
        }
        text.text = scoreDict[data].ToString();

        Debug.Log($"Added points to {data.playerID}, {old} -> {updated}");
    }

    public void StartGame()
    {
        if(!gameStarted)
        {
            gameStarted = true;
            timer.StartTimer();
        }
        else
        {
            
        }
    }

    public bool GetStarted()
    {
        return gameStarted;
    }

    public GameObject GetRandomConfirm()
    {
        return confirmObjs[Random.Range(0, confirmObjs.Length)];
    }
    public GameObject GetRandomDeny()
    {
        return denyObjs[Random.Range(0, denyObjs.Length)];
    }

    public void GameDone()
    {
        if (!gameStarted) return;
        gameStarted = false;

        var ranking = scoreDict.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key.playerID).ToList();

        int lastScore = -1;
        int lastPoints = 0;

        for (int i = 0; i < ranking.Count; i++)
        {
            PlayerData player = ranking[i].Key;
            int score = ranking[i].Value;

            int points = score == lastScore ? lastPoints : PlacementPoints[Mathf.Min(i, PlacementPoints.Length - 1)];

            ScoreManager.Instance.AddScore(player.playerID, points);

            lastScore = score;
            lastPoints = points;
        }
        ScoreManager.Instance.IncreaseGamesPlayed();
        AudioManager.Instance.PlaySound("whistle",0.075f);
        transition.PlayOutroAnimation();
    }
    void GoToScoreboard()
    {
        SceneManager.LoadScene("ScoreManager");
    }

    void OnEnable()
    {
        transition.OutroFinished += countdown.Begin;
        timer.OnTimerFinished += GameDone;
        countdown.Finished += StartGame;
        transition.EntryFinished += GoToScoreboard;
    } 
    void OnDisable()
    {
        transition.OutroFinished -= countdown.Begin;
        timer.OnTimerFinished -= GameDone;
        countdown.Finished -= StartGame;
        transition.EntryFinished -= GoToScoreboard;
    }
}
