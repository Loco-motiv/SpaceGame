using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private Rigidbody playerRb;
    
    [SerializeField] private GameObject winScreenPanel; 
    [SerializeField] private TextMeshProUGUI winTimeText;

    private void Start()
    {
        if (winScreenPanel != null) winScreenPanel.SetActive(false);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        int remaining = GameManager.Instance.GetBeaconsRemaining();
        int total = GameManager.Instance.GetTotalBeacons();
        float time = GameManager.Instance.GetElapsedTime();
        
        Vector3 vel = playerRb != null ? playerRb.linearVelocity : Vector3.zero;
        Vector3 angVel = playerRb != null ? playerRb.angularVelocity * Mathf.Rad2Deg : Vector3.zero;
        float speed = vel.magnitude;

        string brakeStatus = "";
        if (playerRb != null && playerRb.TryGetComponent(out ShipController ship))
        {
            float brakeTimer = ship.GetBrakeCooldownRemaining();
            if (brakeTimer <= 0)
                brakeStatus = "<color=green>READY (Shift)</color>";
            else
                brakeStatus = $"<color=red>{brakeTimer:F1}s</color>";
        }

        statsText.text = $"Beacons: {total - remaining} / {total}\n" +
                         $"Time: {time:F1} sec\n" +
                         $"Speed: {speed:F0} m/s\n" +
                         $"Brake: {brakeStatus}\n\n" +
                         $"<size=80%><color=#cccccc>" +
                         $"<b>Controls:</b>\n" +
                         $"W/A/S/D - Move\n" +
                         $"Space/C - Up / Down\n" +
                         $"Q/E - Roll\n" +
                         $"Mouse - Turn\n" +
                         $"Shift - Brake\n" +
                         $"R - Restart\n" +
                         $"Esc - Exit</color></size>";

        if (remaining <= 0)
        {
            statusText.text = "Hyperjump is ready: go to the finish!";
            statusText.color = Color.green;
        }
        else
        {
            statusText.text = "Collecting beacons...";
            statusText.color = Color.white;
        }
    }

    public void ShowWinScreen(float finalTime)
    {
        if (winScreenPanel != null) winScreenPanel.SetActive(true);
        
        if (winTimeText != null) 
        {
            winTimeText.text = $"Level completed in: {finalTime:F1} seconds!\n" +
                               "<size=70%><color=#aaaaaa>Press [R] to Restart\n" +
                               "Press [Esc] to Exit Game</color></size>";
        }

        if (statsText != null) statsText.gameObject.SetActive(false);
        if (statusText != null) statusText.gameObject.SetActive(false);
    }
}