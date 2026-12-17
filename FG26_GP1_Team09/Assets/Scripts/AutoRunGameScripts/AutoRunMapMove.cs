using UnityEngine;

// Handles the movement of the map (since the map moves towards the player, player doesn't move, makes the illusion of player running)
public class AutoRunMapMove : MonoBehaviour
{

    private Rigidbody rb;
    private Vector3 direction = Vector3.forward;        // Direction of the maps movement
   
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void FixedUpdate()
    {   
        // Moving the map through it's Rigidbody
        rb.MovePosition(rb.position + direction * AutoRunGameSpeed.Speed * Time.fixedDeltaTime);
    }

    // If the map prefab touches the collider that is tagged with "Destroy" the map prefab gets destroyed. Handling garbage collection.
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Destroy"))
        {
            Destroy(gameObject);
        }
    }
}
