
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private Vector2 playerMoveInput;
    public float speed = 5f;
    public int PlayerID {get; private set; }
    public void Init(int playerID) => PlayerID = playerID;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnMove(InputValue value)
    {
        playerMoveInput = value.Get<Vector2>();
    }

    public void FixedUpdate()
    {
        Vector3 playerDirection = new Vector3(playerMoveInput.x, 0f, playerMoveInput.y);
        rb.linearVelocity = playerDirection * speed;
    }

}
