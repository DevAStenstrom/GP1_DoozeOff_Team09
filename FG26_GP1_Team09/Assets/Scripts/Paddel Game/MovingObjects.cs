using System;
using System.Collections.Generic;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

public class MovingObjects : MonoBehaviour
{
    [InfoBox("Make this be a parent of the object you want to move")]
    public Transform child;
    
    public List<MovingObjectsSettings> targets;
    public float reachDistance = 0.25f;
    public bool shake;
    public Vector3 shakeStrength = new Vector3(0, 0.5f, 0);
    public AnimationCurve shakeCurve;

    int targetIndex = 0;
    float shakeTimer = 0;

    Rigidbody rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        MoveTowardsTarget();
    }

    void Update()
    {
        if(Vector3.Distance(targets[targetIndex].target.position, transform.position) <= reachDistance)
        {
            targetIndex = (targetIndex + 1) % targets.Count;
            MoveTowardsTarget();
        }

        if (shake)
        {
            shakeTimer = (shakeTimer + Time.deltaTime) % 1;
            float shakeValue = shakeCurve.Evaluate(shakeTimer);
            Vector3 shakeVector = shakeStrength * shakeValue;
            
            child.localPosition = shakeVector;
        }
    }
    
    void MoveTowardsTarget()
    {
        if (rb != null)
            rb.DOMove(targets[targetIndex].target.position, targets[targetIndex].time).SetUpdate(UpdateType.Fixed);
        else
            transform.DOMove(targets[targetIndex].target.position, targets[targetIndex].time);
    }
}

[Serializable]
public class MovingObjectsSettings
{
    public Transform target;
    public float time = 1;
}