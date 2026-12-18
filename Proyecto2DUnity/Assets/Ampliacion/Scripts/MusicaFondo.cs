using UnityEngine;

// Un único AudioSource continúa al cambiar de escena.
public class MusicaFondo : MonoBehaviour
{
    public static MusicaFondo Instancia { get; private set; }
    private AudioSource fuente;
    private AudioSource efectos;
    private AudioClip[] clips;
    public bool Activa => PlayerPrefs.GetInt("MusicaActiva", 1) == 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Iniciar()
    {
        if (Instancia != null) return;
        GameObject objeto = new GameObject("Música de fondo");
        objeto.AddComponent<MusicaFondo>();
    }

    private void Awake()
    {
        if (Instancia != null && Instancia != this) { Destroy(gameObject); return; }
        Instancia = this;
        DontDestroyOnLoad(gameObject);
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = true;
        fuente.spatialBlend = 0f;
        fuente.volume = 0.3f;
        fuente.clip = Resources.Load<AudioClip>("Audio/Ambiente");
        efectos = gameObject.AddComponent<AudioSource>();
        efectos.playOnAwake = false;
        efectos.spatialBlend = 0f;
        efectos.volume = 0.65f;
        clips = Resources.LoadAll<AudioClip>("Audio/Efectos");
        if (Activa && fuente.clip != null) fuente.Play();
    }

    public static void Sonido(string nombre)
    {
        if (Instancia == null || Instancia.efectos == null || Instancia.clips == null) return;
        foreach (AudioClip clip in Instancia.clips)
        {
            if (clip.name != nombre) continue;
            Instancia.efectos.PlayOneShot(clip);
            return;
        }
    }

    public void Alternar()
    {
        bool activar = !Activa;
        PlayerPrefs.SetInt("MusicaActiva", activar ? 1 : 0);
        PlayerPrefs.Save();
        if (activar && fuente.clip != null) fuente.Play();
        else fuente.Pause();
    }
}
