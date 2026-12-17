using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoatFinish : MonoBehaviour
{
    public int fistPlaceScore, secondPlaceScore;

    public GameObject[] finishParticles;
    
    public Transform mesh;
    public float rotateSpeed = 100;
    
    bool fistPlayerFinished;

    void Update()
    {
        if(mesh != null)
            mesh.localRotation = Quaternion.Euler(0, 0, mesh.localEulerAngles.z + rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BoatController>())
        {
            // Stops the boat from moving
            BoatController controller = other.GetComponent<BoatController>();
            controller.rb.linearVelocity = Vector3.zero;
            controller.rb.angularVelocity = Vector3.zero;
            controller.rb.isKinematic = true;

            other.GetComponent<Collider>().enabled = false;

            if (finishParticles[fistPlayerFinished ? 1 : 0] != null)
            {
                finishParticles[fistPlayerFinished ? 1 : 0].SetActive(true);
                finishParticles[fistPlayerFinished ? 1 : 0].transform.position = other.transform.position;
            }
            
            // Adds the scores to the player
            ScoreManager.Instance.AddScore(controller.playerData.playerID, !fistPlayerFinished ?  fistPlaceScore : secondPlaceScore);
            
            // Calls the onFinish event on the player that finished
            controller.onFinish?.Invoke();
            
            // Makes sure the boat doesn't do anything when finished
            controller.enabled = false;

            // If both finished, or if there is only one player playing
            if (fistPlayerFinished || ScoreManager.Instance.PlayerCount == 1)
            {
                ScoreManager.Instance.IncreaseGamesPlayed();
                SceneManager.LoadScene("ScoreManager");
            }
            
            // Sets this bool to true so that when the second player finishes, we know both have
            fistPlayerFinished = true;
        }
    }
}
