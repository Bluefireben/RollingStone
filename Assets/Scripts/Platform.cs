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
    private DissolveToggle _dissolveToggle;


    
    private void Start()
    {

        if (!myUniverses.Contains(Universe.Clouds))
        {
            gameObject.GetComponent<DissolveToggle>().ToggleDissolve();
        }
        var stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();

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
                    gameObject.GetComponent<Collider2D>().enabled = true;
                    gameObject.GetComponent<DissolveToggle>().enabled = true;
                    _isActive = true;
                }
            }));
    }
}