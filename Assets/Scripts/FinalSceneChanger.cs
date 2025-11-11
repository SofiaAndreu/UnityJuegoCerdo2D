using UnityEngine;
using UnityEngine.SceneManagement;

//SCRIPT FinalSceneChanger - Controla la transición entre escenas al completar un nivel
public class FinalSceneChanger : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteScene = "Level3Final"; //Nombre de la siguiente escena a cargar.
    [SerializeField] private GameObject pantallaCompletado; //Panel que muestra la imagen  de "Nivel Completado".
    [SerializeField] private float tiempoAntesDePantalla = 1f; //Tiempo de espera antes de mostrar el panel anterior ("pantallaCompletado")
    [SerializeField] private float tiempoMostrarPantalla = 3f; //Tiempo en el que se muestra el panel ("pantallaCompletado").
    
    [SerializeField] private GameObject canvasJuego; //Canvas principal que contiene el panel (oculto inicialmente).

    private void Start()
    {
        //Asegurar que la "pantallaCompletado" está oculta inicialmente.
        if (pantallaCompletado != null)
            pantallaCompletado.SetActive(false);
    }

    //Verificar cuando un objeto entra en el trigger.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Verificar que es el "Player"
        if (collision.CompareTag("Player"))
        {
            Invoke("MostrarPantalla", tiempoAntesDePantalla); //Esperar tiempo establecido y a continuación mostrar la pantalla.
        }
    }

    //ACTIVACIÓN DE pantallaCompletado
    private void MostrarPantalla()
    {
        //Se oculta la interfaz de vidas y recolector/contador 
        if (canvasJuego != null)
        {
            canvasJuego.SetActive(false);
        }
        
        //Mostrar la pantalla con la imagen de "Nivel Completado" 
        pantallaCompletado.SetActive(true);

        //Programar el cambio de escena despues de mostrar la pantalla
        Invoke("CambiarEscena", tiempoMostrarPantalla);
    }

    //CAMBIO DE ESCENA
    private void CambiarEscena()
    {  
        SceneManager.LoadScene(nombreSiguienteScene); //Carga la escena siguiente especificada en el inspector (según el nivel).
    }

    private void Update()
    {
        //Permitir el salto/omisión de la pantalla "Nivel Completado"
        if (pantallaCompletado != null && pantallaCompletado.activeInHierarchy && Input.GetMouseButtonDown(0)) //Al hacer click con la pantalla activa
        {
            CambiarEscena(); //cambia la escena directamente
        }
    }
}