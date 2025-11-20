using UnityEngine;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    // Referencia al slider que controlará el volumen
    public Slider volumeSlider;

    void Start()
    {
        // Al iniciar, el slider mostrará el volumen actual del juego
        volumeSlider.value = AudioListener.volume;

        // Cuando el valor del slider cambie, se llamará a la función ChangeVolume
        volumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    // Esta función se ejecuta cada vez que se mueve el slider
    void ChangeVolume(float value)
    {
        // Cambia el volumen general del juego (valor entre 0 y 1)
        AudioListener.volume = value;
    }
}
