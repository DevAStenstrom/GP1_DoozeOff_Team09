using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class HoleInTheWallPlayerCollision : MonoBehaviour
{
    private HoleInTheWallManager gameManager;
    private PlayerInput playerInput;
    
    private bool recentlyTouched = false;
    [SerializeField] private int scoreToGive = 1;

    private void Awake()
    {
        //gets the player
        playerInput = GetComponentInParent<PlayerInput>();
    }

    public void SetManager(HoleInTheWallManager manager)
    {
        //sets the manager to HITW manager
        gameManager = manager;
    }

    IEnumerator FlashRed(GameObject gameObject)
    {
        //gets the renderer of the player and the color from the player data
        SkinnedMeshRenderer renderer = gameObject.GetComponent<SkinnedMeshRenderer>();
        PlayerData player = gameManager.GetPlayerData(playerInput);
        Color originalColor = player.color;
        
        //flashes the color red 3 times then sets the original color
        for (int i = 0; i < 3; i++)
        {
            renderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            renderer.material.color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }
        renderer.material.color = originalColor;
    }
    
    IEnumerator FlashGreen(GameObject gameObject)
    {
        //gets the renderer of the player and the color from the player data
        SkinnedMeshRenderer renderer = gameObject.GetComponent<SkinnedMeshRenderer>();
        PlayerData player = gameManager.GetPlayerData(playerInput);
        Color originalColor = player.color;
        
        //flashes the color green 3 times then sets the original color
        for (int i = 0; i < 3; i++)
        {
            renderer.material.color = Color.green;
            yield return new WaitForSeconds(0.1f);
            renderer.material.color = originalColor;
            yield return new WaitForSeconds(0.1f);
        }
        renderer.material.color = originalColor;
    }

    private IEnumerator TouchedWall()
    {
        //if the player recently touched a wall then set recently touched to true then wait for 1 sec then set false, this is to prevent players moving back and forth to take double damage or double score
        recentlyTouched = true;
        yield return new WaitForSeconds(1);
        recentlyTouched = false;
    }

    private void ChooseCorrectWall()
    {
        //starts the Coroutine
        StartCoroutine(FlashGreen(gameObject.transform.GetChild(1).gameObject));
        StartCoroutine(TouchedWall());
        //plays a sfx
        AudioManager.Instance.PlaySound("correctSFX",1);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //if null return
        if (gameManager == null || playerInput == null)
        {
            return;
        }

        //gets the player from the data
        PlayerData player = gameManager.GetPlayerData(playerInput);
        if (player == null)
        {
            return;
        }
        
        //if the player recently touched a wall then return
        if (recentlyTouched == true)
        {
            return;
        }

        //compares the tag of the wall
        switch (collision.gameObject.tag)
        {
            case "Wall":
            {
                /*
                //if the healthsystem is not null then return else call the TakeDamage function
                if (HealthSystem.Instance != null)
                {
                    HealthSystem.Instance.TakeDamage(10, player);
                }
                */
                //starts courtines
                StartCoroutine(FlashRed(gameObject.transform.GetChild(1).gameObject));
                StartCoroutine(TouchedWall());
                
                //plays a sfx
                AudioManager.Instance.PlaySound("incorrectSFX",1);
                break;
            }
            case "ScoreWall":
            {
                //adds score and calls ChooseCorrectWall
                gameManager.AddScoreToPlayer(player, scoreToGive);
                ChooseCorrectWall();
                break;
            }
            case "ScoreWall2":
            {
                //adds (score * 2) and calls ChooseCorrectWall
                gameManager.AddScoreToPlayer(player, scoreToGive * 2);
                ChooseCorrectWall();
                break;
            }

            case "Finish":
            {
                 //reached the end of the level: end the round like the timer does
                 gameManager.GameDone();
                 break;
            }
        }
    }
}
