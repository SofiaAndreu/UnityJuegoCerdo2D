using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalSceneChanger : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteScene = "Level1Ending";

    //Variables para esperar xf segundos antes de cambiar de escena
    [SerializeField] private bool esperarParaCambio = false;
    [SerializeField] private float tiempoEspera = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (esperarParaCambio)
            {
                Invoke("CargarSiguienteScene", tiempoEspera);
            }
            else
            {
                CargarSiguienteScene();
            }
        }
    }

    private void CargarSiguienteScene()
    {
        //Carga la escena por nombre
        SceneManager.LoadScene(nombreSiguienteScene);
    }

}
