using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpotlightMovement : MonoBehaviour
{
    [SerializeField] private float _TimeBeforeDirectionSwitch = 1;
    private float _CurrentTimeBeforeDirectionSwitch;
    
    [SerializeField] private GameObject _PlayableArea;
    private Transform  _PlayableAreaTransform;
    
    private List<GameObject> Spotlights;

    private float minX;
    private float maxX;
    private float minZ;
    private float maxZ;
    
    
    void Start()
    {
        //sets the current timer value to the default one
        _CurrentTimeBeforeDirectionSwitch = _TimeBeforeDirectionSwitch;

        //gets all spotlight into the spotlight list
        Spotlights = GameObject.FindGameObjectsWithTag("Spotlight").ToList();
        
        //sets bounds of playable area
        minX = _PlayableArea.transform.position.x - _PlayableArea.transform.localScale.x / 2;
        maxX =  _PlayableArea.transform.position.x + _PlayableArea.transform.localScale.x / 2;
        minZ = _PlayableArea.transform.position.z - _PlayableArea.transform.localScale.z / 2;
        maxZ = _PlayableArea.transform.position.z + _PlayableArea.transform.localScale.z / 2;
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }

    //returns a random spot on the playable area
    private Vector3 MoveToRandomSpot()
    {
       return new Vector3(Random.Range(minX, maxX), 1.5f, Random.Range(minZ, maxX));
    }
    
    void Update()
    {
        _CurrentTimeBeforeDirectionSwitch -= Time.deltaTime;
        if (_CurrentTimeBeforeDirectionSwitch <= 0)
        {
            foreach (var spotlight in Spotlights)
            {
                //spotlight.gameObject.transform.position = MoveToRandomSpot();
                spotlight.gameObject.transform.DOMove(MoveToRandomSpot(),_TimeBeforeDirectionSwitch);
            }
            _CurrentTimeBeforeDirectionSwitch = _TimeBeforeDirectionSwitch;
        }
    }
}
