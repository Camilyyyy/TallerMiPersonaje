using UnityEngine;

public class playerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float crouchScaleY = 0.5f; 
    private Rigidbody2D rb;
    private Animator anim;
    private bool facingRight = true;
    private bool isCrouching = false;
    private bool isJumping = false;
    private Vector3 originalScale;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        originalScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        rb.freezeRotation = true;
    }
    
    void Update()
    {
        // Movimiento horizontal (A/D o Flechas)
        float moveInput = Input.GetAxisRaw("Horizontal");
        
        // Salto con espacio
        if (Input.GetKeyDown(KeyCode.Space) && !isCrouching) 
        {
            isJumping = true;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
        
        // Agacharse (S o Flecha abajo)
        bool crouchInput = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        
        if (crouchInput)
        {
            if (!isCrouching)
            {
                isCrouching = true;
                transform.localScale = new Vector3(transform.localScale.x, originalScale.y * crouchScaleY, originalScale.z);
            }
        }
        else if (isCrouching)
        {
            isCrouching = false;
            transform.localScale = new Vector3(transform.localScale.x, originalScale.y, originalScale.z);
        }
        
        // Aplicar movimiento
        if (!isCrouching)
        {
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
        
        // Animaciones
        anim.SetBool("IsWalking", moveInput != 0 && !isCrouching);
        anim.SetBool("IsJumping", isJumping);
        
        // Flip del personaje
        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Cuando toca cualquier cosa, resetea el salto
        isJumping = false;
    }
    
    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}