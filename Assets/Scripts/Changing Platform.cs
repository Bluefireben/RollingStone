using System;
using System.Collections.Generic;
using UnityEngine;

public class ChangingPlatform : Platform
{
    private float _counter;
    private float _swapIntervalInSeconds = 3;

    /// <summary>
    /// Sets the interval for switching between universes, default value is 3 seconds.
    /// </summary>
    public void Init(float swapInterval)
    {
        _swapIntervalInSeconds = swapInterval;
    }
    
    private void FixedUpdate()
    {
        _counter += Time.deltaTime;
        if (_counter < _swapIntervalInSeconds) return;
        
        _counter = 0;
        myUniverses = new List<Universe>
        {
            myUniverses[0].Next()
        };
        UniverseManager.UpdateState(gameObject, myUniverses[0]);
    }
}