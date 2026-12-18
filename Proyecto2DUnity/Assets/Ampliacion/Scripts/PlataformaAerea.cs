using UnityEngine;

// El cuerpo cinemático se mueve en el ciclo de física. El jugador recibe su velocidad.
[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlataformaAerea : MonoBehaviour
{
    public float distancia = 2f;
    public float velocidad = 1.5f;
    private Rigidbody2D cuerpo;
    private Vector2 origen;
    private float fase;
    public float VelocidadX { get; private set; }

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        origen = cuerpo.position;
    }

    private void FixedUpdate()
    {
        fase += velocidad * Time.fixedDeltaTime;
        Vector2 destino = origen + Vector2.right * (Mathf.Sin(fase) * distancia);
        VelocidadX = (destino.x - cuerpo.position.x) / Time.fixedDeltaTime;
        cuerpo.MovePosition(destino);
    }
}
