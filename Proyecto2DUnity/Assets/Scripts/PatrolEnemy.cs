using UnityEngine;

// Patrulla con pausas. Da la vuelta si llega al límite, a un borde o a una pared.
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PatrolEnemy : MonoBehaviour
{
    public float patrolDistance = 3f;
    public float moveSpeed = 1.6f;
    public float pauseAtEnd = 0.8f;
    public LayerMask groundMask;
    [Header("Persecución")]
    public bool persigueJugador;
    public float distanciaDeteccion = 4f;
    public float velocidadPersecucion = 2.3f;

    private Rigidbody2D body;
    private BoxCollider2D box;
    private SpriteRenderer spriteRenderer;
    private float startX;
    private float pauseTimer;
    private int direction = 1;
    private Transform objetivo;
    public bool EnPausa => pauseTimer > 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startX = transform.position.x;
    }

    private void Start()
    {
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador != null) objetivo = jugador.transform;
    }

    private void FixedUpdate()
    {
        if (IntentarPerseguir()) return;
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.fixedDeltaTime;
            return;
        }

        float halfWidth = box.bounds.extents.x;
        float halfHeight = box.bounds.extents.y;
        Vector2 center = box.bounds.center;
        Vector2 front = center + Vector2.right * direction * (halfWidth + 0.1f);

        // Un rayo hacia abajo detecta el borde y otro hacia delante detecta la pared.
        bool hasFloor = Physics2D.Raycast(front, Vector2.down, halfHeight + 0.3f, groundMask).collider != null;
        bool hasWall = Physics2D.Raycast(center, Vector2.right * direction, halfWidth + 0.1f, groundMask).collider != null;
        bool atLimit = (body.position.x - startX) * direction >= patrolDistance;

        if (!hasFloor || hasWall || atLimit)
        {
            direction *= -1;
            spriteRenderer.flipX = direction < 0;
            pauseTimer = pauseAtEnd;
            return;
        }

        body.MovePosition(body.position + Vector2.right * direction * moveSpeed * Time.fixedDeltaTime);
    }

    private bool IntentarPerseguir()
    {
        if (!persigueJugador || objetivo == null) return false;
        Vector2 centro = box.bounds.center;
        Vector2 diferencia = (Vector2)objetivo.position - centro;
        if (Mathf.Abs(diferencia.x) > distanciaDeteccion || Mathf.Abs(diferencia.y) > 1.6f) return false;
        if (Mathf.Abs(diferencia.x) < 0.2f) return true;
        int sentido = diferencia.x > 0f ? 1 : -1;
        Vector2 frente = centro + Vector2.right * sentido * (box.bounds.extents.x + 0.1f);
        bool suelo = Physics2D.Raycast(frente, Vector2.down, box.bounds.extents.y + 0.3f, groundMask).collider != null;
        bool pared = Physics2D.Raycast(centro, Vector2.right * sentido, Mathf.Abs(diferencia.x), groundMask).collider != null;
        if (!suelo || pared) return false;
        direction = sentido;
        spriteRenderer.flipX = direction < 0;
        pauseTimer = 0f;
        body.MovePosition(body.position + Vector2.right * direction * velocidadPersecucion * Time.fixedDeltaTime);
        return true;
    }
}
