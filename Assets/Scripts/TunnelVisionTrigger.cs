using UnityEngine;

public class TunnelVisionTrigger : MonoBehaviour
{
    public TunnelVisionController tunnelVisionController;
    private bool hasTriggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            if (tunnelVisionController != null)
            {
                tunnelVisionController.ActivateTunnelVision();
                hasTriggered = true;
            }
        }
    }
}