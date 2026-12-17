using System;
using System.Collections;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

public class BoatController : MonoBehaviour
{
    public PlayerInputManager input;

    [Tooltip("The speed that the boat moves every time you paddle")]
    public float paddleSpeed = 500;
    [Tooltip("The maximum speed that the boat moves")]
    public float maxSpeed = 500;
    
    [Space]
    [Tooltip("The time between each paddle (in seconds)")]
    public float paddleCooldown = 0.1f;
    [Tooltip("How many degrees the boat turns per paddle")]
    public float turnAngle = 45;
    [Tooltip("The speed the boat rotates (in seconds)")]
    public float rotateSpeed = 0.1f;
    [Tooltip("How close A and B must be pushed together for it to move forward (in seconds)")]
    public float comboWindow = 0.1f;

    [Space(20)]
    [Tooltip("The boats renderer. Used for changing color")]
    public Renderer boatRenderer;
    [Tooltip("The characters renderer. Used for changing color")]
    public Renderer characterRenderer;
    [Tooltip("The index of the color materials")]
    public int boatColorMaterialIndex, characterColorMaterialIndex;
    
    [Space(20)]
    [Tooltip("The boat mesh object")]
    public Transform boat;
    [Tooltip("The camera of the boat")]
    public Transform cam;
    
    [Tooltip("How fast the camera rotates (in seconds)")]
    public float cameraRotateSpeed = 0.5f;
    [Tooltip("The distance the camera hase to the boat")]
    public float cameraDistance = 2.5f;
    
    [Space(20)]
    [Tooltip("The characters animator")]
    public Animator characterAnimator;

    // AUDIO DESIGN STUFF HERE CHANGE IT TO WHATEVER LOCATION YOU WANT
    public void PlayAudio(AudioClip clip)
    {
        audiosource.clip = clip;
        audiosource.loop = false;
        audiosource.Play();
    }
    [Space(20)]
    public AudioSource audiosource;
    public AudioClip soundEffect;

    [Space(20)]
    [Tooltip("The arrow pointing to where the player needs to go")]
    public Transform arrow;
    [Tooltip("The rotation offset of the arrow")]
    public Vector3 arrowRotationOffset;

    [Space(20)] 
    [InfoBox("Gets called when the boat finishes, is here for if you wanna add some custom things.\n" +
             "Can be ignored if you want to")]
    public UnityEvent onFinish;
    
    Vector3 oldRot = Vector3.zero;  // Saves the old rotation
    
    float cameraTargetYaw;      // The cameras target yaw
    float cameraYaw;            // The cameras current yaw
    float cameraYawVelocity;    // The cameras yaw velocity
    float cameraHeight;         // The cameras height
    float cameraPitch;          // The cameras pitch

    Coroutine pendingTurn;  // The coroutine for turning
    bool pendingIsLeft;     // If the boat wants to turn
    Tween rotateBoat;       // The tween for rotating the boat
    
    float nextPaddleTime;   // The next time you can paddle
    
    bool IsOnCooldown => Time.time < nextPaddleTime;    // If paddle is on cooldown
    
    [HideInInspector]
    public Rigidbody rb;

    [HideInInspector]
    public PlayerData playerData;

    [HideInInspector]
    public Transform[] checkpoints;
    [HideInInspector]
    public int checkpointIndex = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        cameraYaw = cameraTargetYaw = boat.eulerAngles.y;
        cameraHeight = cam.position.y - boat.position.y;
        cameraPitch = cam.eulerAngles.x;
        
        characterAnimator.Play("rowing", 0, (float)22 / 71);
        characterAnimator.speed = 0;
    }

    void Update()
    {
        if (input.aButton.inProgress)
            OnPaddlePressed(true);
        
        if (input.bButton.inProgress)
            OnPaddlePressed(false);

        // Clamping the boats velocity to maxSpeed
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
        
        arrow.LookAt(checkpoints[checkpointIndex]);
        arrow.rotation = Quaternion.Euler(0, arrow.eulerAngles.y, 0);
        arrow.eulerAngles += arrowRotationOffset;
    }

    void LateUpdate()
    {
        cameraYaw = Mathf.SmoothDampAngle(cameraYaw, cameraTargetYaw, ref cameraYawVelocity, cameraRotateSpeed);
        
        Quaternion yaw = Quaternion.Euler(0, cameraYaw, 0);
        cam.position = boat.position + yaw * new Vector3(0, cameraHeight, -cameraDistance);
        cam.rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0);
    }

    /// <summary>
    /// When pressing a button to paddle
    /// </summary>
    /// <param name="left">If the boat is gonna turn left or right</param>
    void OnPaddlePressed(bool left)
    { 
        // If trying to paddle with in the combo window
        if (pendingTurn != null)
        {
            // If trying to paddle in a different direction
            if (pendingIsLeft != left)
            {
                StopCoroutine(pendingTurn);
                pendingTurn = null;
                
                PaddleForward();
            }
            
            // If trying to paddle in the same direction: ignore it
            return;
        }
        
        // If trying to paddle while on cooldown
        if(IsOnCooldown)
            return;
        
        pendingIsLeft = left;
        pendingTurn = StartCoroutine(TurnAfterWindow(left));
        
        characterAnimator.speed = 5;
        if(characterAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            characterAnimator.Play("rowing", 0, (float)22 / 71);

        audiosource.PlayOneShot(soundEffect);
    }
    
    /// <summary>
    /// Turn the boat after the combo window
    /// </summary>
    /// <param name="left">If the boat is gonna turn left or right</param>
    IEnumerator TurnAfterWindow(bool left)
    {
        yield return new WaitForSeconds(comboWindow);
        pendingTurn = null;
        Turn(left);
    }
    
    void PaddleForward()
    {
        Vector3 forward = cam.forward;
        forward.y = 0;
        
        rb.AddForce(forward * paddleSpeed);
        StartCooldown();
        
        // characterAnimator.Play("rowing", 0, 0);
        // characterAnimator.speed = 0;
    }

    /// <summary>
    /// Turns the boat and adds a force in that direction
    /// </summary>
    /// <param name="left">If the boat is gonna turn left or right</param>
    void Turn(bool left)
    {
        float side = left ? -1 : 1;
        
        Vector3 forward = cam.forward;
        forward.y = 0;
        
        Vector3 forceDirection = (Quaternion.Euler(0, turnAngle * side, 0) * forward).normalized;
        rb.AddForce(forceDirection * paddleSpeed);
        
        // Old method for adding force
        // rb.AddForce(right * (side * paddleSpeed) + forward * paddleSpeed);
        
        // Old method calculating new rotation
        //Vector3 rot = new Vector3(transform.eulerAngles.x,
            // transform.eulerAngles.y + turnAngle * side,
            // transform.rotation.eulerAngles.z);
        
        rotateBoat?.Kill();
        
        rb.angularVelocity = Vector3.zero;
        
        oldRot.y += side * turnAngle;
        rotateBoat = rb.DORotate(oldRot, rotateSpeed);
        rotateBoat.Play();
        
        cameraTargetYaw += turnAngle * side;
        
        StartCooldown();
    }

    void StartCooldown()
    {
        nextPaddleTime = Time.time + paddleCooldown;
        
        // characterAnimator.Play("rowing", 0, 0);
        // characterAnimator.speed = 0;
    }
    
    void OnDrawGizmosSelected()
    {
        if(cam == null) return;
        
        Vector3 forward = cam.forward;
        forward.y = 0;
        
        Vector3 forceDirection = (Quaternion.Euler(0, turnAngle, 0) * forward).normalized;
        
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + forceDirection);
    }
}
