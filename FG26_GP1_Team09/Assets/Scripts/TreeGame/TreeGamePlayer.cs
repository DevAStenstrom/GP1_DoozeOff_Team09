using System;
using System.Collections;
using UnityEngine;

public class TreeGamePlayer : MonoBehaviour
{
    public PlayerInputManager input;
    
    public Tree currentTree;
    
    public float cooldown = 0.5f;
    float timeSinceLastHit;
    bool canHit = true;

    void Update()
    {
        if(input.aButton.started && canHit)
            TryHit();
    }

    void TryHit()
    {
        canHit = false;
        currentTree.Hit();
        StartCoroutine(ResetCanHit());
    }
    
    IEnumerator ResetCanHit()
    {
        yield return new WaitForSeconds(cooldown);
        canHit = true;
    }
}
