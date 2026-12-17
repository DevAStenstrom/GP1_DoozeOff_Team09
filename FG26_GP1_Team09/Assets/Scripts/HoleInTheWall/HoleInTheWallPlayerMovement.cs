using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class HoleInTheWallPlayerMovement : MonoBehaviour
{
    private readonly List<Transform> platforms = new();
    private PlayerInput playerInput;
    private GameObject platformGroup;
    private HoleInTheWallManager gameManager;
    private int platformIndex;

    private float holdDelay = 0.3f;
    private float repeatDelay = 0.1f;

    private int heldDirection;
    private float holdTime;
    private float repeatTime;
    
    
    public Transform PlatformGroupTransform => platformGroup != null ? platformGroup.transform : null;
    public Transform FirstPlatformTransform => platforms.Count > 0 ? platforms[0] : null;

    private void Awake()
    {
        //gets the player input
        playerInput = GetComponent<PlayerInput>();
    }

    public void SetManager(HoleInTheWallManager manager)
    {
        //sets the manager and gets the moveplatforms script then set that manager to HITW manager
        gameManager = manager;
        MovePlatformsForward mover = platformGroup != null ? platformGroup.GetComponent<MovePlatformsForward>() : null;
        if (mover != null)
        {
            mover.SetManager(manager);
        }
    }

    public void SpawnPlatforms(GameObject prefab, Vector3 offset)
    {
        //if something is wrong return
        if (prefab == null || platformGroup != null)
        {
            return;
        }

        //spawns the platforms and clears the list if there was anything in there
        platformGroup = Instantiate(prefab, prefab.transform.position + offset, prefab.transform.rotation);
        platforms.Clear();
        
        //gets each child and adds it to the list
        foreach (Transform child in platformGroup.transform)
        {
            platforms.Add(child);
        }
        
        //sorts each platform by their x coordinates and gets the index by dividing by 2
        platforms.Sort((left, right) => right.localPosition.x.CompareTo(left.localPosition.x));
        platformIndex = platforms.Count / 2;

        //gets the platform mover component
        MovePlatformsForward mover = platformGroup.GetComponent<MovePlatformsForward>();
        if (mover != null)
        {
            mover.SetManager(gameManager);
        }

        //sets the player at the platform index
        MoveToPlatform();
    }

    private void Update()
    {
        //if there is no spawned platforms then return
        if (platformGroup == null || platforms.Count == 0 || platforms[platformIndex] == null)
        {
            return;
        }

        //gets the movement direction by button press
        int direction = ReadLaneChange(out bool shouldCreateParticles);
        //if the direction is changed then change the index to that platform
        if (direction != 0)
        {
            int nextPlatformIndex = Mathf.Clamp(platformIndex + direction, 0, platforms.Count - 1);
            if (nextPlatformIndex != platformIndex)
            {
                if (shouldCreateParticles)
                {
                    CreateParticles(platformIndex, nextPlatformIndex);
                }

                platformIndex = nextPlatformIndex;
            }
        }
        
        //sets the player at the platform index
        MoveToPlatform();
    }

    private int ReadLaneChange(out bool shouldCreateParticles)
    {
        shouldCreateParticles = false;
        int activeDirection = 0;
        bool pressedThisFrame = false;

        //gets each device
        foreach (InputDevice device in playerInput.devices)
        {
            if (device is Gamepad gamepad)
            {
                //setup lefthold, righthold, leftpressed, rightpressed
                bool leftHeld = gamepad.buttonSouth.isPressed || gamepad.leftStick.left.isPressed;
                bool rightHeld = gamepad.buttonEast.isPressed || gamepad.leftStick.right.isPressed;
                bool leftPressed = gamepad.buttonSouth.wasPressedThisFrame || gamepad.leftStick.left.wasPressedThisFrame;
                bool rightPressed = gamepad.buttonEast.wasPressedThisFrame || gamepad.leftStick.right.wasPressedThisFrame;

                if (leftPressed)
                {
                    activeDirection = 1;
                    pressedThisFrame = true;
                }
                else if (rightPressed)
                {
                    activeDirection = -1;
                    pressedThisFrame = true;
                }
                else if (leftHeld)
                {
                    activeDirection = 1;
                }
                else if (rightHeld)
                {
                    activeDirection = -1;
                }
            }
            else if (device is Keyboard keyboard)
            {
                //setup lefthold, righthold, leftpressed, rightpressed
                bool leftHeld = keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed;
                bool rightHeld = keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed;
                bool leftPressed = keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame;
                bool rightPressed = keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame;

                if (leftPressed)
                {
                    activeDirection = 1;
                    pressedThisFrame = true;
                }
                else if (rightPressed)
                {
                    activeDirection = -1;
                    pressedThisFrame = true;
                }
                else if (leftHeld)
                {
                    activeDirection = 1;
                }
                else if (rightHeld)
                {
                    activeDirection = -1;
                }
            }
        }

        //if direction is 0 then set all vars to 0 and return 0
        if (activeDirection == 0)
        {
            heldDirection = 0;
            holdTime = 0f;
            repeatTime = 0f;
            return 0;
        }

        //if direction was pressed this frame and the held direction is not the currently active direction then
        //set the held direction to the pressed direction reset the holdtime & repeat time then return the helddirection
        if (pressedThisFrame || heldDirection != activeDirection)
        {
            heldDirection = activeDirection;
            holdTime = 0f;
            repeatTime = 0f;
            shouldCreateParticles = true;
            AudioManager.Instance.PlaySound("leave", 1);
            return heldDirection;
        }

        //updates the holdtime & repeattime
        holdTime += Time.unscaledDeltaTime;
        repeatTime -= Time.unscaledDeltaTime;

        //if the hold time is past the delay & the time is less than 0 then repeat the direction
        if (holdTime >= holdDelay && repeatTime <= 0f)
        {
            repeatTime = repeatDelay;
            shouldCreateParticles = true;
            AudioManager.Instance.PlaySound("leave", 1);
            return heldDirection;
        }

        return 0;
    }

    private IEnumerator DisableParticleObject(float time, GameObject cloudParticleObj)
    {
        yield return new WaitForSeconds(time);
        cloudParticleObj.SetActive(false);
    }

    private void CreateParticles(int fromIndex, int toIndex)
    {
        PlayPlatformParticles(fromIndex);
        PlayPlatformParticles(toIndex);
    }

    private void PlayPlatformParticles(int index)
    {
        if (index < 0 || index >= platforms.Count)
        {
            return;
        }

        Transform platform = platforms[index];
        if (platform == null || platform.childCount == 0)
        {
            return;
        }

        GameObject particleObject = platform.GetChild(0).gameObject;
        ParticleSystem particles = particleObject.GetComponent<ParticleSystem>();
        if (particles == null)
        {
            return;
        }

        particleObject.SetActive(true);
        particles.Play();
        StartCoroutine(DisableParticleObject(particles.duration + particles.startLifetime, particleObject));
    }

    private void MoveToPlatform()
    {
        //gets the platform by the index
        Transform platform = platforms[platformIndex];
        //sets the players pos to the platform pos
        Quaternion reverseRotation = new Quaternion(platform.rotation.x, platform.rotation.y + 180f, platform.rotation.z, 0);
        Vector3 PlatformYOffset = new Vector3(platform.position.x + 0.25f,platform.position.y + 1f,platform.position.z);
        transform.SetPositionAndRotation(PlatformYOffset, platform.rotation);

    }

    public bool TryGetPlatformZ(out float platformZ)
    {
        //if the platform parent is not spawned then return 0 & false else return the z pos and true
        if (platformGroup == null)
        {
            platformZ = 0f;
            return false;
        }

        platformZ = platformGroup.transform.position.z;
        return true;
    }

    private void OnDestroy()
    {
        if (platformGroup != null)
        {
            Destroy(platformGroup);
        }
    }
}
