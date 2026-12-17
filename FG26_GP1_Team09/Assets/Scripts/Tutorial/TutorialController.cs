using UnityEngine;

public class TutorialController : MonoBehaviour
{
    PlayerInputManager input;
    TutorialManager tutorialManager;
    GameObject playerUI;
    public event System.Action<TutorialController> VoteChanged;
    public enum VotingOptions{ abstain, play, skip};
    private VotingOptions vote;
    int playerID;
    public int PlayerID => playerID;
    void Awake() => input = GetComponent<PlayerInputManager>();

    public void Init(TutorialManager tutorialManager, GameObject playerUI, PlayerData data)
    {
        this.tutorialManager = tutorialManager;
        this.playerUI = playerUI;
        vote = VotingOptions.abstain;
        this.playerID = data.playerID;
    }

    void Update()
    {
        if(!tutorialManager.GetStarted()) return;
        if (input.aButton.performed)
        {
            SetVote(VotingOptions.skip);
        }

        if (input.bButton.performed)
        {
            SetVote(VotingOptions.play);
        }
    }

    public VotingOptions GetPlayerVote()
    {
        return vote;
    }

    void SetVote(VotingOptions newVote)
    {
        if (newVote == vote) return;
        vote = newVote;
        VoteChanged?.Invoke(this);
        AudioManager.Instance.PlaySound("hover",0.09f);
    }
}
