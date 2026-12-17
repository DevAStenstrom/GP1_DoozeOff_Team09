using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float startTime = 60;
    private float remainingTime;
    bool timerStarted = false;
    public event System.Action OnTimerFinished;
    void Start()
    {
        remainingTime = startTime;
    }

    void Update()
    {
        if(!timerStarted) return;
        remainingTime -= Time.unscaledDeltaTime;

        if(remainingTime <= 0)
        {
            remainingTime = 0;
            timerStarted = false;
            OnTimerFinished?.Invoke(); 
        }
        
    }
    public void StartTimer()
    {
        if(!timerStarted) 
        {
            timerStarted = true;
            remainingTime = startTime;
        }
    }
    public void SetTimer(float time)
    {
        startTime = time;
    }
    public void SetCurrentTime(float time)
    {
        remainingTime = time;
    }
    public float GetTime()
    {
        return remainingTime;
    }
}
