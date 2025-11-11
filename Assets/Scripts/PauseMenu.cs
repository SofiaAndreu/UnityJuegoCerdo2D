
using UnityEngine;
using UnityEngine.SceneManagement;

//SCRIPT PauseMenu - Sistema de pausa durante la ejecución del juego 
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu; // Referencia al panel UI de pausa
    private bool isPaused = false; // Estado actual de pausa (inactivo por defecto)

    void Update()
    {
        // DETECCIÓN DE TECLA ESC PARA PAUSAR/DESPAUSAR
        if (Input.GetKeyDown(KeyCode.Escape)) // Cuando se presiona ESC
        {
            if (isPaused) //Si ya está pausado
            {
                ResumeGame(); //Reanudar
            }
            else //Si no está pausado
            {
                PauseGame();  //Pausar
            }
        }
    }

    // FUNCIÓN PARA PAUSAR EL JUEGO - Muestra el menú y congela el tiempo.
    public void PauseGame()
    {
        pauseMenu.SetActive(true); // Muestra el menú de pausa
        Time.timeScale = 0f; // Congela el tiempo del juego (pausa física y animaciones)
        isPaused = true; // Actualiza estado
    }

    // BOTÓN "VOLVER" - Reanudar juego (misma función que ESC pero con click en boton asignado)
    public void ResumeGame()
    {
        pauseMenu.SetActive(false); // Oculta menú de pausa
        Time.timeScale = 1f; // Restaura tiempo normal del juego
        isPaused = false; //Actualiza estado
    }

    // BOTÓN "HOME" - Ir al menú principal (como en CreditsManager)
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; //Restaurar tiempo antes de cambiar escena
        SceneManager.LoadScene("MainMenu"); //Carga escena del menú principal
    }

    // BOTÓN "SALIR" - Cerrar aplicación
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; //Detiene juego en editor Unity
        #else
            Application.Quit(); //Cierra la aplicación en versión final
        #endif
    }
}