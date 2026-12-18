using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Cuenta los orbes de la variante seleccionada y prepara el resumen de la partida.
public class NivelActual : MonoBehaviour
{
    [Header("Dificultad de las variantes")]
    public Sprite fondoIntermedio;
    [Range(0f, 0.4f)] public float aumentoVelocidad = 0.15f;
    [Range(0f, 0.4f)] public float reduccionTiempoSeguro = 0.15f;
    public static NivelActual Instancia { get; private set; }
    public int Recogidos { get; private set; }
    public int Total { get; private set; }
    public int Vidas { get; private set; } = 3;
    private int caidas;
    private float tiempo;
    private bool terminado;
    private Text marcador;
    private Text aviso;
    private Image[] corazones;
    private float avisoHasta;

    private void Awake()
    {
        Instancia = this;
        foreach (PowerOrb orbe in FindObjectsByType<PowerOrb>(FindObjectsSortMode.None))
            if (orbe.DisponibleEn(Progreso.NivelActual)) Total++;

        int incremento = Progreso.NivelActual - 1;
        float factor = 1f + aumentoVelocidad * incremento;
        foreach (PatrolEnemy enemigo in FindObjectsByType<PatrolEnemy>(FindObjectsSortMode.None))
        {
            enemigo.moveSpeed *= factor;
            enemigo.persigueJugador = true;
            enemigo.velocidadPersecucion *= factor;
        }
        foreach (PlataformaAerea plataforma in FindObjectsByType<PlataformaAerea>(FindObjectsSortMode.None))
            plataforma.velocidad *= factor;
        foreach (TimedTrap trampa in FindObjectsByType<TimedTrap>(FindObjectsSortMode.None))
            trampa.safeTime = Mathf.Max(trampa.warningTime + 0.3f, trampa.safeTime - reduccionTiempoSeguro * incremento);
    }

    private void Start()
    {
        FondoParallax.Preparar(fondoIntermedio);
        Canvas canvas = Interfaz2D.CrearCanvas("HUD del juego");
        Interfaz2D.Panel(canvas.transform, new Vector2(-480, 380), new Vector2(620, 100), Interfaz2D.FondoPanel);
        corazones = new Image[3];
        Sprite corazon = Resources.Load<Sprite>("UI/Corazon");
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i] = Interfaz2D.Panel(canvas.transform, new Vector2(-744 + 45 * i, 380), new Vector2(35, 35), Color.white);
            corazones[i].sprite = corazon;
        }
        marcador = Interfaz2D.Texto(canvas.transform, "", new Vector2(-415, 380), new Vector2(410, 85), 25, Color.white);
        aviso = Interfaz2D.Texto(canvas.transform, "", new Vector2(0, -350), new Vector2(1050, 85), 30, Interfaz2D.Cian);
        ActualizarMarcador();
    }

    private void Update()
    {
        if (!terminado) tiempo += Time.deltaTime;
        if (aviso != null && Time.time > avisoHasta) aviso.text = "";
    }

    public void RecogerOrbe()
    {
        if (terminado) return;
        Recogidos++;
        ActualizarMarcador();
        Avisar(Recogidos == Total ? "Todos los Power Orbs recogidos. Ve a la salida." : "+100 puntos");
    }

    public bool RegistrarCaida()
    {
        if (terminado) return false;
        caidas++;
        Vidas--;
        ActualizarMarcador();
        if (Vidas > 0)
        {
            MusicaFondo.Sonido("Dano");
            Avisar("Vida perdida");
            return true;
        }
        terminado = true;
        MusicaFondo.Sonido("Derrota");
        Progreso.GuardarResultado(Recogidos, Total, caidas, tiempo, false);
        Avisar("Fin de partida");
        StartCoroutine(MostrarResultados());
        return false;
    }

    public bool PuedeTerminar() => Recogidos >= Total;

    public void Avisar(string mensaje)
    {
        if (aviso == null) return;
        aviso.text = mensaje;
        avisoHasta = Time.time + 2.5f;
    }

    private void ActualizarMarcador()
    {
        if (marcador != null) marcador.text = "NIVEL " + Progreso.NivelActual + "    ORBS " + Recogidos + "/" + Total + "\n" + Recogidos * 100 + " PTS";
        if (corazones != null)
            for (int i = 0; i < corazones.Length; i++)
                corazones[i].color = i < Vidas ? Color.white : new Color(0.35f, 0.3f, 0.4f, 0.6f);
    }

    public void Terminar()
    {
        if (terminado || !PuedeTerminar()) return;
        terminado = true;
        Progreso.GuardarResultado(Recogidos, Total, caidas, tiempo, true);
        MusicaFondo.Sonido("Victoria");
        Avisar("Nivel completado");
        StartCoroutine(MostrarResultados());
    }

    private IEnumerator MostrarResultados()
    {
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene(Progreso.Resultados);
    }

    private void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }
}
