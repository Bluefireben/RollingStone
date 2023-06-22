using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public GameObject[] universe1;
    public GameObject[] universe2;
    public GameObject[] universe3;

    private GameObject[] _curUniverse;

    /// <summary>
    /// Switches to the universe specified by number [newUniverse]
    /// </summary>
    /// <param name="newUniverse"></param>
    /// <exception cref="ArgumentException"></exception>
    public void SetUniverse(int newUniverse)
    {
        foreach (var obj in _curUniverse)
        {
            obj.SetActive(false);
        }

        _curUniverse = newUniverse switch
        {
            1 => universe1,
            2 => universe2,
            3 => universe3,
            _ => throw new ArgumentException("Integer parameter must be 1,2 or 3! Parameter given: " + newUniverse)
        };

        foreach (var obj in _curUniverse)
        {
            obj.SetActive(true);
        }
        
        SetSoundtrack(newUniverse);
    }

    private void SetSoundtrack(int track)
    {
        
    }
}
