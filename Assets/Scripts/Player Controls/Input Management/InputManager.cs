using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour {

    // component necessary for switching action map
    [SerializeField] private PlayerInput playerInput;

    // game management components
    [SerializeField] private GameManager gameManager;
    [SerializeField] private StateMachine stateMachine;

    public float x = 0;
    public bool jumpPressed = false;
    public bool jumpChanged = false;
    public int universe = 0;
    void OnRoll(InputValue value) {
        x = value.Get<float>();
    }

    void OnJump() {
        jumpPressed = !jumpPressed;
        jumpChanged = true;
    }

    void OnSwitchUniverse(InputValue value) {
        UniverseCalculation((int)value.Get<float>());
        stateMachine.SetUniverse(universe);
    }

    void OnPauseGame() {
        playerInput.SwitchCurrentActionMap("MenuActions");
        gameManager.PauseGame();
    }

    void OnResumeGame() {
        playerInput.SwitchCurrentActionMap("GameActions");
        gameManager.ResumeGame();
    }

    //move this calculation to state machine script!
    private void UniverseCalculation(int toUniverse) {
        universe += toUniverse;

        if(universe >= 3) {
            universe = 0;
        } 
        if(universe <= -1) {
            universe = 2;
        }
    }
}
