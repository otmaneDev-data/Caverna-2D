using UnityEngine;
using UnityEngine.SceneManagement;

// Datos de la sesión y desbloqueos guardados entre escenas.
public static class Progreso
{
    public const int NumeroNiveles = 3;
    public const string Menu = "MenuPrincipal";
    public const string Juego = "Juego";
    public const string Niveles = "Niveles";
    public const string Resultados = "Resultados";
    private const string Desbloqueado = "NivelDesbloqueado";

    public static int NivelActual { get; private set; } = 1;
    public static int UltimoNivel { get; private set; } = 1;
    public static int OrbesFinales { get; private set; }
    public static int TotalFinal { get; private set; }
    public static int CaidasFinales { get; private set; }
    public static float TiempoFinal { get; private set; }
    public static bool Completado { get; private set; }
    public static int NivelDisponible => Mathf.Clamp(PlayerPrefs.GetInt(Desbloqueado, 1), 1, NumeroNiveles);

    public static void Jugar(int nivel)
    {
        if (nivel < 1 || nivel > NivelDisponible) return;
        NivelActual = nivel;
        SceneManager.LoadScene(Juego);
    }

    public static void GuardarResultado(int orbes, int total, int caidas, float tiempo, bool completado)
    {
        UltimoNivel = NivelActual;
        OrbesFinales = orbes;
        TotalFinal = total;
        CaidasFinales = caidas;
        TiempoFinal = tiempo;
        Completado = completado;
        if (!completado) return;
        int siguiente = Mathf.Min(NivelActual + 1, NumeroNiveles);
        PlayerPrefs.SetInt(Desbloqueado, Mathf.Max(NivelDisponible, siguiente));
        PlayerPrefs.Save();
    }

    public static string FormatearTiempo(float tiempo)
    {
        int segundos = Mathf.FloorToInt(tiempo);
        return (segundos / 60).ToString("00") + ":" + (segundos % 60).ToString("00");
    }
}
