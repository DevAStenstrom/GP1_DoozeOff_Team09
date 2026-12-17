using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] LobbyManager lobbyManager;
    [SerializeField] CanvasGroup preGameCanvas;
    [SerializeField] CanvasGroup menuCanvas;
    [SerializeField] GameObject hostPlayer;
    [SerializeField] InputSystemUIInputModule uiModule;
    [SerializeField] GameObject firstMenuButton;

    InputAction joinAction;
    PlayerInput hostInput;

    void Awake() => joinAction = new InputAction("Join", InputActionType.Button, "<Gamepad>/buttonEast");
    void OnDestroy() => joinAction.Dispose();

    void Start()
    {
        uiModule.enabled = false; 
        ScoreManager.Instance.KeepOnlyPlayer(1);


        if(ScoreManager.Instance.HasPlayer(1))
        {
            SpawnHost(ScoreManager.Instance.GetPlayerDataByID(1));
        }
        ShowMenu();
    }

    void OnJoin(InputAction.CallbackContext ctx)
    {
        if(ScoreManager.Instance.HasPlayer(1)) return;

        InputDevice device = ctx.control.device;
        var sm = ScoreManager.Instance;        
        
        int id = sm.RegisterPlayer(device);
        if (id == -1) return;

        SpawnHost(sm.GetPlayerDataByID(id));
    }

    void SpawnHost(PlayerData data)
    {
        PlayerInput pi = PlayerInput.Instantiate(
            hostPlayer,
            playerIndex: data.playerID - 1,
            controlScheme: "Gamepad",
            pairWithDevice: data.device);

        pi.neverAutoSwitchControlSchemes = true;
        pi.actions.devices = new[] { data.device };
        pi.uiInputModule = uiModule;
        uiModule.enabled = true;
    }

    public void ShowPreGame()
    {
        SetCanvas(menuCanvas, false);
        SetCanvas(preGameCanvas, true);
        lobbyManager.enabled = true;
    }

    void ShowMenu()
    {
        lobbyManager.enabled = false;
        lobbyManager.KickAllExcept(1);
        SetCanvas(preGameCanvas, false);
        SetCanvas(menuCanvas, true);
        EventSystem.current.SetSelectedGameObject(firstMenuButton);
    }

    static void SetCanvas(CanvasGroup g, bool on)
    {
        g.alpha = on ? 1f : 0f;
        g.interactable = on;
        g.blocksRaycasts = on;
    }

    void OnEnable()
    {
        joinAction.performed += OnJoin;
        joinAction.Enable();
        lobbyManager.HostLeft += ShowMenu;
    }

    void OnDisable()
    {
        joinAction.performed -= OnJoin;
        joinAction.Disable();
        lobbyManager.HostLeft -= ShowMenu;
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}
