using UnityEngine;

public class TunnelVisionController : MonoBehaviour
{
    [Header("Tunnel Vision Settings")]
    public Material tunnelVisionMaterial;
    public float transitionDuration = 2.0f;
    public float minRadius = 0.1f;
    public float maxRadius = 0.5f;
    
    private bool isActive = false;
    private float currentRadius;
    private float targetRadius;
    private float transitionTimer;
    private bool isTransitioning = false;

    void Start()
    {
        // Configurar radio inicial
        currentRadius = maxRadius;
        targetRadius = maxRadius;
        tunnelVisionMaterial.SetFloat("_Radius", maxRadius);
        tunnelVisionMaterial.SetVector("_Center", new Vector4(0.5f, 0.5f, 0, 0));
    }

    void Update()
    {
        if (isTransitioning)
        {
            transitionTimer += Time.deltaTime;
            float t = transitionTimer / transitionDuration;
            
            // Interpolación suave
            currentRadius = Mathf.Lerp(currentRadius, targetRadius, t);
            tunnelVisionMaterial.SetFloat("_Radius", currentRadius);
            
            if (Mathf.Abs(currentRadius - targetRadius) < 0.01f)
            {
                isTransitioning = false;
                currentRadius = targetRadius;
            }
        }
    }

    public void ActivateTunnelVision()
    {
        if (!isActive)
        {
            targetRadius = minRadius;
            isTransitioning = true;
            transitionTimer = 0f;
            isActive = true;
        }
    }

    public void DeactivateTunnelVision()
    {
        if (isActive)
        {
            targetRadius = maxRadius;
            isTransitioning = true;
            transitionTimer = 0f;
            isActive = false;
        }
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, tunnelVisionMaterial);
    }
}