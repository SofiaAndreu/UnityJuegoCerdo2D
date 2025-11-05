using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalSceneChanger : MonoBehaviour
{
    [SerializeField] private string nombreSiguienteScene = "Level3Final";
    [SerializeField] private GameObject pantallaCompletado;
    [SerializeField] private float tiempoAntesDePantalla = 1f;
    [SerializeField] private float tiempoMostrarPantalla = 3f;
    
    //Referencia al Canvas del juego
    [SerializeField] private GameObject canvasJuego;

    private void Start()
    {
        Debug.Log("Script FinalSceneChanger iniciado en: " + gameObject.name);
        if (pantallaCompletado != null)
            pantallaCompletado.SetActive(false);
            
        //Si no se asignó canvasJuego, buscarlo automáticamente
        if (canvasJuego == null)
        {
            canvasJuego = GameObject.FindGameObjectWithTag("GameCanvas");
            if (canvasJuego != null)
                Debug.Log("Canvas del juego encontrado automáticamente");
        }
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
        
        //Desactivar Canvas del juego
        if (canvasJuego != null)
        {
            canvasJuego.SetActive(false);
            Debug.Log("Canvas del juego desactivado");
        }
        
        if (pantallaCompletado != null)
        {
            pantallaCompletado.SetActive(true);
            Debug.Log("Pantalla completado activada");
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
        
        //Reactivar Canvas por si acaso (aunque se destruirá)
        if (canvasJuego != null)
            canvasJuego.SetActive(true);
            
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