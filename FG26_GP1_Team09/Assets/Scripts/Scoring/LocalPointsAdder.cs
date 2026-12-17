using TMPro;
using UnityEngine;

public class LocalPointsAdder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	public LocalPointsAdder Instance { get; set; }

    void Start()
    {
        Instance = this;
    }

	

    // Update is called once per frame
    void Update()
    {
        
    }
}
