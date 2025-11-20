using UnityEngine;
using UnityEngine.UI;

public class FullscreenToggle : MonoBehaviour
{
    public Toggle fullscreenToggle;  // Toggle de pantalla completa

    void Start()
    {
        //Configura el estado inicial del Toggle
        fullscreenToggle.isOn = Screen.fullScreen;

        //Escucha cambios en el Toggle
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

        //Log inicial
        Debug.Log("Estado inicial pantalla completa: " + Screen.fullScreen);
    }

    void SetFullscreen(bool isFullscreen)
    {
        //Cambia el modo de pantalla
        Screen.fullScreen = isFullscreen;

        //Log para debugging
        Debug.Log("Pantalla completa cambiado a: " + isFullscreen);
    }
}
