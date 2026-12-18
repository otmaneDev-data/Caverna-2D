using UnityEngine;

// Cada capa sigue una fracción del movimiento horizontal de la cámara.
[DefaultExecutionOrder(100)]
public class FondoParallax : MonoBehaviour
{
    public float factor = 0.25f;
    private Vector3 origen;
    private float camaraInicial;
    private Camera camara;

    private void Start()
    {
        origen = transform.position;
        camara = Camera.main;
        if (camara != null) camaraInicial = camara.transform.position.x;
    }

    private void LateUpdate()
    {
        if (camara == null) return;
        Vector3 posicion = origen;
        posicion.x += (camara.transform.position.x - camaraInicial) * factor;
        transform.position = posicion;
    }

    public static void Preparar(Sprite intermedio)
    {
        foreach (SpriteRenderer dibujo in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
        {
            if (dibujo.gameObject.name != "background") continue;
            dibujo.gameObject.AddComponent<FondoParallax>().factor = 0.25f;
        }
        if (intermedio == null) return;
        for (int i = 0; i < 8; i++)
        {
            GameObject capa = new GameObject("Fondo intermedio " + (i + 1));
            capa.transform.position = new Vector3(-16f + i * 34f, 3f, 0f);
            capa.transform.localScale = new Vector3(2f, 2f, 1f);
            SpriteRenderer dibujo = capa.AddComponent<SpriteRenderer>();
            dibujo.sprite = intermedio;
            dibujo.sortingOrder = -12;
            dibujo.color = new Color(0.8f, 0.65f, 0.9f, 0.45f);
            capa.AddComponent<FondoParallax>().factor = 0.1f;
        }
    }
}
