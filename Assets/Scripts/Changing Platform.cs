using System;
using UnityEngine;

public class ChangingPlatform : MonoBehaviour
{
    private Universe _curUniverse = Universe.Clouds;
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
        _curUniverse = _curUniverse.Next();
        GameObject o;
        (o = gameObject).tag = _curUniverse.ConvertToTag();
        UniverseManager.UpdateState(o, _curUniverse); //TODO
    }
}