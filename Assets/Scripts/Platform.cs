using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Platform : MonoBehaviour
{
    /// specifies the universes of the platform
    public List<Universe> myUniverses;

    private bool _isActive = true;
    
    private void Start()
    {
        var stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();
        gameObject.SetActive(myUniverses.Contains(stateMachine.curUniverse.Value));
        
        stateMachine.curUniverse.Subscribe(Observer.Create<Universe>(
            universe =>
            {
                if (!myUniverses.Contains(universe) && _isActive)
                {
                    gameObject.GetComponent<DissolveToggle>().enabled = true;
                    _isActive = false;
                }
                else if(myUniverses.Contains(universe) && !_isActive)
                {
                    gameObject.GetComponent<DissolveToggle>().enabled = true;
                    _isActive = true;
                }
            }));
    }
}
