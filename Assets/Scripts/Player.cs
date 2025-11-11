using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

//SCRIPT Player - Controla todo el comportamiento del personaje jugador
public class Player : MonoBehaviour
{
    // -- Config. MOVIMIENTO --
    public float speed = 5; //Velocidad
    private Rigidbody2D rb2D; //Referencia al componente 2D de física
    private float move; //Input horizontal

    // -- Config. SALTO y DETECCIÓN DE SUELO --
    public float jumpForce = 4;
    private bool isGrounded; //tocando el suelo?
    public Transform groundCheck; //punto invisible suelo
    public float groundRadius = 0.1f; //radio detección suelo
    public LayerMask groundLayer; //capas de suelo

    // -- ANIMACIONES --
    private Animator animator;
    
    // -- CONTADOR -- 
    private int raspberrys; //Contador de Fresas
    public TMP_Text TextBerry; //Texto contador

    // -- Ref. a HEALTHMANAGER -- 
    private HealthManager healthManager;

    // -- DAÑO --
    private bool isInvulnerable = false; //Evitar daño continuo
    public float invulnerabilityTime = 1f; //Tiempo invulnerable

    // ------------------------------------------------------------------------
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        //busca healthManager en scene
        healthManager = FindFirstObjectByType<HealthManager>();
    }
    // ------------------------------------------------------------------------
    
    //INPUT Y MOVIMIENTO
    void Update()
    {
        //Sistema de movimiento horizontal
        move = Input.GetAxisRaw("Horizontal"); //input horizontal (A/D o <-/->)
        rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);

        //Gira sprite según dirección de movimiento
        if (move != 0)
            transform.localScale = new Vector3(Mathf.Sign(move), 1, 1);

        //Salto - si "Espacio" + está en el suelo (isGrounded)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }

        //Control animaciones 
        animator.SetFloat("Speed", Mathf.Abs(move)); //velocidad
        animator.SetFloat("VerticalVelocity", rb2D.linearVelocity.y); //caida/salto
        animator.SetBool("IsGrounded", isGrounded); //está en el suelo(?)
    }
    // ------------------------------------------------------------------------

    //DETECCIÓN DE SUELO
    private void FixedUpdate()
    {
        //Circulo invisible en los pies para detectar el suelo
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }
    // ------------------------------------------------------------------------

    //COLISIONES
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //RECOLECTOR FRESAS
        if (collision.transform.CompareTag("Raspberry")) //colisión con elemento con TAG "Raspberry"
        {
            Destroy(collision.gameObject); //se "destruye" (desaparece) la fresa
            raspberrys++; //suma en el contador
            TextBerry.text = raspberrys.ToString(); //Actualiza interfaz 
        }

        //SISTEMA DE PINCHOS-VIDA
        if (collision.transform.CompareTag("Spikes") && !isInvulnerable) //Si Player toca los "Spikes" + no es invulnerable
        {
            RestarVida(); //Quita 1 corazón/vida
        }

        //CAIDA AL VACIO (DeathZone) -> SE REINICIA
        if (collision.transform.CompareTag("DeathZone")) //Al caer de plataforma, colisiona con elemento con TAG "DeathZone"
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); //Reinicio de escena actual
        }

        //ANIMACIÓN SALTO-BARRIL
        if (collision.transform.CompareTag("Barrel")) //Al hacer colision con elemento con TAG "Barrel"
        {
            Vector2 jumpImpulse = new Vector2(1f, 4.5f); //(x,y) movimiento -> (delante=1, arriba=4,5)
            rb2D.linearVelocity = Vector2.zero; //detiene movimiento, evitar que velocidades previas interfieran
            rb2D.AddForce(jumpImpulse, ForceMode2D.Impulse); //aplicación de fuerza para impulsar

            //Desactivar colisiones de barril para no rebotar multiples veces con el mismo barril
            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();
            //itera dobre cada Collider de Barril para desactivar
            foreach (BoxCollider2D col in colliders)
            {
                col.enabled = false;
            }
            collision.GetComponent<Animator>().enabled = true;  //Animación de explosión
            Destroy(collision.gameObject, 0.9f); //eliminación de barril
        }
    }
    // ------------------------------------------------------------------------

    //FUNCION DAÑO/QUITAR VIDA
    private void RestarVida()
    {
        if (healthManager != null)
        {
            healthManager.health--; //Accede a variable de vidas de HealthManager.cs y resta 1 

            //Verificar si vidas = 0
            if (healthManager.health <= 0)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); //Vidas < 0 = reinicia escena actual
            }
            else 
            {
                StartCoroutine(InvulnerabilityCoroutine()); //Vidas > 0 = invulnerabilidad temporal
            } 
        }
        else //Si no se encuentra HealthManager.cs -> Reinicia escena
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    // ------------------------------------------------------------------------

    //INVULNERABILIDAD TEMPORAL
    private System.Collections.IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true; //marca PLAYER como Invulnerable
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();  //Hacer que el PLAYER parpadee

        if (spriteRenderer != null)
        {
            float elapsedTime = 0f; //Tiempo transcurrido de invulnerabilidad
            while (elapsedTime < invulnerabilityTime) //Mientras no pase el tiempo total de invulnerabilidad
            {
                spriteRenderer.enabled = !spriteRenderer.enabled; //parpadeo 
                yield return new WaitForSeconds(0.1f); //espera 0.1 s.
                elapsedTime += 0.1f; //suma 0.1 s. a "elapsedTime"
            }
            spriteRenderer.enabled = true; //Sprite visible al finalizar invulnerabilidad
        }
        else
        {
            yield return new WaitForSeconds(invulnerabilityTime); 
        }
        isInvulnerable = false; //Desactivación de invulnerabilidad
    }
}