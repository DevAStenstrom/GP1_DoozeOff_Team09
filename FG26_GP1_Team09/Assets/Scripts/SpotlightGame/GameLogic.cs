using System.Collections;
using UnityEngine;

public class GameLogic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private DarknessController DC;
    private float _timer = 3;
    private float _currentTimer;

    private bool toggle = true;
    void Start()
    {
        DC = gameObject.GetComponent<DarknessController>();
        _currentTimer = _timer;
        ToggleDarkness();
    }

    private void ToggleDarkness()
    {
        DC.IncrementalDarkness(toggle);
        toggle = !toggle;
    }
    
    // Update is called once per frame
    void Update()
    {
        if (_currentTimer <= 0f)
        {
            ToggleDarkness();
            _currentTimer = _timer;
        }

        _currentTimer -= Time.deltaTime;
    }
}
