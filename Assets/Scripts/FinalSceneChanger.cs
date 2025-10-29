using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalSceneChanger : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteScene = "Level2";
    
    // Variables para los tiempos de espera
    [SerializeField] private float tiempoAntesDePantalla = 1f; // Espera antes de mostrar pantalla
    [SerializeField] private float tiempoMostrarPantalla = 3f; // Tiempo que se muestra la pantalla
    
    // Referencia a la pantalla
    [SerializeField] private GameObject pantallaCompletado;

    private bool nivelCompletado = false;

    private void Start()
    {
        // Asegurarse que la pantalla esté desactivada al inicio
        if (pantallaCompletado != null)
            pantallaCompletado.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !nivelCompletado)
        {
            nivelCompletado = true;
            IniciarSecuenciaCompletado();
        }
    }

    private void IniciarSecuenciaCompletado()
    {
        // 1. Detener al jugador inmediatamente
        DetenerJugador();

        // 2. Esperar un tiempo antes de mostrar la pantalla
        Invoke("MostrarPantallaCompletado", tiempoAntesDePantalla);
    }

    private void DetenerJugador()
    {
        // Encontrar al jugador y detener su movimiento
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            // Detener velocidad si tiene Rigidbody2D
            Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            // Desactivar scripts de movimiento (opcional)
            MonoBehaviour[] scripts = jugador.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                // Mantener activos solo los scripts esenciales
                if (script.GetType() != typeof(Transform) && 
                    script.GetType() != typeof(Animator) &&
                    script != this)
                {
                    script.enabled = false;
                }
            }
        }
    }

    private void MostrarPantallaCompletado()
    {
        // Mostrar la pantalla de nivel completado
        if (pantallaCompletado != null)
        {
            pantallaCompletado.SetActive(true);
        }

        // Programar el cambio de escena después de mostrar la pantalla
        Invoke("CargarSiguienteScene", tiempoMostrarPantalla);
    }

    private void CargarSiguienteScene()
    {
        // Carga la escena por nombre
        SceneManager.LoadScene(nombreSiguienteScene);
    }

    private void Update()
    {
        // Permitir saltar la pantalla con click/espacio (solo cuando la pantalla esté visible)
        if (nivelCompletado && pantallaCompletado != null && pantallaCompletado.activeInHierarchy)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                CancelInvoke("CargarSiguienteScene"); // Cancelar invocación pendiente
                CargarSiguienteScene();
            }
        }
    }
}