using System.Linq;
using UnityEngine;
using UnityEngine.UI;


public class AutoRunPlayerCollision : MonoBehaviour
{
    [SerializeField] int playerHealth = 3;
    [SerializeField] float invulnerabilityWindow = 2f;
    [SerializeField] float flashIntervalInvul = 0.1f;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] Image[] hearts;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;

    public event System.Action OnPlayerOut;
    bool isOut;
    private float invulnerabilityCooldown;
    Renderer[] renderers;
    int playerID;

    // Getting the MeshRender and all it's children so we can affect all render components and not just the base render.
    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();

        UpdateHearts();

    }

    // Updates the UI of the players current health. Whenever player takes damage this method is called and removes a UI element heart.
    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            // "i < playerHealth ? fullHeart : emptyHeart" is another way to write and if/else (condition ? if true use a : otherwise b).
            hearts[i].sprite = i < playerHealth ? fullHeart : emptyHeart;
        }
    }
    public void Init(int id)
    {
        playerID = id;
    }

    void Update()
    {
        if (invulnerabilityCooldown > 0)
        {
            invulnerabilityCooldown -= Time.deltaTime;

            /* In summary, the cooldown divided by the flash intervals gives the amount of intervals left, we round it down with Mathf.FloorToInt
                and then use modulo 2 to get answers of 1's and 0's, effectively working as true or false for us for the visibility state
                of player (we want to get a blinking effect going to showcase that the invulnerability window is active).
                SetVisible(visible) changes state from visible to invisible depending on if visible equals 1 or 0 during that frame. */
            bool visible = Mathf.FloorToInt(invulnerabilityCooldown / flashIntervalInvul) % 2 == 0;
            SetVisible(visible);

            // If invulnerability cooldown is 0 or less than, player should be visible.
            if (invulnerabilityCooldown <= 0)
            {
                SetVisible(true);
            }
        }

    }

    // Players health goes down by one when hitting an obstacle, if health reaches 0 we call PlayerGoOut method below.
    public void OnTriggerEnter(Collider other)
    {
        if (isOut)
        {
            return;
        }

        if (other.CompareTag("Obstacle") && invulnerabilityCooldown <= 0)
        {
            playerHealth -= 1;
            UpdateHearts();

            if (playerHealth <= 0)
            {
                PlayerGoOut();
                return;
            }
            
            invulnerabilityCooldown = invulnerabilityWindow;
        }
        
    }

    // Stopping players movement and actions and showing the "Game Over" screen for that specific player.
    void PlayerGoOut()
    {
        isOut = true;

        GetComponent<AutoRunDistance>().IsRunning = false;
        GetComponent<AutoRunPlayerMovement>().enabled = false;
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

        gameOverPanel.SetActive(true);
        OnPlayerOut?.Invoke();
    }

    // Takes whatever the current value of visible is and enables that as a value on all renders that we got in Awake()
    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers)
        {
            r.enabled = visible;
        }
    }
}
