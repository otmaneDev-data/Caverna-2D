using UnityEngine;

// Cada lista se puede sustituir en el Inspector por otros sprites del mismo tamaño.
[RequireComponent(typeof(SpriteRenderer))]
public class AnimacionEstados2D : MonoBehaviour
{
    public bool esEnemigo;
    public Sprite[] quieto;
    public Sprite[] movimiento;
    public Sprite[] subida;
    public Sprite[] caida;
    public Sprite[] golpe;
    [Min(1f)] public float fotogramasPorSegundo = 10f;
    private SpriteRenderer dibujo;
    private Rigidbody2D cuerpo;
    private PlayerController2D jugador;
    private PatrolEnemy enemigo;
    private Sprite[] estado;
    private float reloj;
    private float golpeHasta;
    private Color colorOriginal;

    private void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        cuerpo = GetComponent<Rigidbody2D>();
        jugador = GetComponent<PlayerController2D>();
        enemigo = GetComponent<PatrolEnemy>();
        colorOriginal = dibujo.color;
    }

    public void Golpear(float duracion = 0.35f)
    {
        golpeHasta = Time.time + duracion;
    }

    private void Update()
    {
        Sprite[] siguiente;
        if (Time.time < golpeHasta) siguiente = golpe;
        else if (esEnemigo) siguiente = enemigo != null && !enemigo.EnPausa ? movimiento : quieto;
        else if (jugador != null && !jugador.EnSuelo)
            siguiente = cuerpo != null && cuerpo.linearVelocity.y > 0.1f ? subida : caida;
        else siguiente = cuerpo != null && Mathf.Abs(cuerpo.linearVelocity.x) > 0.1f ? movimiento : quieto;

        if (siguiente == null || siguiente.Length == 0) siguiente = quieto;
        if (siguiente == null || siguiente.Length == 0) return;
        if (estado != siguiente)
        {
            estado = siguiente;
            reloj = 0f;
        }
        reloj += Time.deltaTime * fotogramasPorSegundo;
        dibujo.sprite = estado[Mathf.FloorToInt(reloj) % estado.Length];
        if (esEnemigo)
            dibujo.color = Time.time < golpeHasta ? Color.Lerp(colorOriginal, new Color(1f, 0.2f, 0.3f), 0.45f) : colorOriginal;
    }
}
