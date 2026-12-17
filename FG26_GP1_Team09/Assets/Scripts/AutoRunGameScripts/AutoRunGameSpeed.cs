using UnityEngine;


// Scripts that handles the acceleration of the game speed in the auto run game
public class AutoRunGameSpeed : MonoBehaviour
{

    public static float Speed {get; private set; }
    [SerializeField] float startSpeed = -14;
    [SerializeField] float acceleration = 0.2f;
    [SerializeField] float accelerationInterval = 2f;
    [SerializeField] float accelerationCooldown;
    [SerializeField] float maxSpeed = 30f;
   
    // The map moves at a set speed from the get go that later updates every 2 seconds
    void Awake()
    {
        Speed = startSpeed;
    }
    void Update()
    {
        if (accelerationCooldown > 0)                       // Decreasing acceleration cooldown if cooldown is bigger than 0
        {
            accelerationCooldown -= Time.deltaTime;         // Cooldown decrease
        }

        if (accelerationCooldown <= 0)                      // If cooldown is 0 or below 0 we increase speed
        {
            Speed -= acceleration;                          // Making speed more negative since map moves in negative direction on Z-axis
            accelerationCooldown = accelerationInterval;    // Resetting the acceleration cooldown
        }
    }
}
