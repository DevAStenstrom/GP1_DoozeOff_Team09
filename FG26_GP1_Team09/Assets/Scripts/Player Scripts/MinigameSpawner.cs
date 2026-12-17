using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MinigameSpawner : MonoBehaviour
{

    [SerializeField] GameObject playerPrefab;
    [SerializeField] Transform[] spawnPoints;

    bool spawned;
  
    // Update is called once per frame
    void Update()
    {
        if (spawned)
        {
            return;
        }

        bool startPressed = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
        foreach (Gamepad pad in Gamepad.all)
        {
            if (pad.startButton.wasPressedThisFrame)
            {
                startPressed = true;
            }
        }
        
        if (startPressed)
        {
            SpawnAll();
        }
    }

        public void SpawnAll()
        {
            Debug.Log($"SpawnAll called — {ScoreManager.Instance.PlayerCount} registered player(s)");
            spawned = true;
            List<PlayerData> players = ScoreManager.Instance.GetPlayersByID();

            for(int i = 0; i < players.Count && i < spawnPoints.Length;  i++)
            {
                PlayerData data = players[i];

                PlayerInput input = PlayerInput.Instantiate(playerPrefab, playerIndex: i, pairWithDevice: data.device);
                input.transform.position = spawnPoints[i].position;
                input.GetComponent<PlayerMovement>().Init(data.playerID);

                //Debug.Log($"Spawned player {data.playerID} at {spawnPoints[i].position} " +
                //$"| registered device id {data.device.deviceId} " +
                //$"| paired with: {string.Join(", ", input.devices)}");
            }
        
        }
}

