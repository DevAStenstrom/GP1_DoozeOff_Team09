using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class AutoRunPlayerMovement : MonoBehaviour
{
    public float speed = 6f;
    private Rigidbody rb;
    [SerializeField] float minXValueAllowed = -4.6f;
    [SerializeField] float maxXValueAllowed = 4.3f;
    Gamepad gamepad;
    float trackX;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Init(Gamepad pad, float x)
    {
        gamepad = pad;
        trackX = x;
    }
  void FixedUpdate()
    {
        if (gamepad == null)
        {
            return;    
        }

        float moveOnX = 0f;
        
        if (gamepad.buttonSouth.isPressed)
        {
            moveOnX = -2f;
        }

        if (gamepad.buttonEast.isPressed)
        {
            moveOnX = 2f;
        }

        float minX = trackX + minXValueAllowed;
        float maxX = trackX + maxXValueAllowed;

        Vector3 velocity = rb.linearVelocity;
        velocity.x = moveOnX * speed;

        // Restricting the player on how far out they can move on the X-axis so they stay inbound of the playable terrain.
        if ((rb.position.x <= minX && moveOnX < 0) || (rb.position.x >= maxX && moveOnX > 0))
        {
            velocity.x = 0;
        }

        rb.linearVelocity = velocity;
    }
}
