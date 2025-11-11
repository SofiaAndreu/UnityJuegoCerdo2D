using UnityEngine;
using UnityEngine.SceneManagement;

//SCRIPT Mainmenu - Controla el menú principal del juego 
public class Mainmenu : MonoBehaviour
{
    public GameObject opcionesMenu; //Panel de opciones (OptionsMenu)
    public GameObject mainMenu; //Panel de menú principal (MainMenu)

    //PANEL DE OPCIONES
    public void OpenOptionsPanel()
    {
        mainMenu.SetActive(false); //Se desactiva/oculta el panel de menu principall (MainMenu)
        opcionesMenu.SetActive(true);//Se activa/muestra el panel de opciones (OptionsMenu)
    }

    //PANEL PRINCIPAL
    public void OpenMainmenuPanel()
    {
        mainMenu.SetActive(true); //Activa/Muestra el menu de inicio/principall (MainMenu)
        opcionesMenu.SetActive(false); //Oculta el menu de opciones (OptionsMenu)
    }

    //BOTON SALIR
    public void QuitGame()
    {
        Application.Quit(); //Cierra la aplicación
    }

    //JUGAR - Inicia el juego
    public void PlayGame()
    {
        SceneManager.LoadScene("Level0"); //Carga el nivel 0 (primer nivel)
    }
}
