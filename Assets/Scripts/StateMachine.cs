using System;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.Serialization;

public class StateMachine : MonoBehaviour
{
    public GameObject[] gameObjects;
    public ReactiveProperty<Universe> curUniverse = new (Universe.Clouds);
    
    public void SetUniverse(int universe)
    {
        var universeConverted = (Universe) universe;
        foreach (var obj in gameObjects)
        {
            //playTransitionAnimation?
            obj.SetActive(obj.CompareTag(universeConverted.ConvertToTag()));
        }

        curUniverse.Value = universeConverted;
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