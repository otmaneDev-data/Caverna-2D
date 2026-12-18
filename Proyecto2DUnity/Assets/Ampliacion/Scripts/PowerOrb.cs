using UnityEngine;

// El objeto se mueve suavemente y avisa al nivel cuando lo recoge el jugador.
[RequireComponent(typeof(BoxCollider2D))]
public class PowerOrb : MonoBehaviour
{
    [Min(1)] public int nivelMinimo = 1;
    [Range(1, 3)] public int nivelMaximo = 3;
    public float amplitud = 0.16f;
    public float velocidad = 2.5f;
    private Vector3 origen;
    private Rigidbody2D cuerpo;
    private bool recogido;

    public bool DisponibleEn(int nivel) => nivel >= nivelMinimo && nivel <= nivelMaximo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        origen = transform.position;
    }

    private void Start()
    {
        if (!DisponibleEn(Progreso.NivelActual))
        {
            gameObject.SetActive(false);
            return;
        }
    }

    private void FixedUpdate()
    {
        Vector2 destino = origen + Vector3.up * (Mathf.Sin(Time.fixedTime * velocidad + origen.x) * amplitud);
        if (cuerpo != null) cuerpo.MovePosition(destino);
        else transform.position = destino;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (recogido || !otro.GetComponent<PlayerController2D>()) return;
        if (NivelActual.Instancia == null) return;
        recogido = true;
        MusicaFondo.Sonido("Orbe");
        ParticulasOrbe.Crear(transform.position);
        NivelActual.Instancia.RecogerOrbe();
        gameObject.SetActive(false);
    }
}
