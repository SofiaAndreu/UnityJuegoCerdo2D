using UnityEngine;
using UnityEngine.SceneManagement;//Manejo y cambio de escenas.

//SCRIPT CreditsManager - Maneja la pantalla de créditos y final del juego.
public class CreditsManager : MonoBehaviour
{
    //Panel UI que muestra imagen final/céditos
    public GameObject creditsPanel;
    
    //Al iniciar la escena
    void Start()
    {
        creditsPanel.SetActive(true);//Mostrar el panel automáticamente.
    }
    
    //Función: para el botón "Volver" (al menú de inicio)
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu"); //Carga la escena (MainMenu) del menú principal/inicio 
    }
    
    //Función: para el botón "Salir" (del juego)
    public void QuitGame()
    {   
        //Si estamos en el editor de Unity 
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; //Para el juego en el editor
        //Si estamos en una versión compilada del juego
        #else
            Application.Quit(); //Cierra la aplicación
        #endif
    }
}