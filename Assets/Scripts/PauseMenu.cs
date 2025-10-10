using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    private bool isPaused = false;

    void Update()
    {
        //Cuando se pulsa "ESC" 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    //PAUSA
    public void Pause()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    //IR A HOME (INICIO)
    public void OpenHome()
    {
        SceneManager.LoadScene("MainMenu");
    }

    //VOLVER AL JUEGO
    public void Resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    //AJUSTES/OPCIONES
    public void OpenOptions()
    {
        SceneManager.LoadScene("");
    }
    
    //SALIR
     public void QuitGame()
    {
        Application.Quit();
    }

}
