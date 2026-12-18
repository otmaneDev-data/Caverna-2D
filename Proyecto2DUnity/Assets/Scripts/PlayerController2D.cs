using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Controles")]
    public InputActionAsset inputActions;
    public Transform groundCheck;
    public LayerMask groundMask;

    [Header("Movimiento")]
    public float moveSpeed = 6f;
    public float jumpImpulse = 12f;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.12f);
    public float fallLimit = -7f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.12f;
    [Range(0.1f, 1f)] public float jumpCutMultiplier = 0.5f;
    public CameraFollow2D cameraFollow;

    private Rigidbody2D body;
    private BoxCollider2D box;
    private SpriteRenderer spriteRenderer;
    private InputActionMap playerMap;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction interactAction;
    private float moveX;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool jumpPending;
    private bool jumpReleased;
    private bool jumpedByPlayer;
    private bool canMove = true;
    private float lastRespawnTime = -10f;
    private Vector2 checkpointPosition;
    private SwitchDoor nearbySwitch;
    private PlataformaAerea plataforma;
    public bool EnSuelo => IsGrounded();

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        checkpointPosition = transform.position;
    }

    private void Start()
    {
        if (inputActions == null)
        {
            Debug.LogError("Asigna ControlesJugador al jugador.", this);
            enabled = false;
            return;
        }

        playerMap = inputActions.FindActionMap("Jugador");
        if (playerMap == null)
        {
            Debug.LogError("No se encontró el mapa de acciones Jugador.", this);
            enabled = false;
            return;
        }

        moveAction = playerMap.FindAction("Mover");
        jumpAction = playerMap.FindAction("Saltar");
        interactAction = playerMap.FindAction("Interactuar");
        playerMap.Enable();

        if (cameraFollow == null && Camera.main != null)
            cameraFollow = Camera.main.GetComponent<CameraFollow2D>();
    }

    private void OnDisable()
    {
        if (playerMap != null) playerMap.Disable();
        moveX = 0f;
        jumpPending = false;
    }

    private void Update()
    {
        if (!canMove) return;

        if (moveAction != null) moveX = moveAction.ReadValue<Vector2>().x;
        if (spriteRenderer != null && Mathf.Abs(moveX) > 0.01f)
            spriteRenderer.flipX = moveX < 0f;

        bool grounded = IsGrounded();
        if (grounded && body.linearVelocity.y <= 0.1f) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.deltaTime;

        if (jumpAction != null)
        {
            if (jumpAction.WasPressedThisFrame()) jumpBufferTimer = jumpBufferTime;
            else jumpBufferTimer -= Time.deltaTime;

            if (jumpAction.WasReleasedThisFrame()) jumpReleased = true;
        }

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            jumpPending = true;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if (interactAction != null && interactAction.WasPressedThisFrame() && nearbySwitch != null)
            nearbySwitch.Activate();

        if (transform.position.y < fallLimit) Respawn();
    }

    private void FixedUpdate()
    {
        float arrastre = canMove && plataforma != null && IsGrounded() ? plataforma.VelocidadX : 0f;
        body.linearVelocity = new Vector2(canMove ? moveX * moveSpeed + arrastre : 0f, body.linearVelocity.y);

        if (jumpPending)
        {
            plataforma = null;
            MusicaFondo.Sonido("Salto");
            body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
            body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            jumpPending = false;
            jumpReleased = false;
            jumpedByPlayer = true;
        }
        else if (jumpReleased)
        {
            if (jumpedByPlayer && body.linearVelocity.y > 0f)
                body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * jumpCutMultiplier);
            jumpReleased = false;
        }
    }

    private bool IsGrounded()
    {
        if (groundCheck == null || body.linearVelocity.y > 0.05f) return false;
        return Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundMask) != null;
    }

    private void OnCollisionStay2D(Collision2D choque)
    {
        PlataformaAerea movil = choque.collider.GetComponent<PlataformaAerea>();
        if (movil == null) return;
        for (int i = 0; i < choque.contactCount; i++)
            if (choque.GetContact(i).normal.y > 0.5f) plataforma = movil;
    }

    private void OnCollisionExit2D(Collision2D choque)
    {
        if (choque.collider.GetComponent<PlataformaAerea>() == plataforma) plataforma = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        SwitchDoor switchDoor = other.GetComponent<SwitchDoor>();
        if (switchDoor != null) nearbySwitch = switchDoor;

        CheckpointFlag checkpoint = other.GetComponent<CheckpointFlag>();
        if (checkpoint != null) checkpoint.Activate(this);

        PatrolEnemy enemy = other.GetComponent<PatrolEnemy>();
        if (enemy != null)
        {
            bool falling = body.linearVelocity.y < -0.1f;
            bool aboveEnemy = box.bounds.min.y > other.bounds.center.y;
            if (falling && aboveEnemy)
            {
                GetComponent<AnimacionEstados2D>()?.Golpear();
                MusicaFondo.Sonido("Enemigo");
                enemy.gameObject.SetActive(false);
                Bounce(8f);
            }
            else
            {
                enemy.GetComponent<AnimacionEstados2D>()?.Golpear();
                Respawn();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        SwitchDoor switchDoor = other.GetComponent<SwitchDoor>();
        if (switchDoor != null && nearbySwitch == switchDoor) nearbySwitch = null;
    }

    public void SetCheckpoint(Vector2 newPosition)
    {
        checkpointPosition = newPosition;
    }

    public void Respawn()
    {
        if (Time.time - lastRespawnTime < 0.25f) return;
        lastRespawnTime = Time.time;
        plataforma = null;
        if (NivelActual.Instancia != null && !NivelActual.Instancia.RegistrarCaida())
        {
            Finish();
            body.linearVelocity = Vector2.zero;
            body.constraints = RigidbodyConstraints2D.FreezeAll;
            return;
        }
        if (NivelActual.Instancia == null) MusicaFondo.Sonido("Dano");
        jumpPending = false;
        jumpBufferTimer = 0f;
        jumpedByPlayer = false;
        body.linearVelocity = Vector2.zero;
        body.position = checkpointPosition;
        transform.position = checkpointPosition;
        if (cameraFollow != null) cameraFollow.Shake(0.2f, 0.12f);
    }

    public void Bounce(float impulse)
    {
        MusicaFondo.Sonido("Rebote");
        jumpedByPlayer = false;
        body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
        body.AddForce(Vector2.up * impulse, ForceMode2D.Impulse);
    }

    public void Finish()
    {
        canMove = false;
        moveX = 0f;
        jumpPending = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }
    }
}
