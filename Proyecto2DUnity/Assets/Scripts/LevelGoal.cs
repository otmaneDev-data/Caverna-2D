using UnityEngine;

// Meta del nivel: enciende los cristales del portal y detiene al jugador.
public class LevelGoal : MonoBehaviour
{
    public GameObject victoryDecoration;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController2D player = other.GetComponent<PlayerController2D>();
        if (player == null) return;

        if (NivelActual.Instancia != null && !NivelActual.Instancia.PuedeTerminar())
        {
            NivelActual.Instancia.Avisar("Recoge todos los Power Orbs para terminar");
            return;
        }

        if (victoryDecoration != null) victoryDecoration.SetActive(true);
        player.Finish();
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        Debug.Log("¡Nivel completado!", this);
        if (NivelActual.Instancia != null) NivelActual.Instancia.Terminar();
    }
}
