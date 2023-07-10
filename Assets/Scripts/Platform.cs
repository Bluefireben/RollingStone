using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Platform : MonoBehaviour
{
    /// specifies the universes of the platform
    public List<Universe> myUniverses;

    private void Start()
    {
        var stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();
        gameObject.SetActive(myUniverses.Contains(stateMachine.curUniverse.Value));
        
        stateMachine.curUniverse.Subscribe(Observer.Create<Universe>(
            universe =>
            {
                gameObject.SetActive(myUniverses.Contains(universe));
            }));
    }
}
