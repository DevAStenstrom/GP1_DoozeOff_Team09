using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerInputManager))]
public class PlayerCursor : MonoBehaviour
{
    PlayerInputManager input;
    ColorGrid grid;
    LobbyManager lobby;
    int playerID, hoverIndex, joinFrame;
    bool locked;
    public int PlayerID => playerID;
    public bool Locked => locked;

    [SerializeField] Sprite[] playerSprites;

    void UpdateLabel()
    {
        if (playerSprites == null || playerID < 1 || playerID > playerSprites.Length) return;
        GetComponent<UnityEngine.UI.Image>().sprite = playerSprites[playerID - 1];
    }

    [SerializeField] float cornerOffset = 30f;

    void PlaceOnTile()
    {
        
        int i = Mathf.Clamp(playerID - 1, 0, 3);
        Vector3 offset = new Vector3(i % 2 == 0 ? -cornerOffset : cornerOffset, i < 2 ? cornerOffset : -cornerOffset, 0f);
        transform.position = grid.TilePosition(hoverIndex) + transform.parent.TransformVector(offset);
    }
    public Color HoverColor => grid.GetColor(hoverIndex);

    void Awake() => input = GetComponent<PlayerInputManager>();

    public void Init(int id, ColorGrid colorGrid, LobbyManager owner)
    {
        playerID = id;
        UpdateLabel();
        grid = colorGrid;
        lobby = owner;
        joinFrame = Time.frameCount;
        hoverIndex = grid.FirstFree();
        //transform.position = grid.TilePosition(hoverIndex);
        PlaceOnTile();
    }

    void Update()
    {
        if (grid == null || Time.frameCount <= joinFrame) return;
        if(lobby.GetGameStarted()) return;

        if (!locked && input.dpad.performed)
        {
            Vector2 v = input.dpad.ReadValue;
            if (v != Vector2.zero)
            {
                Vector2Int dir = Mathf.Abs(v.x) > Mathf.Abs(v.y)
                    ? new Vector2Int((int)Mathf.Sign(v.x), 0)
                    : new Vector2Int(0, (int)Mathf.Sign(v.y));
                hoverIndex = grid.Move(hoverIndex, dir);
                //transform.position = grid.TilePosition(hoverIndex);
                PlaceOnTile();
                AudioManager.Instance.PlaySound("hover", 0.1f);
            }
            lobby.RestartUI();
        }

        if (input.bButton.performed && !locked && grid.TryClaim(hoverIndex, playerID))
        {
            locked = true;
            ScoreManager.Instance.SetColor(playerID, hoverIndex, grid.GetColor(hoverIndex));
            lobby.CheckAllReady();
            AudioManager.Instance.PlaySound("click", 0.1f);
        }
        else if(input.bButton.performed && lobby.CheckAllReady() && playerID == 1)
        {
            Debug.Log("Starting game!!");
            lobby.StartTransition();
            // AudioManager.Instance.PlaySound("click", 0.1f);
        }

        if (input.aButton.performed)
        {
            if (locked)
            {
                locked = false;
                grid.Release(hoverIndex, playerID);
                ScoreManager.Instance.SetColor(playerID, -1, Color.white);
                lobby.RestartUI();
                AudioManager.Instance.PlaySound("leave", 0.1f);
                lobby.CheckAllReady();
            }
            else 
            {
                lobby.Leave(playerID);
                AudioManager.Instance.PlaySound("leave", 0.1f);
                lobby.CheckAllReady();
            }
        }
    }
    //public void SetPlayerID(int id) => playerID = id;

    public void SetPlayerID(int id)
    {
        playerID = id;
        UpdateLabel();
        PlaceOnTile();
    }
}