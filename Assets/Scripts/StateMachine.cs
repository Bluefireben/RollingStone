using System;
using System.Linq;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public GameObject[] gameObjects;
    private Universe _curUniverse = Universe.Clouds;

    /// <summary>
    /// Switches to the universe specified by enum [universe]
    /// </summary>
    /// <param name="universe"></param>
    /// <exception cref="ArgumentException"></exception>
    public void SetUniverse(int universe)
    {
        var universeConverted = (Universe) universe;
        foreach (var obj in gameObjects)
        {
            //playTransitionAnimation?
            obj.SetActive(obj.CompareTag(universeConverted.ConvertToTag()));
        }

        _curUniverse = universeConverted;
        SetSoundtrack(universe);
    }

    private void SetSoundtrack(int track)
    {
        //TODO Schnittstelle zu Fmod mit Placeholdermusik
    }

    public Universe GetUniverse()
    {
        return 0;
    }
}