using System;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.Serialization;

public class StateMachine : MonoBehaviour
{
    public ReactiveProperty<Universe> curUniverse = new (Universe.Clouds);
    
    public void SetUniverse(int universe)
    {
        curUniverse.Value = (Universe) universe;
        SetSoundtrack(universe);
    }

    private void SetSoundtrack(int track)
    {
        //TODO Schnittstelle zu Fmod mit Placeholdermusik
    }

    public Universe GetUniverse()
    {
        return curUniverse.Value;
    }
}