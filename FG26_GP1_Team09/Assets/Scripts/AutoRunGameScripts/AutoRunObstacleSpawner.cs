using UnityEngine;

public class AutoRunObstacleSpawner : MonoBehaviour
{

    [SerializeField] GameObject[] obstaclePrefabs;
    [SerializeField] float startPosZ = 10f;
    [SerializeField] float endPosZ = 192f;
    [SerializeField] float[] lanesOnX = {2.25f, 5.5f, 8.75f};
    [SerializeField] float minGap = 15f;
    [SerializeField] float maxGap = 25f;
    private int previousFreeLane = -1;
    private int freeLanesStreak = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float z = startPosZ;
        
        /* Spawns obstacles once when corridor is spawned, as long as starting spawn position on Z-axis is smaller
        than the end spawning position. Spawns each row of obstacles with a min/max gap between each row. */
        while (z < endPosZ)                             
        {
            SpawnObstacleRow(z);
            z += Random.Range(minGap, maxGap);
        }
    }

    public void SpawnObstacleRow(float z)
    {
        // Picking a "lane" that must stay free so that player always has a gap to run through/run past obstacles.
        int freeLane = Random.Range(0, lanesOnX.Length);

        /* Adding an allowed free lane "streak", can't have the same lane be free more than twice in a row,
           after that it forces a new free lane. Reason for this is to not have 3 to sometimes 5 of the same lane being free.
           Makes the game a bit too easy. */
        if (freeLanesStreak >= 2)
        {
            while (freeLane == previousFreeLane)
            {
                freeLane = Random.Range(0, lanesOnX.Length);
            }
        }

        /* Checking through all lanes we have (0, 1 and 2) to decide where to spawn obstacles.
           Skips spawning an obstacle on the lane that was picked as the free lane prior.
           Also skips more than one lane at random sometimes to create variation with Random.value if statement */
        for (int i = 0; i < lanesOnX.Length; i++)
        {
            if (i == freeLane) continue;
            if (i != previousFreeLane && Random.value < 0.4f) continue;
            
            GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];      // Choosing a random prefab to spawn out of the ones we use.
            GameObject obstacle = Instantiate(prefab, transform);
            obstacle.transform.localPosition = new Vector3(lanesOnX[i], -4.62f, z);
        }

        // Update the streak and increase the value or otherwise reset it if the current free lane was not equal to the previous free lane.
        if (freeLane == previousFreeLane)
        {
            freeLanesStreak++;
        }
        else
        {
            freeLanesStreak = 1;
        }
        previousFreeLane = freeLane;

    }
}
