using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinalSceneManager : MonoBehaviour
{
    [Header("Pantallas")]
    public GameObject imagenFinalPanel;
    public GameObject creditosPanel;
    
    [Header("Configuración")]
    public float tiempoMostrarImagen = 3f; // Tiempo en segundos
    public string nombreEscenaMenuPrincipal = "MenuPrincipal";
    
    private void Start()
    {
        // Mostrar primero la imagen
        MostrarImagenFinal();
    }
    
    private void MostrarImagenFinal()
    {
        // Activar panel de imagen, desactivar créditos
        imagenFinalPanel.SetActive(true);
        creditosPanel.SetActive(false);
        
        // Después de un tiempo, mostrar créditos
        Invoke("MostrarCreditos", tiempoMostrarImagen);
    }
    
    private void MostrarCreditos()
    {
        // Desactivar imagen, activar créditos
        imagenFinalPanel.SetActive(false);
        creditosPanel.SetActive(true);
    }
    
    // Método para volver al menú principal (llamar desde botón)
    public void VolverAlMenuPrincipal()
    {
        SceneManager.LoadScene(nombreEscenaMenuPrincipal);
    }
    
    // Método para salir del juego (llamar desde botón)
    public void SalirDelJuego()
    {
        Application.Quit();
        
        // Para testing en el editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}