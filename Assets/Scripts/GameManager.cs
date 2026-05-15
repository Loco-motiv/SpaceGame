using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private FinishZone finishZoneScript;
    private int totalBeacons;
    private int beaconsRemaining;
    private float levelStartTime;
    private bool levelCompleted;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.rKey.wasPressedThisFrame)
        {
            RestartLevel();
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            QuitGame();
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Exiting game...");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void InitializeLevel(GameObject finishZone)
    {
        if (finishZone != null)
        {
            finishZoneScript = finishZone.GetComponent<FinishZone>();
        }

        levelStartTime = Time.time;

        Beacon[] beaconsOnScene = FindObjectsByType<Beacon>(FindObjectsInactive.Include);
        totalBeacons = beaconsOnScene.Length;
        beaconsRemaining = totalBeacons;

        foreach (Beacon beacon in beaconsOnScene)
        {
            beacon.OnCollected += HandleBeaconCollected;
        }
    }

    private void HandleBeaconCollected()
    {
        beaconsRemaining--;

        if (beaconsRemaining <= 0)
        {
            CompleteLevel();
        }
    }

    private void CompleteLevel()
    {
        if (levelCompleted) return;

        levelCompleted = true;

        if (finishZoneScript != null)
        {
            finishZoneScript.Unlock();
        }
    }

    public void CompleteGame()
    {
        Debug.Log($"Level done in: {GetElapsedTime():F2} seconds.");
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        UIManager ui = FindAnyObjectByType<UIManager>();
        if (ui != null)
        {
            ui.ShowWinScreen(GetElapsedTime());
        }

        Time.timeScale = 0.1f;
    }

    public float GetElapsedTime() => Time.time - levelStartTime;
    public int GetBeaconsRemaining() => beaconsRemaining;
    public int GetTotalBeacons() => totalBeacons;
}