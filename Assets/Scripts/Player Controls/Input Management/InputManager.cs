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
    [SerializeField] private UniverseUI universeUI;

    public float x = 0;
    public bool jumpPressed = false;
    public bool jumpChanged = false;
    public int universe = 0;

    void Awake() {
        universeUI = GameObject.Find("ElementUI").GetComponent<UniverseUI>();
    }

    void OnRoll(InputValue value) {
        x = value.Get<float>();
    }

    void OnJump() {
        jumpPressed = !jumpPressed;
        jumpChanged = true;
    }

    void OnSwitchUniverse(InputValue value) {
        if(value.Get<float>()>0) {
            universeUI.RotateTriangleClockwise();
        } else {
            universeUI.RotateTriangleCounterClockwise();
        }
    }

    void OnPauseGame() {
        gameManager.PauseGame();
        Cursor.visible = true;
        AudioManager.audioManager.StopRolling();
    }

    void OnResumeGame() {
        gameManager.ResumeGame();
        Cursor.visible = false;
    }
}
