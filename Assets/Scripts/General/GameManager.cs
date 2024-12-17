using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using Unity.Burst;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject defeatMenu;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject debugMenu;

    private TextMeshProUGUI hitBoxText;
    private TextMeshProUGUI comboText;
    public static GameManager instance;
    public KeyCode resetKey = KeyCode.R;
    public KeyCode pauseKey = KeyCode.Escape;
    public KeyCode debugKey = KeyCode.P;
    
    [NonSerialized]public bool paused = false;
    [NonSerialized]public bool debugOpened = false;
    
    internal bool defeated;
    private int winCondition = 0;

    private void Awake()
    {
        instance = this;
        defeated = false;
        DisableCursor();
        ResumeTime();
        hitBoxText = GameObject.Find("HitBox Text").GetComponent<TextMeshProUGUI>();
        comboText = GameObject.Find("Combo Text").GetComponent<TextMeshProUGUI>();
        debugMenu.SetActive(false);
    }
    private void Update()
    {
        Inputs();
        if (debugOpened)
        {
            hitBoxText.text = "Sword Hit Box " + PlayerAnimations.instance.swordHitBox.enabled;
            comboText.text = "combo Step " + PlayerAnimations.instance.comboStep
                           + "\n not Attacking " + PlayerAnimations.instance.notAttacking
                           + "\n buffered Input " + PlayerAnimations.instance.bufferedInput
                           + "\n combo on cooldown " + PlayerAnimations.instance.comboOnCooldown;
        }
    }

    private void Inputs()
    {
        if (Input.GetKeyDown(resetKey)) 
            RestartGame();
        if (Input.GetKeyDown(pauseKey) && !defeated)
        {
            PauseMenu();
        }
        if (Input.GetKeyDown(debugKey))
        {
            DebugMenu();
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
    public void DebugMenu()
    {
        if (!debugOpened)
        {
            debugMenu.SetActive(true);
            debugOpened = true;
        }
        else if (debugOpened)
        {
            debugMenu.SetActive(false);
            debugOpened = false;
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
}
