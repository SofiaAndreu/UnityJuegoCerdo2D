using UnityEngine;

//Script de Player simplificado para cutscenes
public class CutscenePlayer : MonoBehaviour
{
    // Configuración de movimiento
    public float autoMoveSpeed = 2f; // Velocidad de caminata automática
    private Rigidbody2D rb2D;
    private Animator animator;

    // Configuración de salto
    public float jumpForce = 4f;
    private bool isGrounded;
    public Transform groundCheck;
    public float groundRadius = 0.1f;
    public LayerMask groundLayer;

    // Dirección de movimiento
    private float moveDirection = 0f; // -1 = izquierda, 1 = derecha, 0 = detenido

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Movimiento automático (sin input)
        rb2D.linearVelocity = new Vector2(moveDirection * autoMoveSpeed, rb2D.linearVelocity.y);

        // Actualizar animaciones
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(moveDirection));
            animator.SetFloat("VerticalVelocity", rb2D.linearVelocity.y);
            animator.SetBool("IsGrounded", isGrounded);
        }

        // Voltear sprite según dirección
        if (moveDirection != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveDirection), 1, 1);
        }
    }

    private void FixedUpdate()
    {
        // Chequeo de suelo (igual que en Player)
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }

    // === MÉTODOS PÚBLICOS PARA CONTROL EXTERNO ===

    public void StartWalkingRight()
    {
        moveDirection = 1f;
    }

    public void StartWalkingLeft()
    {
        moveDirection = -1f;
    }

    public void StopWalking()
    {
        moveDirection = 0f;
    }

    public void Jump()
    {
        if (isGrounded && rb2D != null)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, jumpForce);
        }
    }

    public void SetSpeed(float newSpeed)
    {
        autoMoveSpeed = newSpeed;
    }
}