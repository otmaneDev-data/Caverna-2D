using UnityEngine;

// La puerta bloquea el paso hasta alcanzar el mínimo indicado en el Inspector.
[RequireComponent(typeof(BoxCollider2D))]
public class PuertaOrbes : MonoBehaviour
{
    [Min(1)] public int orbesNecesarios = 3;
    private BoxCollider2D colision;
    private SpriteRenderer dibujo;
    private bool abierta;

    private void Awake()
    {
        colision = GetComponent<BoxCollider2D>();
        dibujo = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (abierta || NivelActual.Instancia == null) return;
        if (NivelActual.Instancia.Recogidos >= orbesNecesarios)
        {
            abierta = true;
            colision.enabled = false;
            if (dibujo != null) dibujo.enabled = false;
            NivelActual.Instancia.Avisar("Puerta de energía abierta");
        }
    }

    private void OnCollisionEnter2D(Collision2D choque)
    {
        if (choque.collider.GetComponent<PlayerController2D>() && NivelActual.Instancia != null)
            NivelActual.Instancia.Avisar("Necesitas " + orbesNecesarios + " Power Orbs para abrir");
    }
}
