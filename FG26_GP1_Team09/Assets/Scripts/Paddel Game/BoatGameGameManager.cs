using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class BoatGameGameManager : MonoBehaviour
{
    [SerializeField] Timer timer;                 
    [SerializeField] GameObject timeUpText;       
    [SerializeField] float delayBeforeScore = 2.5f;
    [SerializeField] ShapesConnectedToColors playerShapes;
    void OnEnable() { if (timer) timer.OnTimerFinished += TimeUp; }
    void OnDisable() { if (timer) timer.OnTimerFinished -= TimeUp; }
    public Transform[] checkpoints;
    
    public Transform[] playerSpawn;
    
    public void SpawnPlayersData(List<JoinedPlayerData> players)
    {
        for (int i = 0; i < players.Count; i++)
        {
            GameObject player = players[i].player;

            if (playerSpawn[i] != null)
            {
                player.transform.position = playerSpawn[i].position;
                player.transform.rotation = playerSpawn[i].rotation;
            }
            
            BoatController boatController = player.GetComponent<BoatController>();

            boatController.playerData = players[i].data;
            boatController.checkpoints = checkpoints;
            
            Renderer boatRenderer = boatController.boatRenderer;
            if(boatRenderer != null)
                boatRenderer.materials[boatController.boatColorMaterialIndex].color = players[i].data.color;
            
            Renderer characterRenderer = boatController.characterRenderer;
            if(characterRenderer != null)
                characterRenderer.materials[boatController.characterColorMaterialIndex].color = players[i].data.color;

            AutoRunPlayerColor tag = player.GetComponentInChildren<AutoRunPlayerColor>();
            if (tag != null)
            {
                tag.SetPlayerIdLabel(players[i].data.playerID, players[i].data.color);
                tag.SetShape(playerShapes.GetShape(players[i].data.colorIndex), players[i].data.color);
            }
        }

        if (timer) timer.StartTimer();
    }

    void TimeUp()
    {
        // stop every boat that hasn't finished (BoatFinish turns finished ones off)
        foreach (var boat in FindObjectsByType<BoatController>(FindObjectsSortMode.None))
        {
            if (!boat.enabled) continue;
            boat.enabled = false;
            boat.rb.linearVelocity = Vector3.zero;
            boat.rb.isKinematic = true;
        }
        if (timeUpText) timeUpText.SetActive(true);
        Invoke(nameof(GoToScore), delayBeforeScore);
    }

    void GoToScore()
    {
        ScoreManager.Instance.IncreaseGamesPlayed();
        SceneManager.LoadScene("ScoreManager");
    }
}
