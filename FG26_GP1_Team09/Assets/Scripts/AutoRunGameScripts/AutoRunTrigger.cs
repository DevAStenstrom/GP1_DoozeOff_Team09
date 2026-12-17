using UnityEngine;

public class AutoRunTrigger : MonoBehaviour
{
    [SerializeField] GameObject pathwayPrefab;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Trigger"))
        {
            Transform currentPathway = other.attachedRigidbody.transform;
            Transform start = currentPathway.Find("Start");
            Transform end = currentPathway.Find("End");

            Vector3 spawnPos = currentPathway.position + (end.position - start.position);
            Instantiate(pathwayPrefab, spawnPos, currentPathway.rotation);
        }
    }
}
