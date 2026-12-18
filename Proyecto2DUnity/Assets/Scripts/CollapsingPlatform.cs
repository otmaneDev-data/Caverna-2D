using UnityEngine;

// Al pisarla avisa en amarillo, desaparece y vuelve pasado un tiempo.
public class CollapsingPlatform : MonoBehaviour
{
    public float warningTime = 0.7f;
    public float returnTime = 2.5f;

    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;
    private Collider2D platformCollider;
    private float timer;
    private bool isShaking;
    private bool isFallen;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();
        originalColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }
    }

    private void Update()
    {
        if (!isShaking && !isFallen) return;

        timer += Time.deltaTime;

        if (isShaking && timer >= warningTime)
        {
            isShaking = false;
            isFallen = true;
            timer = 0f;
            SetPlatform(false, false);
        }
        else if (isFallen && timer >= returnTime)
        {
            isFallen = false;
            timer = 0f;
            SetPlatform(true, false);
        }
    }

    private void SetPlatform(bool active, bool warning)
    {
        platformCollider.enabled = active;
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteRenderers[i].enabled = active;
            spriteRenderers[i].color = warning ? Color.yellow : originalColors[i];
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isShaking && collision.collider.CompareTag("Player") &&
            collision.collider.bounds.min.y >= platformCollider.bounds.max.y - 0.2f)
        {
            isShaking = true;
            timer = 0f;
            SetPlatform(true, true);
        }
    }

}
