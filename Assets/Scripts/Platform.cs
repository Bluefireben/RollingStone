using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Platform : MonoBehaviour
{
    /// specifies the universes of the platform
    public List<Universe> myUniverses;
    private DissolveToggle _dissolveToggle;
    private SpriteRenderer spriteRenderer;
    public Sprite[] universeTextures; //0 cloud, 1 water, 2 lava

    private int oldUniverse = 0;
    private int newUniverse;

    public bool isToggleable;


    private void Start()
    {
        if(myUniverses.Count == 3) {
            isToggleable = false;
        }
        _dissolveToggle = GetComponent<DissolveToggle>();

        if (!myUniverses.Contains(Universe.Clouds))
        {
            if (_dissolveToggle == null)
            {
                Debug.Log(transform.position);
            }
            _dissolveToggle.isActive = false;
        }

        if(isToggleable) {
            _dissolveToggle.ToggleDissolve(universeTextures[0], universeTextures[0]);
        }

        var stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();

        stateMachine.curUniverse.Subscribe(Observer.Create<Universe>(
            universe =>
            {
                newUniverse = (int) universe;
                if (!myUniverses.Contains(universe))
                {
                    _dissolveToggle.isActive = false;
                }
                else if(myUniverses.Contains(universe))
                {
                    _dissolveToggle.isActive = true;
                }
            }));
    }

    public void Toggle()
    {
        _dissolveToggle.ToggleDissolve(universeTextures[oldUniverse], universeTextures[newUniverse]);
        oldUniverse = newUniverse;
    }
}
