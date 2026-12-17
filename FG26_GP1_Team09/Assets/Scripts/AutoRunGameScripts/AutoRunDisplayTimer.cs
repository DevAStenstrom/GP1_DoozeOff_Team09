using TMPro;
using UnityEngine;

// Script that handles the displaying of the timer in the auto run game. Reads the time from the Timer every frame and shows it in the UI
public class AutoRunDisplayTimer : MonoBehaviour
{

    [SerializeField] Timer timer;
    [SerializeField] TMP_Text timerText;

    void Update()
    {
        // Rounding up to show whole seconds so that when timer reaches 0:00 the game actually end
        int totalseconds = Mathf.CeilToInt(timer.GetTime());
        int minutes = totalseconds / 60;                        // Dividing by 60 to get whole minutes
        int seconds = totalseconds % 60;                        // Using modulo to calculate remaining seconds left 
        timerText.text = $"{minutes}:{seconds:00}";             // Using 00 here to show single digit seconds as 1:05 not 1:5
    }
}
