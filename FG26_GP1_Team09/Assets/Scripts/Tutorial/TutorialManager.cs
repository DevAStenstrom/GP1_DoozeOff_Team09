using System;
using System.Collections.Generic;
using NaughtyAttributes;
using NUnit.Framework.Internal;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] string gameName;
    [SerializeField, TextArea] string gameBio;
    [SerializeField] VideoClip tutorialClip;
    [SerializeField] string sceneToPlay;
    [SerializeField] GameObject tutorialCanvas;
    [SerializeField] GameObject playerUI;
    [SerializeField] GameObject playerController; //dont know if i need this.
    List<TutorialController> controllers = new List<TutorialController>();
    Dictionary<TutorialController, GameObject> uiPairs = new Dictionary<TutorialController, GameObject>();
    TMP_Text playText;
    TMP_Text skipText;
    TMP_Text timerText;
    Timer timer;
    int readied = 0;
    int skipped = 0;
    [SerializeField] TutorialData fallbackData;
    TutorialData data;
    VideoPlayer videoPlayer;
    VideoPlayer videoPlayerController;
    [SerializeField] TransitionEvents transition;
    [SerializeField] Sprite yesCard;
    [SerializeField] Sprite noCard;
    private bool voteStarted = false;

    void Start()
    {
        var switcher = MiniGameSwitcher.Instance;
        data = (switcher != null && switcher.CurrentGame != null) ? switcher.CurrentGame : fallbackData;
        SetUpTutorial();
    }

    void Update()
    {
        if(timer != null) timerText.text = timer.GetTime().ToString("0") + " s";
    }
    private void SetUpTutorial()
    {
        GameObject canvas = Instantiate(tutorialCanvas);
        canvas.transform.SetParent(this.transform);
        playText = canvas.transform.Find("ReadyText").GetComponent<TMP_Text>();
        skipText = canvas.transform.Find("SkipText").GetComponent<TMP_Text>();

        var playerHolder = canvas.transform.Find("PlayerHolder").transform;

        timer = canvas.transform.Find("Timer").GetComponent<Timer>();
        timerText = canvas.transform.Find("TimerText").GetComponent<TMP_Text>();
        OnEnableTimer();

        canvas.transform.Find("GameName").GetComponent<TMP_Text>().text = data.GameName;
        canvas.transform.Find("GameBio").GetComponent<TMP_Text>().text = data.GameBio;
        

        videoPlayer = canvas.transform.Find("VideoPlayer").GetComponent<VideoPlayer>();
        videoPlayer.Stop();
        ClearTexture(videoPlayer.targetTexture);
        videoPlayer.clip = data.VideoTutorial;
        videoPlayer.Stop();

        videoPlayerController = canvas.transform.Find("VideoPlayerController").GetComponent<VideoPlayer>();
        videoPlayerController.Stop();
        ClearTexture(videoPlayerController.targetTexture);
        videoPlayerController.clip = data.VideoTutorialController;
        videoPlayerController.Stop();
            
        sceneToPlay = data.SceneName;

        var players = ScoreManager.Instance.GetPlayersByID();

        foreach (var player in players)
        {
            GameObject playerUIObject = Instantiate(playerUI, playerHolder);
            playerUIObject.transform.Find("PlayerText").GetComponent<TMP_Text>().text = "Spelare " + player.playerID;
            playerUIObject.transform.Find("PlayerColor").GetComponent<Image>().color = player.color;
            playerUIObject.transform.Find("PlayerImage").GetComponent<Image>().color = player.color;

            PlayerInput pi = PlayerInput.Instantiate(
            playerController,
            playerIndex: player.playerID - 1,
            controlScheme: "Gamepad",
            pairWithDevice: player.device);

            pi.neverAutoSwitchControlSchemes = true;

            TutorialController controller = pi.GetComponent<TutorialController>();
            controllers.Add(controller);
            uiPairs.Add(controller, playerUIObject);
            controller.Init(this, playerUIObject, player);
            controller.VoteChanged += OnVoteChanged;
        }
        
        RefreshUI();
    }

    private void StartVideo()
    {
        videoPlayer.Play();
        videoPlayerController.Play();
        timer.StartTimer();
        voteStarted = true;
    }
    void OnVoteChanged(TutorialController changed)
    {   
        RefreshUI();     
        if(readied + skipped == controllers.Count) timer.SetCurrentTime(3);
    }
    private void RefreshUI()
    {
        int maxPlayers = controllers.Count;
        readied = 0;
        skipped = 0;
        foreach (var player in controllers)
        {
            switch (player.GetPlayerVote())
            {
                case TutorialController.VotingOptions.play:
                    readied++;
                    if(uiPairs.TryGetValue(player, out var value))
                    {
                        value.transform.Find("PlayerText").GetComponent<TMP_Text>().text = "Spelare " + player.PlayerID+" - Röstat";
                        value.transform.Find("PlayerImage/PlayerCard").GetComponent<Image>().sprite = yesCard;
                    }
                break;
                case TutorialController.VotingOptions.skip:
                    skipped++;
                    if(uiPairs.TryGetValue(player, out var skip))
                    {
                        skip.transform.Find("PlayerText").GetComponent<TMP_Text>().text = "Spelare " + player.PlayerID+" - Röstat";
                        skip.transform.Find("PlayerImage/PlayerCard").GetComponent<Image>().sprite = noCard;
                    } 
                break;
                case TutorialController.VotingOptions.abstain:
                break;
            }

        }
        playText.text = $"{readied}/{maxPlayers} Redo";
        skipText.text = $"{skipped}/{maxPlayers} Skippar";
        Debug.Log("Should refresh ui!");
    }

    private void OnVoteFinished()
    {
        transition.PlayOutroAnimation();
    }

    private void LoadScene()
    {
        if(readied >= skipped)
        {
           SceneManager.LoadScene(sceneToPlay);
        }
        else
        {
           MiniGameSwitcher.Instance.StartRandomMinigame();
        }
    }

    static void ClearTexture(RenderTexture rt)
    {
        if (rt == null) return;
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = previous;
    }
    public bool GetStarted()
    {
        return voteStarted;
    }

    void OnDestroy()
    {
        foreach (TutorialController c in controllers) if (c != null) c.VoteChanged -= OnVoteChanged;
        ClearTexture(videoPlayer.targetTexture);
    }
    void OnEnableTimer()  => timer.OnTimerFinished += OnVoteFinished;
    void OnEnable()
    {
        transition.OutroFinished += StartVideo;
        transition.EntryFinished += LoadScene;
    }
    void OnDisable()
    {
       timer.OnTimerFinished -= OnVoteFinished; 
       transition.OutroFinished -= StartVideo;
       transition.EntryFinished -= LoadScene;
    }
}
