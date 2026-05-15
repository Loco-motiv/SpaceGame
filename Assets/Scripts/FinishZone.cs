using UnityEngine;

public class FinishZone : MonoBehaviour
{
    [SerializeField] private MeshRenderer zoneRenderer;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    private bool isUnlocked = false;

    private void Start()
    {
        SetVisuals(lockedColor);
    }

    public void Unlock()
    {
        isUnlocked = true;
        SetVisuals(unlockedColor);
    }

    private void SetVisuals(Color color)
    {
        if (zoneRenderer != null)
        {
            zoneRenderer.material.color = color;
            
            zoneRenderer.material.EnableKeyword("_EMISSION");
            zoneRenderer.material.SetColor("_EmissionColor", color * 2f); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isUnlocked) return;

        if (other.CompareTag("Player"))
        {
            GameManager.Instance.CompleteGame();
        }
    }
}