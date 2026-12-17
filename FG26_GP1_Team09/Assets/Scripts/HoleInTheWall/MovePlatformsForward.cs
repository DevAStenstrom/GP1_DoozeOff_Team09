using UnityEngine;

public class MovePlatformsForward : MonoBehaviour
{
    [SerializeField] private HoleInTheWallManager gameManager;
    [SerializeField] private float speed = 5f;

    private void Awake()
    {
        //sets the game manger
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<HoleInTheWallManager>();
        }
    }

    public void SetManager(HoleInTheWallManager manager)
    {
        //sets the game manger
        gameManager = manager;
    }

    private void Update()
    {
        //moves the platform forward if the game is started
        if (gameManager != null && gameManager.gameStarted)
        {
            transform.position += Vector3.forward * speed * Time.deltaTime;
        }
    }
}
