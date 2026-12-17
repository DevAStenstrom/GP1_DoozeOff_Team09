using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CDUIManager : MonoBehaviour
{
    Timer timer;
    ConfirmDenyManager cdManager;
    [SerializeField] Image verticalLineTop;
    [SerializeField] Image verticalLineBot;
    [SerializeField] Image HorizontalLine;
    [SerializeField] TMP_Text timerText;
    public void Initialize(Timer timer, ConfirmDenyManager confirmDenyManager)
    {
        this.timer = timer;
        cdManager = confirmDenyManager;
    }

    void Update()
    {
        if(timer != null && timerText != null) timerText.text = timer.GetTime().ToString("0") + "S";
    }

    public void ApplyPlayers(int playerCount)
    {
        if(playerCount > 3)
        {
            verticalLineTop.gameObject.SetActive(true);
            verticalLineBot.gameObject.SetActive(true);
            HorizontalLine.gameObject.SetActive(true);
        }
        else if(playerCount > 2)
        {
            verticalLineBot.gameObject.SetActive(true);
            verticalLineTop.gameObject.SetActive(true);
            HorizontalLine.gameObject.SetActive(true);
        }
        else if( playerCount > 1)
        {
            verticalLineBot.gameObject.SetActive(true);
            verticalLineTop.gameObject.SetActive(true);
            HorizontalLine.gameObject.SetActive(false);
        }
        else
        {
            verticalLineBot.gameObject.SetActive(false);
            verticalLineTop.gameObject.SetActive(false);
            HorizontalLine.gameObject.SetActive(false);
        }
    }
}
