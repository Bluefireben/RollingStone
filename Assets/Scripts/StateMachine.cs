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
        SetSoundtrack((Universe) universe);
    }

    private void SetSoundtrack(Universe universe)
    {
        AudioManager.audioManager.SetMusic(universe);
    }

    public Universe GetUniverse()
    {
        return curUniverse.Value;
    }
}