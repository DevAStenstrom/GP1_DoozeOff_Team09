using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class HealthSystem : MonoBehaviour
{
    //serialized fiels
    [SerializeField] private int StartHealth = 100;
    [SerializeField] private List<Image> playerHealthSlots;
    
    //private vars
    
    private readonly Dictionary<PlayerData, Image> healthImages = new();
    private readonly HashSet<int> alivePlayers = new();
    private Dictionary<int,GameObject> IdToPlayerObject = new();
    
    //public instance
    public static HealthSystem Instance { get; private set; }
    
    private void Awake()
    {
        //if the instance is not set then set it else return
        if(Instance != null && Instance != this)
        {
            return;
        }
        Instance = this;
    }
    
    public void RegisterPlayer(PlayerData data, PlayerInput playerInput)
    {
        //if the data is null then return
        if (data == null)
        {
            return;
        }

        //gets the slot from the player id
        int slot = data.playerID - 1;
        //if the slot is invalid then return 
        if (slot < 0 || slot >= playerHealthSlots.Count || playerHealthSlots[slot] == null)
        {
            return;
        }

        //setup for the player data
        //sets health to max and binds an image to the player
        data.Health = Mathf.Clamp(StartHealth, 0, 100);
        data.healthImage = playerHealthSlots[slot];
        healthImages[data] = data.healthImage;
        
        //sets the id to the object and adds the alive player to the list
        IdToPlayerObject[data.playerID] = playerInput.gameObject;
        alivePlayers.Add(data.playerID);
        
        UpdateHealthImage(data);
    }

    public void TakeDamage(int damage, PlayerData data)
    {
        //if something is invalid then return
        if (data == null || !IdToPlayerObject.TryGetValue(data.playerID, out GameObject playerObject))
        {
            return;
        }

        //sets the new health with currenthealth - damage and clamping to 0 & 100
        data.Health = Mathf.Clamp(data.Health - damage, 0, 100);
        
        
        //if the health is less than or equal to 0 then remove the player from the lists and destroy the player object
        if (data.Health <= 0)
        {
            IdToPlayerObject.Remove(data.playerID);
            alivePlayers.Remove(data.playerID);
            Destroy(playerObject);
        }
        
        //updates the fill
        UpdateHealthImage(data);

        //if the alive playercount is 0 then call the game done
        if (data.Health <= 0 && alivePlayers.Count == 0)
        {
            CallCorrectGameDone();
        }
    }

    private void CallCorrectGameDone()
    {
        //gets the manager by the tag
        GameObject manager = GameObject.FindGameObjectWithTag("Manager");
        //gets the correct game manager script and calls the GameDone() function
        int managerScript = GetCorrectManagerScript(manager);
        switch (managerScript)
        {
            case -1:
            {
                Debug.Log("Cant Find Manager");
                break;
            }
            case 0:
            {
                manager.GetComponent<ConfirmDenyManager>().GameDone();
                break;
            }
            case 1:
            {
                manager.GetComponent<HoleInTheWallManager>().GameDone();
                break;
            }
        }
    }
    private int GetCorrectManagerScript(GameObject manager)
    {
        //returns a number based on the game
        if (manager.GetComponent<ConfirmDenyManager>())
        {
            return 0;
        }

        if (manager.GetComponent<HoleInTheWallManager>())
        {
            return 1;
        }

        return -1;
    }


    //currently unused
    public void SetHealth(int health, PlayerData data)
    {
        //if data is invalid return
        if (data == null)
        {
            return;
        }

        //clamps the health from 0,100 and updates the fill image
        data.Health = Mathf.Clamp(health, 0, 100);
        UpdateHealthImage(data);
    }

    private void UpdateHealthImage(PlayerData data)
    {
        //gets the image from the data and set the fill amount to the health / 100 to get 0-1f
        if (healthImages.TryGetValue(data, out Image image))
        {
            image.fillAmount = data.Health / 100f;
        }
    }
}