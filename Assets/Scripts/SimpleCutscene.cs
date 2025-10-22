using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;


//Script para crear cinematicas rapidas sin Timeline.
public class SimpleCutscene : MonoBehaviour
{

    public string proximaEscena = "Level2";
    public float duracionTotal = 20f;

    //OBJETOS ESCENA
    public CutscenePlayer player;
    public TMP_Text textoNarrativo;
    public CanvasGroup interactividadTexto;
    public FadeManager fadeManager;

    //PLAYER Config. 
    public float velocidadPlayer = 2f;
    public bool caminaHaciaDelante = true;

    //TEXTOS
    public string[] textoStory;
    public float[] textoTimings;
    public float[] saltoTimings;

    //Config. VISUAL
    public float fadeSpeed = 1f;
    public float textFadeSpeed = 2f;
    public float textDisplayDuration = 3f;

    private float timer = 0f;
    private int currentTextIndex = 0;
    private int currentJumpIndex = 0;
    private bool[] textShown;
    private bool[] jumpExecuted;
    private bool isEnding = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textShown = new bool[textoStory.Length];
        jumpExecuted = new bool[saltoTimings.Length];

        // Configurar estado inicial
        if (textoNarrativo != null)
        {
            textoNarrativo.text = "";
        }

        if (interactividadTexto != null)
        {
            interactividadTexto.alpha = 0f;
        }

        if (fadeManager != null)
        {
            fadeManager.SetAlpha(1f); // Empieza en negro
            StartCoroutine(PlayCutscene());
        }

         // Configurar player
        if (player != null)
        {
            player.autoMoveSpeed = velocidadPlayer;
            
            if (caminaHaciaDelante)
            {
                player.StartWalkingRight();
            }
            else
            {
                player.StartWalkingLeft();
            }
        }

        // Iniciar la cinemática
        StartCoroutine(PlayCutscene());

    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        // Mostrar textos en sus momentos correspondientes
        for (int i = 0; i < textoStory.Length && i < textoTimings.Length; i++)
        {
            if (!textShown[i] && timer >= textoTimings[i])
            {
                textShown[i] = true;
                StartCoroutine(ShowText(textoStory[i]));
            }
        }

        // Ejecutar saltos en sus momentos correspondientes
        for (int i = 0; i < saltoTimings.Length; i++)
        {
            if (!jumpExecuted[i] && timer >= saltoTimings[i])
            {
                jumpExecuted[i] = true;
                if (player != null)
                {
                    player.Jump();
                }
            }
        }

        // Permitir saltar la cinemática
        if (Input.anyKeyDown && timer > 1f && !isEnding)
        {
            StopAllCoroutines();
            StartCoroutine(EndCutscene());
        }
    }

    IEnumerator PlayCutscene()
    {
        // Fade in inicial = desvanecer el negro
        if (fadeManager != null)
        {
            fadeManager.FadeOut(); // De negro a transparente
            yield return new WaitForSeconds(fadeManager.fadeDuration);
        }
        
        // Esperar a que termine la duración total
        yield return new WaitForSeconds(duracionTotal);

        // Terminar cinemática
        yield return StartCoroutine(EndCutscene());
    }

    IEnumerator ShowText(string text)
    {
        if (textoNarrativo == null || interactividadTexto == null) yield break;

        // Fade in del texto
        textoNarrativo.text = text;
        
        while (interactividadTexto.alpha < 1f)
        {
            interactividadTexto.alpha += Time.deltaTime * textFadeSpeed;
            yield return null;
        }
        interactividadTexto.alpha = 1f;

        // Mantener visible
        yield return new WaitForSeconds(textDisplayDuration);

        // Fade out del texto
        while (interactividadTexto.alpha > 0f)
        {
            interactividadTexto.alpha -= Time.deltaTime * textFadeSpeed;
            yield return null;
        }
        interactividadTexto.alpha = 0f;
        textoNarrativo.text = "";
    }

    IEnumerator EndCutscene()
    {
        if (isEnding) yield break;
        isEnding = true;

        // Detener el player
        if (player != null)
        {
            player.StopWalking();
        }

        // Fade to black
        if (fadeManager != null)
        {
            fadeManager.FadeIn(); // A negro
            yield return new WaitForSeconds(fadeManager.fadeDuration);
        }

        // Cargar siguiente escena
        SceneManager.LoadScene(proximaEscena);
    }

    // Métodos públicos para llamar desde eventos o botones

    public void SkipCutscene()
    {
        if (!isEnding)
        {
            StopAllCoroutines();
            StartCoroutine(EndCutscene());
        }
    }

    public void MakePlayerJump()
    {
        if (player != null)
        {
            player.Jump();
        }
    }

    public void ChangePlayerSpeed(float newSpeed)
    {
        velocidadPlayer = newSpeed;
        if (player != null)
        {
            player.SetSpeed(newSpeed);
        }
    }

    public void StopPlayer()
    {
        if (player != null)
        {
            player.StopWalking();
        }
    }

    public void ResumePlayer()
    {
        if (player != null)
        {
            player.SetSpeed(velocidadPlayer);
            if (caminaHaciaDelante)
            {
                player.StartWalkingRight();
            }
            else
            {
                player.StartWalkingLeft();
            }
        }
    }
}
