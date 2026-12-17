using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJoin : MonoBehaviour
{
    [InfoBox("Will send 'SpawnPlayers(List<GameObject>)' as a message." +
             "\nAlso sends 'SpawnPlayersData(List<JoinedPlayerData>)' as a message if you want player data" +
             "\nHave the GameManager as a child or on this object.")]
    public GameObject player;
    [InfoBox("If you want a default player in the scene")]
    public GameObject defaultPlayer;
    public bool hasSplitscreen;

    public bool debug;
    [SerializeField] private ShapesConnectedToColors playerShapes;
    
    [Foldout("Debug")]
    public bool twoPlayers;
    [Foldout("Debug")]
    public Scheme scheme;
    [Foldout("Debug")]
    [ShowIf("twoPlayers")] public Scheme scheme2;

    void Start()
    {
        if(debug || ScoreManager.Instance == null)
            return;
        
        SpawnAllPlayers();
    }
    
    /// <summary>
    /// Spawns the players and saves it in a list. Also sets up the PlayerInputManager and sends a message
    /// </summary>
    void SpawnAllPlayers()
    {
        var manager = UnityEngine.InputSystem.PlayerInputManager.instance;
        manager.playerPrefab = player;
        manager.splitScreen = hasSplitscreen;
        
        if(debug || ScoreManager.Instance == null)
            return;

        List<PlayerData> data = ScoreManager.Instance.GetPlayersByID();
        
        RemoveOldPlayers();
        
        List<GameObject> players = new List<GameObject>();
        List<JoinedPlayerData> jpd = new List<JoinedPlayerData>();
        
        // if you have a default player in the scene, skip spawning it and add it to the list
        int index = defaultPlayer != null ? 1 : 0;
        if(index == 1)
        {
            AssignDevice(defaultPlayer, data[0].device);
            players.Add(defaultPlayer);
            jpd.Add(new JoinedPlayerData(defaultPlayer, data[0]));
        }
        
        for (int i = index; i < data.Count; i++)
        {
            players.Add(JoinPlayer(data[i].device));
            jpd.Add(new JoinedPlayerData(players[i], data[i]));
        }

        SetupHUDs(jpd);
        
        
        BroadcastMessage("SpawnPlayers", players, SendMessageOptions.DontRequireReceiver);
        BroadcastMessage("SpawnPlayersData", jpd, SendMessageOptions.DontRequireReceiver);
    }

    /// <summary>
    /// Get rid of every PlayerInput that isn't the default player, e.g. players kept alive
    /// </summary>
    void RemoveOldPlayers()
    {
        // Copy the list, because disabling a PlayerInput removes it from PlayerInput.all
        foreach (PlayerInput input in new List<PlayerInput>(PlayerInput.all))
        {
            if(defaultPlayer != null && input.transform.IsChildOf(defaultPlayer.transform))
                continue;
            
            // Disabling unpairs its devices right away. Destroy alone waits until the end of the frame,
            // so the devices would still be taken when we join the new players below.
            input.gameObject.SetActive(false);
            Destroy(input.gameObject);
        }
    }

    /// <summary>
    /// Pairs a device with a player that already exists, and removes the devices it had before
    /// </summary>
    void AssignDevice(GameObject playerObject, InputDevice device)
    {
        if (device == null)
        {
            Debug.LogWarning($"PlayerJoin: no device to give to '{playerObject}'");
            return;
        }
        
        PlayerInput input = playerObject.GetComponent<PlayerInput>();
        if (input == null)
        {
            Debug.LogWarning($"PlayerJoin: '{playerObject.name}' has no PlayerInput.", playerObject);
            return;
        }
        
        // Unpairs the devices it had, pairs this one and picks the control scheme that fits it
        input.SwitchCurrentControlScheme(device);
    }

    // Spawns the player and sets it up
    GameObject JoinPlayer(InputDevice device)
    {
        if (device == null)
        {
            Debug.LogWarning("PlayerJoin: a player has no device (was it disconnected?).");
            return null;
        }
        
        PlayerInput input = UnityEngine.InputSystem.PlayerInputManager.instance.JoinPlayer(
            playerIndex: -1,
            splitScreenIndex: -1,
            controlScheme: null,
            pairWithDevice: device);

        if (input == null)
        {
            Debug.LogWarning($"PlayerJoin: PlayerInputManager refused to join a player with {device.displayName}. " +
                             "Check Max Player Count and that the prefab has a PlayerInput.");
            
            return null;
        }
        
        return input.gameObject;
    }
    
    /// <summary>
    /// Spawns the players for testing, e.g. testing with keyboard
    /// </summary>
    [Button("Debug Join", enabledMode: EButtonEnableMode.Playmode)]
    public void DebugSpawn()
    {
        var manager = UnityEngine.InputSystem.PlayerInputManager.instance;
        manager.playerPrefab = player;
        
        List<GameObject> players = new List<GameObject>();
        List<JoinedPlayerData> jpd = new List<JoinedPlayerData>();
        
        // if you have a default player in the scene, then add it to the list
        players.Add(defaultPlayer != null ? defaultPlayer : DebugJoin(scheme));
        jpd.Add(new JoinedPlayerData(players[0], new PlayerData(){playerID = 0, color = Color.blue}));
        if(twoPlayers)
        {
            players.Add(DebugJoin(scheme2));
            jpd.Add(new JoinedPlayerData(players[1], new PlayerData(){playerID = 1}));
        }
        SetupHUDs(jpd);
        
        BroadcastMessage("SpawnPlayers", players, SendMessageOptions.DontRequireReceiver);
        BroadcastMessage("SpawnPlayersData", jpd, SendMessageOptions.DontRequireReceiver);
    }

    // Spawns the player and sets it up.
    // Is in a different method because it uses another way to set the control scheme
    GameObject DebugJoin(Scheme s)
    {
        InputDevice device = s == Scheme.Gamepad ? FindFreeGamepad() : Keyboard.current;
        if (device == null)
        {
            Debug.LogWarning($"No device free for {s}");
            return null;
        }

        return UnityEngine.InputSystem.PlayerInputManager.instance.JoinPlayer(
            controlScheme: s.ToString(),
            pairWithDevice: device).gameObject;
    }

    Gamepad FindFreeGamepad()
    {
        foreach (var pad in Gamepad.all)
        {
            if(PlayerInput.FindFirstPairedToDevice(pad) == null)
                return pad;
        }
        
        return null;
    }

    void SetupHUDs(List<JoinedPlayerData> jpd)
    {
        foreach (JoinedPlayerData j in jpd)
        {
            if (j.player == null) continue;

            BoatUI hud = j.player.GetComponentInChildren<BoatUI>(true);
            PlayerInput input = j.player.GetComponent<PlayerInput>();
            if (hud == null || input == null) continue;

            hud.Setup(j.data, playerShapes.GetShape(j.data.colorIndex));
        }
    }

    public enum Scheme
    {
        Gamepad,
        Keybord,
        Keybord2
    }
}

public class JoinedPlayerData
{
    public GameObject player;
    public PlayerData data;
    public JoinedPlayerData(GameObject player, PlayerData data)
    {
        this.player = player;
        this.data = data;
    }
}
