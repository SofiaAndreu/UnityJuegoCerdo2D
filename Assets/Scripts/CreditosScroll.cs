using UnityEngine;
using UnityEngine.UI;

public class CreditosScroll : MonoBehaviour
{
    [Header("Configuración Scroll")]
    public float velocidadScroll = 30f;
    public float posicionFinal = 1000f;
    public float tiempoEsperaInicio = 1f;
    
    private RectTransform rectTransform;
    private Vector2 posicionInicial;
    private bool puedeScrollear = false;
    
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        posicionInicial = rectTransform.anchoredPosition;
        
        // Esperar un poco antes de empezar a scrollear
        Invoke("IniciarScroll", tiempoEsperaInicio);
    }
    
    private void IniciarScroll()
    {
        puedeScrollear = true;
    }
    
    private void Update()
    {
        if (puedeScrollear)
        {
            // Mover los créditos hacia arriba
            rectTransform.anchoredPosition += Vector2.up * velocidadScroll * Time.deltaTime;
            
            // Verificar si llegó al final
            if (rectTransform.anchoredPosition.y >= posicionFinal)
            {
                puedeScrollear = false;
                
                // Aquí podrías mostrar botones de acción
                Debug.Log("Fin de los créditos");
            }
        }
    }
    
    // Reiniciar créditos para mostrarlos de nuevo
    public void ReiniciarCreditos()
    {
        rectTransform.anchoredPosition = posicionInicial;
        puedeScrollear = false;
        Invoke("IniciarScroll", tiempoEsperaInicio);
    }
}