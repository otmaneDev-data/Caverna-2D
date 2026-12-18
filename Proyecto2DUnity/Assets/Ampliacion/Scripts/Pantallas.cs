using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// La misma estructura de interfaz sirve para el menú, el selector y los resultados.
public class Pantallas : MonoBehaviour
{
    public enum Pantalla { Menu, Niveles, Resultados }
    public Pantalla pantalla;
    public Sprite fondo;
    public Sprite iconoOrbe;
    private Transform raiz;
    private Button musica;

    private void Start()
    {
        if (Camera.main == null)
        {
            GameObject camara = new GameObject("Cámara de interfaz");
            camara.tag = "MainCamera";
            camara.AddComponent<Camera>().backgroundColor = Interfaz2D.Fondo;
            camara.AddComponent<AudioListener>();
        }
        Canvas canvas = Interfaz2D.CrearCanvas("Interfaz de pantalla");
        raiz = canvas.transform;
        Interfaz2D.Decoracion(raiz, fondo);
        if (pantalla == Pantalla.Menu) MostrarMenu();
        else if (pantalla == Pantalla.Niveles) MostrarNiveles();
        else MostrarResultados();
    }

    private void Titulo(string titulo, string subtitulo)
    {
        Interfaz2D.Texto(raiz, titulo, new Vector2(0, 340), new Vector2(1300, 76), 54, Color.white);
        Interfaz2D.Texto(raiz, subtitulo, new Vector2(0, 280), new Vector2(1200, 48), 25, Interfaz2D.Cian);
        if (iconoOrbe != null)
        {
            Image izquierda = Interfaz2D.Panel(raiz, new Vector2(-540, 340), new Vector2(48, 48), Color.white);
            Image derecha = Interfaz2D.Panel(raiz, new Vector2(540, 340), new Vector2(48, 48), Color.white);
            izquierda.sprite = derecha.sprite = iconoOrbe;
        }
    }

    private void MostrarMenu()
    {
        Titulo("VIDEOJUEGO 2D", "ENTREGA FINAL  /  2.º DAM");
        Interfaz2D.Panel(raiz, new Vector2(0, 0), new Vector2(650, 470), Interfaz2D.FondoPanel);
        Interfaz2D.Texto(raiz, "Explora la cueva y reúne todos los Power Orbs", new Vector2(0, 165), new Vector2(600, 60), 28, Color.white);
        Interfaz2D.Boton(raiz, "JUGAR", new Vector2(0, 85), new Vector2(420, 60), () => Progreso.Jugar(1));
        Interfaz2D.Boton(raiz, "SELECCIONAR NIVEL", new Vector2(0, 12), new Vector2(420, 60), () => SceneManager.LoadScene(Progreso.Niveles));
        musica = Interfaz2D.Boton(raiz, EtiquetaMusica(), new Vector2(0, -61), new Vector2(420, 60), CambiarMusica);
        Interfaz2D.Boton(raiz, "CRÉDITOS", new Vector2(0, -134), new Vector2(420, 60), MostrarCreditos);
        Interfaz2D.Texto(raiz, "Otmane El Khalfaoui El Azzaby", new Vector2(0, -350), new Vector2(800, 45), 23, Interfaz2D.Cian);
    }

    private void MostrarCreditos()
    {
        foreach (Transform hijo in raiz) hijo.gameObject.SetActive(false);
        Interfaz2D.Decoracion(raiz, fondo);
        Titulo("CRÉDITOS", "Videojuego 2D");
        Interfaz2D.Panel(raiz, Vector2.zero, new Vector2(850, 360), Interfaz2D.FondoPanel);
        Interfaz2D.Texto(raiz, "Otmane El Khalfaoui El Azzaby\n2.º DAM · Desarrollo de videojuegos\nRecursos visuales: Warped Caves", new Vector2(0, 40), new Vector2(780, 190), 30, Color.white);
        Interfaz2D.Boton(raiz, "VOLVER AL MENÚ", new Vector2(0, -110), new Vector2(340, 60), () => SceneManager.LoadScene(Progreso.Menu));
    }

    private void MostrarNiveles()
    {
        Titulo("MAPA DE NIVELES", "Completa cada recorrido para desbloquear el siguiente");
        Interfaz2D.Panel(raiz, new Vector2(0, 0), new Vector2(1100, 410), Interfaz2D.FondoPanel);
        Vector2[] puntos = { new Vector2(-350, -90), new Vector2(0, 90), new Vector2(350, -40) };
        for (int i = 0; i < puntos.Length - 1; i++)
        {
            for (int paso = 1; paso < 8; paso++)
            {
                float t = paso / 8f;
                Vector2 punto = Vector2.Lerp(puntos[i], puntos[i + 1], t);
                punto.y += Mathf.Sin(t * Mathf.PI) * 28f;
                Color color = i + 2 <= Progreso.NivelDisponible ? Interfaz2D.Cian : new Color(0.42f, 0.32f, 0.53f);
                Image marca = Interfaz2D.Panel(raiz, punto, new Vector2(14, 14), color);
                marca.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            }
        }
        for (int i = 0; i < puntos.Length; i++)
        {
            int nivel = i + 1;
            bool abierto = nivel <= Progreso.NivelDisponible;
            Interfaz2D.Boton(raiz, abierto ? "NIVEL " + nivel : "NIVEL " + nivel + "\nBLOQUEADO", puntos[i], new Vector2(210, 78), () => Progreso.Jugar(nivel), abierto);
        }
        Interfaz2D.Boton(raiz, "VOLVER AL MENÚ", new Vector2(0, -350), new Vector2(300, 58), () => SceneManager.LoadScene(Progreso.Menu));
    }

    private void MostrarResultados()
    {
        Titulo(Progreso.Completado ? "NIVEL COMPLETADO" : "FIN DE PARTIDA", "Resumen del recorrido");
        Interfaz2D.Panel(raiz, Vector2.zero, new Vector2(800, 460), Interfaz2D.FondoPanel);
        string resumen = "NIVEL " + Progreso.UltimoNivel + "\n" +
            "Power Orbs: " + Progreso.OrbesFinales + "/" + Progreso.TotalFinal + "     ·     Puntos: " + Progreso.OrbesFinales * 100 + "\n" +
            "Tiempo: " + Progreso.FormatearTiempo(Progreso.TiempoFinal) + "     ·     Caídas: " + Progreso.CaidasFinales;
        Interfaz2D.Texto(raiz, resumen, new Vector2(0, 120), new Vector2(760, 180), 30, Color.white);
        Interfaz2D.Boton(raiz, "REINTENTAR", new Vector2(-190, -20), new Vector2(340, 62), () => Progreso.Jugar(Progreso.UltimoNivel));
        Interfaz2D.Boton(raiz, "SIGUIENTE NIVEL", new Vector2(190, -20), new Vector2(340, 62), () => Progreso.Jugar(Progreso.UltimoNivel + 1), Progreso.Completado && Progreso.UltimoNivel < Progreso.NumeroNiveles);
        Interfaz2D.Boton(raiz, "NIVELES", new Vector2(-190, -110), new Vector2(340, 62), () => SceneManager.LoadScene(Progreso.Niveles));
        Interfaz2D.Boton(raiz, "MENÚ", new Vector2(190, -110), new Vector2(340, 62), () => SceneManager.LoadScene(Progreso.Menu));
    }

    private string EtiquetaMusica() => MusicaFondo.Instancia != null && MusicaFondo.Instancia.Activa ? "MÚSICA: SÍ" : "MÚSICA: NO";

    private void CambiarMusica()
    {
        if (MusicaFondo.Instancia == null) return;
        MusicaFondo.Instancia.Alternar();
        musica.GetComponentInChildren<Text>().text = EtiquetaMusica();
    }
}
