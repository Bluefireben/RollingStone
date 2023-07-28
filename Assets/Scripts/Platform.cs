using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class Platform : MonoBehaviour
{
    /// specifies the universes of the platform
    public List<Universe> myUniverses;
    private DissolveToggle _dissolveToggle;
    public Texture2D[] universeTextures; //0 cloud, 1 water, 2 lava

    private int oldUniverse = 0;
    private int newUniverse;
    private bool _isActive = true;

    public bool isToggleable;


    private void Start()
    {
        _dissolveToggle = GetComponent<DissolveToggle>();

        if (!myUniverses.Contains(Universe.Clouds))
        {
            if (_dissolveToggle == null)
            {
                Debug.Log(transform.position);
            }

            _dissolveToggle.ToggleDissolve(universeTextures[0], universeTextures[0]);
        }

        var stateMachine = GameObject.Find("StateMachine").GetComponent<StateMachine>();

        stateMachine.curUniverse.Subscribe(Observer.Create<Universe>(
            universe =>
            {
                newUniverse = (int) universe;
                if (!myUniverses.Contains(universe) && _isActive)
                {
                    _isActive = false;
                }
                else if(myUniverses.Contains(universe) && !_isActive)
                {
                    gameObject.GetComponent<Collider2D>().enabled = true;
                    _isActive = true;
                }
            }));
    }

    public void Toggle()
    {
        _dissolveToggle.ToggleDissolve(universeTextures[oldUniverse], universeTextures[newUniverse]);
        oldUniverse = newUniverse;
    }
}
