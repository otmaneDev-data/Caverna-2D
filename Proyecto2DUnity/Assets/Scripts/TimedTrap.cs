using UnityEngine;

// Cristales que alternan: seguros (bajos), aviso (amarillos) y peligrosos (altos y rojos).
[RequireComponent(typeof(BoxCollider2D))]
public class TimedTrap : MonoBehaviour
{
    public float safeTime = 1.8f;
    public float warningTime = 0.5f;
    public float dangerTime = 1.2f;
    public Transform crystals;

    private SpriteRenderer[] spriteRenderers;
    private float timer;

    private void Awake()
    {
        spriteRenderers = crystals.GetComponentsInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= safeTime + dangerTime) timer = 0f;

        if (IsDangerous()) Show(1f, new Color(1f, 0.25f, 0.3f));
        else if (timer >= safeTime - warningTime) Show(0.5f, Color.yellow);
        else Show(0.25f, new Color(0.6f, 0.6f, 0.8f));
    }

    private bool IsDangerous()
    {
        return timer >= safeTime;
    }

    private void Show(float height, Color color)
    {
        crystals.localScale = new Vector3(1f, height, 1f);
        foreach (SpriteRenderer spriteRenderer in spriteRenderers) spriteRenderer.color = color;
    }

    // Stay (y no Enter) porque el jugador puede estar dentro cuando la trampa se activa.
    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerController2D player = other.GetComponent<PlayerController2D>();
        if (player != null && IsDangerous()) player.Respawn();
    }
}