using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject settingsUI;
    public GameObject mainMenuUI;
    public GameObject pauseMenuUI;
    public GameObject pauseSettingsUI;
    public GameObject pauseMenuBackgroundUI;
    public GameObject winScreenUI;
    public GameObject loseScreenUI;

    // component necessary for switching action map
    [SerializeField] private PlayerInput playerInput;

    public bool gamePause = false;
    public bool gameEnded = false;

    // for testing with active uis: deactivate uis upon game start
    void Start() {
        GameObject[] UIs = {settingsUI, pauseMenuUI, pauseSettingsUI, pauseMenuBackgroundUI, winScreenUI};
        for(int i = 0; i < UIs.Length; i++) {
            if(UIs[i] != null) UIs[i].SetActive(false);
        }
    }

    public void ToggleSettings()
    {
        if (settingsUI != null && mainMenuUI != null)
        {
            settingsUI.SetActive(!settingsUI.activeSelf);
            mainMenuUI.SetActive(!mainMenuUI.activeSelf);
        }
    }

    public void TogglePauseSettings()
    {
        if (pauseSettingsUI != null && pauseMenuUI != null)
        {
            pauseSettingsUI.SetActive(!pauseSettingsUI.activeSelf);
            pauseMenuUI.SetActive(!pauseMenuUI.activeSelf);
        }
    }

    public void ResumeGame()
    {
        playerInput.SwitchCurrentActionMap("GameActions");
        pauseMenuBackgroundUI.SetActive(false);
        pauseSettingsUI.SetActive(false);
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        gamePause = false;
    }

    public void PauseGame(bool showPauseMenu = true)
    {
        if (showPauseMenu)
        {
            pauseMenuBackgroundUI.SetActive(true);
            pauseMenuUI.SetActive(true);
        }
        playerInput.SwitchCurrentActionMap("MenuActions");
        Time.timeScale = 0f;
        gamePause = true;
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Lara_FinalAssets", LoadSceneMode.Single);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ExitToMenu()
    {
        AudioManager.audioManager.ResetMusic();
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void WinScreen()
    {
        gameEnded = true;
        winScreenUI.SetActive(true);
        AudioManager.audioManager.ResetMusic();
        StartCoroutine(WaitBeforeQuit());
    }

    public void LoseScreen()
    {
        gameEnded = true;
        loseScreenUI.SetActive(true);
        AudioManager.audioManager.ResetMusic();
        StartCoroutine(WaitBeforeQuit());
    }

    IEnumerator WaitBeforeQuit()
    {
        yield return new WaitForSeconds(1);
        Cursor.visible = true;
        ExitToMenu();
    }

    public void HideCursor()
    {
        Cursor.visible = false;
    }
}
