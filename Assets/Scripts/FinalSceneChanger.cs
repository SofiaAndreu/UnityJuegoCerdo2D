using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalSceneChanger : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteScene = "Level3Final"; // ← CAMBIA ESTO para Level 2
    [SerializeField] private GameObject pantallaCompletado;
    [SerializeField] private float tiempoAntesDePantalla = 1f;
    [SerializeField] private float tiempoMostrarPantalla = 3f;

    private void Start()
    {
        Debug.Log("Script FinalSceneChanger iniciado en: " + gameObject.name);
        if (pantallaCompletado != null)
            pantallaCompletado.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger activado por: " + collision.gameObject.name);
        
        if (collision.CompareTag("Player"))
        {
            Debug.Log("PLAYER detectado - Iniciando secuencia...");
            Invoke("MostrarPantalla", tiempoAntesDePantalla);
        }
    }

    private void MostrarPantalla()
    {
        Debug.Log("Mostrando pantalla de completado");
        if (pantallaCompletado != null)
        {
            pantallaCompletado.SetActive(true);
            Debug.Log("Pantalla activada");
        }
        else
        {
            Debug.LogError("No hay pantalla asignada!");
        }
        
        Invoke("CambiarEscena", tiempoMostrarPantalla);
    }

    private void CambiarEscena()
    {
        Debug.Log("Cambiando a escena: " + nombreSiguienteScene);
        SceneManager.LoadScene(nombreSiguienteScene);
    }

    private void Update()
    {
        if (pantallaCompletado != null && pantallaCompletado.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            Debug.Log("Salto manual detectado");
            CambiarEscena();
        }
    }
}