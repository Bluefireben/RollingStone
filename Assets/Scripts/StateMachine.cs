using System;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public GameObject[] universe0;
    public GameObject[] universe1;
    public GameObject[] universe2;

    public int startUniverse = 0;

    private GameObject[] _curUniverse;

    private bool _set = false;

    /// <summary>
    /// Switches to the universe specified by number [newUniverse]
    /// 0 => Wolken,
    /// 1 => Wasser,
    /// 2 => Feuer
    /// </summary>
    /// <param name="newUniverse"></param>
    /// <exception cref="ArgumentException"></exception>
    public void SetUniverse(int newUniverse)
    {
        if (!_set)
            Set();
        
        foreach (var obj in _curUniverse)
        {
            obj.SetActive(false);
        }

        _curUniverse = newUniverse switch
        {
            0 => universe0,
            1 => universe1,
            2 => universe2,
            _ => throw new ArgumentException("Integer parameter must be 0,1 or 2! Parameter given: " + newUniverse)
        };

        foreach (var obj in _curUniverse)
        {
            obj.SetActive(true);
        }
        
        SetSoundtrack(newUniverse);
    }

    private void Set()
    {
        _curUniverse = startUniverse switch
        {
            0 => universe0,
            1 => universe1,
            2 => universe2,
            _ => universe0
        };
        _set = true;
    }

    private void SetSoundtrack(int track)
    {
        //TODO Schnittstelle zu Fmod mit Placeholdermusik
    }
}
