using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject settingsUI;
    public GameObject mainMenuUI;
    public GameObject pauseMenuUI;
    public GameObject pauseSettingsUI;
    public GameObject pauseMenuBackgroundUI;
    public GameObject winScreenUI;
    


    public bool gamePause = false;
    public bool gameWon = false;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (gamePause)
                ResumeGame();
            else
                PauseGame();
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
        pauseMenuBackgroundUI?.SetActive(false);
        pauseSettingsUI?.SetActive(false);
        pauseMenuUI?.SetActive(false);
        Time.timeScale = 1f;
        gamePause = false;
    }

    public void PauseGame(bool showPauseMenu = true)
    {
        if (showPauseMenu)
        {
            pauseMenuBackgroundUI?.SetActive(true);
            pauseMenuUI?.SetActive(true);
        }
        Time.timeScale = 0f;
        gamePause = true;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Lara", LoadSceneMode.Single);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void WinScreen()
    {
        StartCoroutine(WaitBeforeQuit());
    }

    IEnumerator WaitBeforeQuit()
    {
        //PauseGame(false);
        gameWon = true;
        winScreenUI?.SetActive(true);
        yield return new WaitForSeconds(1);
        ExitToMenu();
    }
}
