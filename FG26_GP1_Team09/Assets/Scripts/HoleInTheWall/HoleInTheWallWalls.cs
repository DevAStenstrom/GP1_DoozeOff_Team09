using UnityEngine;

public class HoleInTheWallWalls : MonoBehaviour
{
    private HoleInTheWallManager gameManager;

    private void Awake()
    {
        //gets the game manager script
        gameManager = FindFirstObjectByType<HoleInTheWallManager>();
    }

    private void Update()
    {
        //if the gamemanager is null then try to find it again
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<HoleInTheWallManager>();
        }

        //if the wall has passed the transform z point the destroy the wall
        if (gameManager != null && gameManager.HasWallPassedAllPlayerPlatforms(transform.position.z))
        {
            //gameManager.SpawnRandomWall();
            Destroy(gameObject);
        }
    }
}
