using UnityEngine;

public static class UniverseManager
{
    private static readonly StateMachine StateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();

    public static void UpdateState(GameObject gameObject, Universe universeOfObject)
    {
        gameObject.SetActive(StateMachine.GetUniverse() == universeOfObject);
    }

    public static Universe GetCurUniverse()
    {
        return StateMachine.GetUniverse();
    }
}