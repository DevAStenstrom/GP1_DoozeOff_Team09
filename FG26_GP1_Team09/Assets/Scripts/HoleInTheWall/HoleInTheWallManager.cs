using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HoleInTheWallManager : MonoBehaviour
{
    
    //serialized fields
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject platform;
    [SerializeField] private MinigameSpawner minigameSpawner;
    [SerializeField] private float platformRowSpacing = 3f;
    [SerializeField] private StartCountdown countDownTimer;
    [SerializeField] private AudioClip Music; 
    [SerializeField] private float startSpeed = 3f;
    [SerializeField] private ShapesConnectedToColors playerShapes;
    [SerializeField] GameObject[] pointUIs;
    
    private float currentTimeScale = 1;
    private int lastTimerInterval;
    
    //private vars
    private static readonly int[] PlacementPoints = { 5, 3, 2, 1 };
    private readonly Dictionary<PlayerData, int> scores = new();
    private Timer timer;
    private bool gameStarting;
    private Dictionary<int,TMP_Text> idToTexts  = new();

    //public vars
    public bool gameStarted;
    public readonly List<PlayerAtRuntime> spawnedPlayers = new();

    //public Runtime Player class
    public class PlayerAtRuntime
    {
        public PlayerData Data;
        public PlayerInput Input;
    }
    
    private GameObject[] wallPrefabs;
    private Transform wallSpawnPoint;

    
    public void SpawnRandomWall()
    {
        //if there is no spawnpoint or no prefabs exists then return
        if (wallSpawnPoint == null || wallPrefabs == null || wallPrefabs.Length == 0)
        {
            return;
        }

        //gets a random prefab from the arrau
        GameObject prefab = wallPrefabs[UnityEngine.Random.Range(0, wallPrefabs.Length)];
        if (prefab == null)
        {
            return;
        }

        //spawns the wall position 50 below on y-axis and then tween the wall to the new position
        GameObject Wall = Instantiate(prefab, wallSpawnPoint.position - new Vector3(0,50,0), wallSpawnPoint.rotation);
        Wall.transform.DOMoveY(wallSpawnPoint.position.y, 0.5f / Time.timeScale, true);
    }

    private void Awake()
    {
        //ties the timer and minigamespawner to vars
        timer = GetComponent<Timer>();
        if (minigameSpawner == null)
        {
            minigameSpawner = GetComponent<MinigameSpawner>();
        }

        //if the minigamespawner is not null then set it to null to prevent duplicate spawns
        if (minigameSpawner != null)
        {
            minigameSpawner.enabled = false;
        }
    }

    //enable and disable timer subscriptions
    private void OnEnable()
    {
        if (countDownTimer != null)
        {
            countDownTimer.Finished += OnCountdownFinished;
        }

        if (timer != null)
        {
            timer.OnTimerFinished += GameDone;
        }
    }

    private void OnDisable()
    {
        if (countDownTimer != null)
        {
            countDownTimer.Finished -= OnCountdownFinished;
        }

        if (timer != null)
        {
            timer.OnTimerFinished -= GameDone;
        }
    }

    
    private void OnCountdownFinished()
    {
        //when the countdown timer finishes then set the game started to true and start the timer
        gameStarting = false;
        gameStarted = true;
        if (timer != null)
        {
            timer.StartTimer();
            lastTimerInterval = Mathf.CeilToInt(timer.GetTime() / 10f);
        }
    }

    private void Start()
    {
        //if the scoremanager does not exist then returns
        if (ScoreManager.Instance == null)
        {
            return;
        }

        //starts music
        MusicPlayer.Instance.Play(Music);
        
        //grabs the Wall prefabs except ToMakeANewWall prefab
        wallPrefabs = Resources.LoadAll<GameObject>("HITW_Walls").Where(s => s.name != "ToMakeANewWall").ToArray();
        
        //registers the connected devices and spawn the players
        RegisterConnectedDevices();
        SpawnPlayers();
    }

    private void RegisterConnectedDevices()
    {
        //gets each gamepad that is connected and registers it through the score manager
        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.added && !ScoreManager.Instance.IsDeviceRegistered(gamepad))
            {
                ScoreManager.Instance.RegisterPlayer(gamepad);
            }
        }

        //does the same for keyboard for testing purposes
        if (ScoreManager.Instance.PlayerCount == 0 && Keyboard.current != null)
        {
            ScoreManager.Instance.RegisterPlayer(Keyboard.current);
        }
    }

    private void SpawnPlayers()
    {
        //if no playerprefab is assigned then return
        if (playerPrefab == null)
        {
            return;
        }

        //gets each player by their id through score manager
        List<PlayerData> players = ScoreManager.Instance.GetPlayersByID();
        for (int i = 0; i < players.Count; i++)
        {
            //if the devices data is null then continue
            PlayerData data = players[i];
            if (data.device == null)
            {
                continue;
            }

            //spawns the player with PlayerInput and pairs it to the device
            PlayerInput input = PlayerInput.Instantiate(playerPrefab, playerIndex: i, pairWithDevice: data.device);
            //if the input is somehow null then continue
            if (input == null)
            {
                continue;
            }

            //sets the color to the players selected color
            SkinnedMeshRenderer renderer = input.GetComponentInChildren<SkinnedMeshRenderer>();
            renderer.material.color = data.color;

            AutoRunPlayerColor tag = input.GetComponentInChildren<AutoRunPlayerColor>();
            if (tag != null)
            {
                tag.SetPlayerIdLabel(data.playerID, data.color);
                tag.SetShape(playerShapes.GetShape(data.colorIndex), data.color);
            }

            //registers the spawned player
            RegisterSpawnedPlayer(data, input);
            AddPoints(data);
        }
    }

    public void RegisterSpawnedPlayer(PlayerData data, PlayerInput input)
    {
        //gets the movement script
        HoleInTheWallPlayerMovement movement = input.GetComponent<HoleInTheWallPlayerMovement>();
        
        //if the movement exists and the platforms prefab exists then set the movement scripts manager to this script
        //and gets an offset based on how many platforms are already spawned then spawn the platform with that offset
        if (movement != null && platform != null)
        {
            movement.SetManager(this);
            Vector3 rowOffset = Vector3.back * (spawnedPlayers.Count * platformRowSpacing);
            movement.SpawnPlatforms(platform, rowOffset);
        }

        //gets the collission script if its not null then set this as the manager
        HoleInTheWallPlayerCollision collision = input.GetComponentInChildren<HoleInTheWallPlayerCollision>();
        if (collision != null)
        {
            collision.SetManager(this);
        }

        /*
        //registers the player to the health system and set the gamemanager to this
        if (HealthSystem.Instance != null)
        {
            foreach (Image image in GameObject.FindObjectsByType<Image>(FindObjectsSortMode.None))
            {
                if (image.type == Image.Type.Filled)
                {
                    HealthSystem.Instance.RegisterPlayer(data, input);
                }
            }
        }*/

        //adds the runtime player to the spawned players list
        spawnedPlayers.Add(new PlayerAtRuntime { Data = data, Input = input });
        
        //when the first player has spawned gets wallSpawnPoint from the platform prefab
        if (spawnedPlayers.Count == 1 && movement != null)
        {
            Transform firstPlatform = movement.FirstPlatformTransform;
            if (firstPlatform != null)
            {
                Transform platformGroup = movement.PlatformGroupTransform;
                //the wallSpawnPoint is selected if it can get a Transform in the child and the child is named WallSpawn and the parent is not the root of the prefab
                wallSpawnPoint = platformGroup != null ? platformGroup.GetComponentsInChildren<Transform>(true).FirstOrDefault(child => child.name == "WallSpawn" && child.parent != platformGroup) : null;
                //if a valid spawnpoint is found then set the parent to the firstplatform and the localPosition to 0,0,10f aka a bit infront of the platform
                if (wallSpawnPoint != null)
                {
                    wallSpawnPoint.SetParent(firstPlatform, false);
                    wallSpawnPoint.localPosition = new Vector3(0f, 0f, 10f);
                }
            }
        }

        //if the first player has spawned then spawn a random wall
        if (spawnedPlayers.Count == 1)
        {
            //SpawnRandomWall();
        }
        
        //sets the current score to 0
        scores[data] = 0;
    }

    //returns the data of the player
    public PlayerData GetPlayerData(PlayerInput input)
    {
        return spawnedPlayers.FirstOrDefault(player => player.Input == input)?.Data;
    }

    private void AddPoints(PlayerData data)
    {
        //if the player text does not exist in the dictionary then add it to the player id key
        if (!idToTexts.ContainsKey(data.playerID))
        {
            GameObject playerUI = pointUIs[data.playerID - 1];
            playerUI.SetActive(true);
            TMP_Text playerText = playerUI.transform.Find("PlayerText").GetComponent<TMP_Text>();
            playerUI.GetComponent<Image>().color = data.color;
            playerUI.GetComponent<Image>().sprite = playerShapes.GetShape(data.colorIndex);
            if (data.color != new Color(0,0,0,0))
            {
                playerText.color = data.color;
            }
            else
            {
                playerText.color = new Color(218,0,255,255);
            }
            idToTexts.Add(data.playerID, playerText);
        }
        //sets the text
        idToTexts[data.playerID].text = $"P{data.playerID}: " + scores[data].ToString();
    }
    
    public void AddScoreToPlayer(PlayerData data, int amount)
    {
        //if there is data and it has a score then set the new score to the old + new amount 
        if (data != null && scores.TryGetValue(data, out int score))
        {
            scores[data] = Mathf.Max(0, score + amount);
            AddPoints(data);
            Debug.Log($"Added {amount} to player {data.playerID} total: {scores[data]}");
        }
    }

    public bool HasWallPassedAllPlayerPlatforms(float wallZ)
    {
        //if no players are spawned then the walls have not passed and returns false
        if (spawnedPlayers.Count == 0)
        {
            return false;
        }

        //gets each player
        foreach (PlayerAtRuntime player in spawnedPlayers)
        {
            //if the input exists then set the movement script else set it too null
            HoleInTheWallPlayerMovement movement = player.Input != null ? player.Input.GetComponent<HoleInTheWallPlayerMovement>() : null;

            //if the movementscript exists or the walls z is not past the platforms z then return false else return true
            if (movement == null || !movement.TryGetPlatformZ(out float platformZ) || wallZ >= platformZ)
            {
                return false;
            }
        }
        return true;
    }
    

    private void Update()
    {
        //if the game is not started and players are spawned and the startbutton was pressed then start the game
        if (!gameStarted && spawnedPlayers.Count > 0)// && StartButtonPressed())
        {
            StartGame();
        }

        //if the game is started and the timer is on
        if (gameStarted && timer != null)
        {
            //example interval of 6 seconds by getting the time aka ~60 then dividing by 10 and rounding it
            int timerInterval = Mathf.CeilToInt(timer.GetTime() / 10f);
            
            if (timerInterval < lastTimerInterval)
            {
                //if the timer is up then reset the timer to the interval and updating the timescale
                lastTimerInterval = timerInterval;
                Debug.Log(timer.GetTime());
                Time.timeScale += 1.25f;

            }
        }
        
        currentTimeScale = Time.timeScale;
    }
    
    public void StartGame()
    {
        //if game has started or game is starting then return else set the gameStarting to true and start the countdown timer
        if (gameStarted || gameStarting)
        {
            return;
        }

        Time.timeScale = startSpeed;
        gameStarting = true;
        countDownTimer.Begin();
    }

    public void GameDone()
    {
        //if the game was started then set to false and add scores to each player
        if (!gameStarted)
        {
            return;
        }

        Time.timeScale = 1;
        gameStarted = false;
        AddPlacementPoints();
    }

    private void AddPlacementPoints()
    {
        if (ScoreManager.Instance == null)
        {
            return;
        }

        //gets the ranking by getting the highest score first & if there is an tie then sort by their player id and convert to list
        List<KeyValuePair<PlayerData, int>> ranking = scores.OrderByDescending(entry => entry.Value).ThenBy(entry => entry.Key.playerID).ToList();

        //sets default values
        int previousScore = -1;
        int previousPoints = 0;
        
        //goes through the rankings list and adds points based on the best points and sends that to the score manager and also updates the variables
        for (int i = 0; i < ranking.Count; i++)
        {
            int points = ranking[i].Value == previousScore ? previousPoints : PlacementPoints[Mathf.Min(i, PlacementPoints.Length - 1)];
            ScoreManager.Instance.AddScore(ranking[i].Key.playerID, points);
            previousScore = ranking[i].Value;
            previousPoints = points;
        }
        //increases the games played
        ScoreManager.Instance.IncreaseGamesPlayed();
        
        //loads the scoremanager scene
        SceneManager.LoadScene("ScoreManager");
    }
}
