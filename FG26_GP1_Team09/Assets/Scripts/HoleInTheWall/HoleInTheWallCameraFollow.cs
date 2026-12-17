using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class HoleInTheWallCameraFollow : MonoBehaviour
{
    //serialize fields
    [SerializeField] private HoleInTheWallManager gameManager;

    //private vars
    private Transform platform;
    private Vector3 previousPlatformPosition;
    private bool hasPreviousPlatformPosition;

    private void Awake()
    {
        //if the game manager is null then find it
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<HoleInTheWallManager>();
        }

    }

    private void LateUpdate()
    {
        //if the gamemanager is still null then try to find it again or return if it cant be found
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<HoleInTheWallManager>();
            if (gameManager == null)
            {
                return;
            }
        }

        //gets the first platform and if its null then set platform and previouse plat pos to null & false then return
        Transform currentPlatform = GetFirstSpawnedPlatform();
        if (currentPlatform == null)
        {
            platform = null;
            hasPreviousPlatformPosition = false;
            return;
        }

        //if the platform is not the currentplatform or hasPreviousPlatformPosition is false then set the platform to this platform
        if (platform != currentPlatform || !hasPreviousPlatformPosition)
        {
            platform = currentPlatform;
            previousPlatformPosition = platform.position;
            hasPreviousPlatformPosition = true;
            return;
        }

        //gets how far the platform has moved
        Vector3 platformMovement = currentPlatform.position - previousPlatformPosition;
        //sets the camera position to the platform movement
        transform.position += platformMovement;
        //sets the last plat pos to the new pos
        previousPlatformPosition = currentPlatform.position;
    }

    private Transform GetFirstSpawnedPlatform()
    {
        //if none have spawned then return null
        if (gameManager.spawnedPlayers.Count == 0)
        {
            return null;
        }

        //gets the first spawned player
        PlayerInput input = gameManager.spawnedPlayers[0].Input;
        if (input == null)
        {
            return null;
        }

        //gets the HoleInTheWallPlayerMovement from the player and returns the platform group that the player belongs too else return null
        HoleInTheWallPlayerMovement movement = input.GetComponent<HoleInTheWallPlayerMovement>();
        if (movement != null)
        {
            return movement.PlatformGroupTransform;
        }

        return null;
    }
}
