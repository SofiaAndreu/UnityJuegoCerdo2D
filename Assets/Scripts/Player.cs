using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class Player : MonoBehaviour
{
    //config. movimiento
    public float speed = 5;
    private Rigidbody2D rb2D;
    private float move;
    //config. salto
    public float jumpForce = 4;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRadius = 0.1f;
    public LayerMask groundLayer;
    //Animaciones personaje 
    private Animator animator;
    //Contador de Fresas
    private int raspberrys;
    public TMP_Text TextBerry;

    //Ref. a HealthManager
    private HealthManager healthManager;
    //Evitar daño continuo - margen
    private bool isInvulnerable = false;
    public float invulnerabilityTime = 1f;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        //busca healthManager en scene
        healthManager = FindFirstObjectByType<HealthManager>();

    }
    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");
        rb2D.linearVelocity = new Vector2(move * speed, rb2D.linearVelocity.y);

        if (move != 0)
            transform.localScale = new Vector3(Mathf.Sign(move), 1, 1);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }
        animator.SetFloat("Speed", Mathf.Abs(move));
        animator.SetFloat("VerticalVelocity", rb2D.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //RECOLECTOR FRESAS
        if (collision.transform.CompareTag("Raspberry"))
        {
            Destroy(collision.gameObject);
            raspberrys++;
            TextBerry.text = raspberrys.ToString();
        }

        //Si Player toca los Spikes quita hearts
        if (collision.transform.CompareTag("Spikes") && !isInvulnerable)
        {
            RestarVida();
        }

        //Si cae al vacio (DeathZone) -> SE REINICIA
        if (collision.transform.CompareTag("DeathZone"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        //animacion salto-barril
        if (collision.transform.CompareTag("Barrel"))
        {
            Vector2 jumpImpulse = new Vector2(1f, 4.5f); //(x,y) movimiento -> (delante, arriba)
            rb2D.linearVelocity = Vector2.zero;
            rb2D.AddForce(jumpImpulse, ForceMode2D.Impulse);

            BoxCollider2D[] colliders = collision.gameObject.GetComponents<BoxCollider2D>();

            foreach (BoxCollider2D col in colliders)
            {
                col.enabled = false;
            }

            collision.GetComponent<Animator>().enabled = true;
            Destroy(collision.gameObject, 0.9f);

        }
    }

    //FUNCION DAÑO/QUITAR VIDA
    private void RestarVida()
    {
        if (healthManager != null)
        {
            healthManager.health--;

            //Verificar si vidas = 0
            if (healthManager.health <= 0)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else //invulnerabilidad temporal
            {
                StartCoroutine(InvulnerabilityCoroutine());
            } //
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    //INVULNERABILIDAD TEMPORAL
    private System.Collections.IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;

        //Hacer que el PLAYER parpadee
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            float elapsedTime = 0f;

            while (elapsedTime < invulnerabilityTime)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
                yield return new WaitForSeconds(0.1f);
                elapsedTime += 0.1f;
            }
            spriteRenderer.enabled = true;
        }
        else
        {
            yield return new WaitForSeconds(invulnerabilityTime);
        }
        isInvulnerable = false;
    }
}