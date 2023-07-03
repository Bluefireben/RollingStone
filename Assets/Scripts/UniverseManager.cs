using System;
using UnityEngine;

public static class UniverseManager
{
    private static StateMachine _stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();

    public static void UpdateState(GameObject gameObject, Universe universeOfObject)
    {
        gameObject.SetActive(_stateMachine.GetUniverse() == universeOfObject);
    }
}