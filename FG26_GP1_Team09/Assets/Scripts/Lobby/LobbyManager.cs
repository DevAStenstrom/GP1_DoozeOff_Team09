using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] private GameObject cursorPrefab;
    [SerializeField]  private ColorGrid colorGrid;
    [SerializeField] private Transform cursorHolder;
    [SerializeField] private LobbyUI lobbyUI;
    [SerializeField] private TransitionEvents transition;
    [SerializeField] private LobbyBed bedPrefab;
    [SerializeField] private Transform[] bedSpots;
    [SerializeField] GameObject allReadyText;

    LobbyBed[] beds;
    InputAction joinAction;
    readonly Dictionary<int, PlayerCursor> cursors = new();
    public event System.Action HostLeft;
    private bool gameStarted = false;

    void Awake()
    {
        joinAction = new InputAction("Join", InputActionType.Button, "<Gamepad>/buttonEast");
        beds = new LobbyBed[bedSpots.Length];
    }

    void Start()
    {
        RestartUI();
    }

    void OnEnable()
    {

        joinAction.performed += OnJoin;
        joinAction.Enable();
        EnableAllCursors();
        transition.EntryFinished += SendToGame;

        foreach (PlayerData p in ScoreManager.Instance.GetPlayersByID())
        if (!cursors.ContainsKey(p.playerID)) SpawnCursor(p);

        RestartUI();
    }
    void OnDisable() { joinAction.performed -= OnJoin; joinAction.Disable(); transition.EntryFinished -= SendToGame;}
    void OnDestroy() => joinAction.Dispose();

    void OnJoin(InputAction.CallbackContext ctx)
    {
        var sm = ScoreManager.Instance;
        InputDevice device = ctx.control.device;

        int id = sm.GetPlayerIDByGamepad(device);
        if (id == -1) id = sm.RegisterPlayer(device);
        if (id == -1) return;
        if (cursors.ContainsKey(id)) return;

        SpawnCursor(sm.GetPlayerDataByID(id));
        RestartUI();
    }
    void SpawnCursor(PlayerData data)
    {
        PlayerInput pi = PlayerInput.Instantiate(
            cursorPrefab,
            playerIndex: data.playerID - 1,
            controlScheme: "Gamepad",
            pairWithDevice: data.device);

        pi.neverAutoSwitchControlSchemes = true;
        pi.actions.devices = new[] { data.device };
        pi.transform.SetParent(cursorHolder, false);

        var cursor = pi.GetComponent<PlayerCursor>();
        cursor.Init(data.playerID, colorGrid, this);
        cursors[data.playerID] = cursor;
    }

    public void Leave(int id)
    {
        PlayerCursor host = GetCursor(1);
        if (id == 1 && host != null && !host.Locked)
        {
            RemoveAllCursors();
            ScoreManager.Instance.KeepOnlyPlayer(1);
            colorGrid.ClearAll();
            RestartUI();
            HostLeft?.Invoke();
            return;
        }

        Dictionary<int, int> map = ScoreManager.Instance.RemovePlayer(id);

        if (cursors.TryGetValue(id, out PlayerCursor leaving))
        {
            Destroy(leaving.gameObject);
            cursors.Remove(id);
        }

        colorGrid.RemapOwners(map);

        var remaining = new List<KeyValuePair<int, PlayerCursor>>(cursors);
        cursors.Clear();
        foreach (var kv in remaining)
        {
            int newID = map.TryGetValue(kv.Key, out int n) ? n : kv.Key;
            kv.Value.SetPlayerID(newID);
            cursors[newID] = kv.Value;
        }

        RestartUI();
    }
    void RemoveAllCursors()
    {
        foreach (PlayerCursor c in cursors.Values)
        {
            var pi = c.GetComponent<PlayerInput>();
            if (pi != null) pi.user.UnpairDevices();
            Destroy(c.gameObject);
        }
        cursors.Clear();
    }

    public bool CheckAllReady()
    {
        RestartUI();
        if (ScoreManager.Instance.AllPlayersHaveColor()) 
        {
            Debug.Log("Everyone ready");
            allReadyText.SetActive(true);
            return true;
        }
        else 
        {
            allReadyText.SetActive(false);
            return false;
        }
        
    }

    public void RestartUI()
    {
        lobbyUI.UpdateUI(cursors.Values);
        UpdateBeds();
    }
    void UpdateBeds()
    {
        if (beds == null) return;

        for (int i = 0; i < bedSpots.Length; i++)
        {
            PlayerCursor cursor = GetCursor(i + 1);

            if (cursor == null)
            {
                if (beds[i] != null) { Destroy(beds[i].gameObject); beds[i] = null; }
                continue;
            }

            if (beds[i] == null)
                beds[i] = Instantiate(bedPrefab, bedSpots[i].position, bedSpots[i].rotation, bedSpots[i]);

            beds[i].SetColor(cursor.HoverColor);
        }
    }

    public void KickAllExcept(int keepID)
    {
        ScoreManager.Instance.KeepOnlyPlayer(keepID);

        foreach (int id in new List<int>(cursors.Keys))
        {
            if (id == keepID) continue;
            Destroy(cursors[id].gameObject);
            cursors.Remove(id);
        }
        RestartUI();
    }

    private PlayerCursor GetCursor(int id)
    {
        cursors.TryGetValue(id, out PlayerCursor cursor);
        return cursor;
    }
    public void StartTransition()
    {
        gameStarted = true;
        transition.PlayOutroAnimation();
    }
    private void SendToGame()
    {
        MiniGameSwitcher.Instance.StartRandomMinigame();
    }
    public bool GetGameStarted()
    {
        return gameStarted;
    }

    public void DisableAllCursors() { foreach (var cursor in cursors.Values) cursor.enabled = false; }
    public void EnableAllCursors() { foreach (var cursor in cursors.Values) cursor.enabled = true; }

    public void CloseGame()
    {
        Application.Quit();
    }
}