using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // specify if in universe with
    [SerializeField] private bool clouds;
    [SerializeField] private bool water;
    [SerializeField] private bool lava;

    private StateMachine _stateMachine;

    private static int _cloudsLength = 0;
    private static int _waterLength = 0;
    private static int _lavaLength = 0;
    private static bool _initialized = false;
    
    private static int index0 = 0;
    private static int index1 = 0;
    private static int index2 = 0;

    private void Awake()
    {
        if (clouds)
            _cloudsLength++;
        if (water)
            _waterLength++;
        if (lava)
            _lavaLength++;
    }

    void Start()
    {
        /*_stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();
        if (!_initialized)
        {
            _stateMachine.universe0 = new GameObject[_cloudsLength];
            _stateMachine.universe1 = new GameObject[_waterLength];
            _stateMachine.universe2 = new GameObject[_lavaLength];
            _initialized = true;
        }
        
        if (clouds)
            _stateMachine.universe0[index0++] = gameObject;
        if (water)
            _stateMachine.universe1[index1++] = gameObject;
        if (lava)
            _stateMachine.universe2[index2++] = gameObject;

        switch (_stateMachine.startUniverse)
        {
            case 0: 
                if (!clouds)
                    gameObject.SetActive(false);
                break;
            case 1: 
                if (!water)
                    gameObject.SetActive(false);
                break;
            case 2: 
                if (!lava)
                    gameObject.SetActive(false);
                break;
        }*/
    }

}
