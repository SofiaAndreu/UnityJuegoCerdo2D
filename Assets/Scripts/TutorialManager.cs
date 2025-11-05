using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [Header("Paneles de Tutorial")]
    public GameObject panelMovimiento;
    public GameObject panelSalto;
    public GameObject panelFresas;
    public GameObject panelPeligros;
    public GameObject panelBarriles;
    public GameObject panelMeta;

    [Header("Objetos del Tutorial")]
    public GameObject primeraFresa;
    public GameObject primerosPinches;
    public GameObject primerBarril;
    public GameObject metaTutorial;

    [Header("Texto Instrucciones")]
    public TMP_Text textoInstruccion;

    private int pasoActual = 0;
    private bool esperandoAccion = false;

    void Start()
    {
        // Desactivar todos los paneles al inicio
        OcultarTodosLosPaneles();
        
        // Desactivar objetos inicialmente
        primeraFresa?.SetActive(false);
        primerosPinches?.SetActive(false);
        primerBarril?.SetActive(false);
        metaTutorial?.SetActive(false);

        // Comenzar tutorial
        Invoke("IniciarTutorial", 1f);
    }

    void OcultarTodosLosPaneles()
    {
        panelMovimiento?.SetActive(false);
        panelSalto?.SetActive(false);
        panelFresas?.SetActive(false);
        panelPeligros?.SetActive(false);
        panelBarriles?.SetActive(false);
        panelMeta?.SetActive(false);
    }

    void IniciarTutorial()
    {
        SiguientePaso();
    }

    public void SiguientePaso()
    {
        pasoActual++;
        esperandoAccion = false;
        OcultarTodosLosPaneles();

        switch (pasoActual)
        {
            case 1:
                MostrarMovimiento();
                break;
            case 2:
                MostrarSalto();
                break;
            case 3:
                MostrarFresas();
                break;
            case 4:
                MostrarPeligros();
                break;
            case 5:
                MostrarBarriles();
                break;
            case 6:
                MostrarMeta();
                break;
        }
    }

    void MostrarMovimiento()
    {
        panelMovimiento?.SetActive(true);
        textoInstruccion.text = "Usa A/D o ←/→ para moverte";
        esperandoAccion = true;
        StartCoroutine(EsperarMovimiento());
    }

    void MostrarSalto()
    {
        panelMovimiento?.SetActive(false);
        panelSalto?.SetActive(true);
        textoInstruccion.text = "Presiona ESPACIO para saltar";
        esperandoAccion = true;
    }

    void MostrarFresas()
    {
        panelSalto?.SetActive(false);
        panelFresas?.SetActive(true);
        textoInstruccion.text = "Recolecta las fresas para puntos";
        primeraFresa?.SetActive(true);
    }

    void MostrarPeligros()
    {
        panelFresas?.SetActive(false);
        panelPeligros?.SetActive(true);
        textoInstruccion.text = "¡Cuidado con los pinches! Pierdes vidas";
        primerosPinches?.SetActive(true);
    }

    void MostrarBarriles()
    {
        panelPeligros?.SetActive(false);
        panelBarriles?.SetActive(true);
        textoInstruccion.text = "Salta sobre los barriles para destruirlos";
        primerBarril?.SetActive(true);
    }

    void MostrarMeta()
    {
        panelBarriles?.SetActive(false);
        panelMeta?.SetActive(true);
        textoInstruccion.text = "¡Llega a la meta para completar el nivel!";
        metaTutorial?.SetActive(true);
    }

    void Update()
    {
        if (!esperandoAccion) return;

        switch (pasoActual)
        {
            case 1: // Movimiento
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || 
                    Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
                {
                    esperandoAccion = false;
                    Invoke("SiguientePaso", 1f);
                }
                break;
            
            case 2: // Salto
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    esperandoAccion = false;
                    Invoke("SiguientePaso", 1f);
                }
                break;
        }
    }

    private System.Collections.IEnumerator EsperarMovimiento()
    {
        yield return new WaitUntil(() => 
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || 
            Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow));
        
        esperandoAccion = false;
        Invoke("SiguientePaso", 1f);
    }

    // Métodos públicos para que otros objetos notifiquen progreso
    public void FresaRecolectada()
    {
        if (pasoActual == 3)
        {
            Invoke("SiguientePaso", 1.5f);
        }
    }

    public void BarrilDestruido()
    {
        if (pasoActual == 5)
        {
            Invoke("SiguientePaso", 1.5f);
        }
    }

    public void MetaAlcanzada()
    {
        if (pasoActual == 6)
        {
            textoInstruccion.text = "¡Tutorial completado!";
            // Aquí puedes cargar el nivel 1 o mostrar mensaje final
        }
    }
}