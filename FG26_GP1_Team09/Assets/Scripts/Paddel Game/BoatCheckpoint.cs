using System.Collections.Generic;
using UnityEngine;

public class BoatCheckpoint : MonoBehaviour
{
    List<GameObject> playersPassed = new();
    
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BoatController>() && !HasPlayerPassed(other.gameObject))
        {
            BoatController controller = other.GetComponent<BoatController>();
            controller.checkpointIndex++;
            
            playersPassed.Add(other.gameObject);
        }
    }

    bool HasPlayerPassed(GameObject player)
    {
        return playersPassed.Contains(player);
    }
}
