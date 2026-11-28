using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jugador : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private bool isTopDown = false;

    [Header("Configuración de Salto")]
    [SerializeField] private float fuerzaSalto = 12f; 
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    
    // ✅ NUEVO: Variables para evitar el salto infinito (volar)
    [SerializeField] private float tiempoEntreSaltos = 0.3f; 
    private float ultimoSaltoTiempo; 

    public bool canMove = true;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 moveInput;
    private bool facingRight = true;
    private bool isGrounded;
    private float tiempoUltimoPaso = 0f;
    private float intervaloPasos = 0.4f; // cada 0.4 segundos

 // cada 0.4 segundos

    private void Awake()
    {
        // ⚠️ CORRECCIÓN CRÍTICA: Obtener los componentes PRIMERO para evitar errores nulos
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // ✅ Posicionar a Nova ANTES de que la física actúe
        Vector3 posicionSpawn = SpawnManager.ObtenerPosicionSpawn();
        
        if (posicionSpawn != Vector3.zero)
        {
            transform.position = posicionSpawn;
            Debug.Log($"📍 Nova posicionada en: {posicionSpawn}");
        }
        
        // Desactivar gravedad temporalmente para evitar caída al spawnear
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Start()
    {
        // ✅ Reactivar gravedad después de posicionar
        if (rb != null)
        {
            rb.gravityScale = 1f; // o el valor que uses normalmente
        }
        
        // Verificar si hay una posición de spawn guardada por transición de escena
        if (PlayerPrefs.HasKey("SpawnX"))
        {
            float x = PlayerPrefs.GetFloat("SpawnX");
            float y = PlayerPrefs.GetFloat("SpawnY");
            transform.position = new Vector3(x, y, transform.position.z);
            Debug.Log($"📍 Spawn en posición guardada por transición: ({x}, {y})");
            
            // Limpiar para la próxima vez
            PlayerPrefs.DeleteKey("SpawnX");
            PlayerPrefs.DeleteKey("SpawnY");
        }
    }

    private void Update()
    {
        if (!canMove)
        {
            if (animator != null) animator.SetFloat("Speed", 0f);
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = isTopDown ? Input.GetAxisRaw("Vertical") : 0f;
        moveInput = new Vector2(horizontal, vertical).normalized;

        if (horizontal > 0 && !facingRight) Flip();
        else if (horizontal < 0 && facingRight) Flip();

        float currentSpeed = moveInput.sqrMagnitude;
        if (animator != null)
        {
            animator.SetFloat("Speed", currentSpeed);
        }

        // ✅ LÓGICA DE SALTO MEJORADA (Con cooldown para evitar volar)
        if (!isTopDown && isGrounded && Input.GetKeyDown(KeyCode.Space) && Time.time >= ultimoSaltoTiempo + tiempoEntreSaltos)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            ultimoSaltoTiempo = Time.time; // ✅ Registramos el tiempo exacto del salto

             if (ControladorSFX.Instance != null)
            {
                ControladorSFX.Instance.ReproducirSaltoNova();
            }

            if (animator != null)
            {
                animator.SetBool("IsJumping", true);
            }
            Debug.Log("🦘 Salto realizado");
        }

        if (isGrounded && animator != null)
        {
            animator.SetBool("IsJumping", false);
        }

        // ✅ AGREGAR al final de Update():
        // Dentro de Update(), al final:
        bool seEstaMoviendo = Mathf.Abs(rb.linearVelocity.x) > 0.1f && isGrounded;

        // 2. Si se mueve Y pasó el tiempo de espera
        if (seEstaMoviendo && Time.time >= tiempoUltimoPaso + intervaloPasos)
        {
            if (ControladorSFX.Instance != null)
            {
                ControladorSFX.Instance.ReproducirPasoNova();
            }
            
            // 3. Reiniciar el temporizador
            tiempoUltimoPaso = Time.time;
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return;

        // Verificación de suelo en FixedUpdate (más estable para físicas)
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isTopDown)
        {
            rb.linearVelocity = moveInput * moveSpeed;
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}