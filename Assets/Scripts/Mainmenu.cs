using UnityEngine;
using UnityEngine.SceneManagement;

public class Mainmenu : MonoBehaviour
{
    public GameObject opcionesMenu;
    public GameObject mainMenu;

    //PANEL DE OPCIONES
    public void OpenOptionsPanel()
    {
        mainMenu.SetActive(false);
        opcionesMenu.SetActive(true);
    }

    //PANEL PRINCIPAL
    public void OpenMainmenuPanel()
    {
        mainMenu.SetActive(true);
        opcionesMenu.SetActive(false);
    }

    //BOTON SALIR
    public void QuitGame()
    {
        Application.Quit();
    }

    //JUGAR
    public void PlayGame()
    {
        SceneManager.LoadScene("Level0");
    }

}
