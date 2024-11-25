using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject defeatMenu;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private LayerMask bullets;

    public static GameManager instance;
    public KeyCode resetKey = KeyCode.R;
    public KeyCode pauseKey = KeyCode.Escape;
    
    internal bool defeated;
    private bool godMode = false;
    private bool paused = false;
    private int winCondition = 0;

    private void Awake()
    {
        instance = this;
        defeated = false;
        DisableCursor();
        ResumeTime();
    }
    private void Update()
    {
        GodMode();
        Inputs();
    }

    private void Inputs()
    {
        if (Input.GetKeyDown(resetKey)) 
            RestartGame();
        if (Input.GetKeyDown(pauseKey) && !defeated)
        {
            PauseMenu();
        }
    }
    public void PauseMenu()
    {
        if (!paused)
        {
            StopTime();
            EnableCursor();
            pauseMenu.SetActive(true);
            paused = true;
        }
        else if (paused)
        {
            ResumeTime();
            DisableCursor();
            pauseMenu.SetActive(false);
            paused = false;
        }
    }
    public void DisableCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void EnableCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void ReturnMainMenu()
    {
        EnableCursor();
        SceneManager.LoadScene(sceneBuildIndex: 0);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(sceneBuildIndex: 1);
    }
    public void Defeat()
    {
        StopTime();
        defeatMenu.SetActive(true);
        EnableCursor();
        defeated = true;
    }
    public void GameWon()
    {
        StopTime();
        EnableCursor();
        winMenu.SetActive(true);
    }
    public void AddWinCondition()
    {
        winCondition++;
        if (winCondition == 2)
        {
            GameWon();
        }
    }
    public void StopTime()
    {
        Time.timeScale = 0f;
    } 
    public void ResumeTime()
    {
        Time.timeScale = 1f;
    }
    private void GodMode()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (!godMode)
            {
                GameObject.Find("Player").GetComponentInChildren<BoxCollider>().excludeLayers = bullets;
                godMode = true;
            }
            else if (godMode)
            {
                GameObject.Find("Player").GetComponentInChildren<BoxCollider>().excludeLayers = 0;
                godMode = false;
            }
        }
    }
}
