using UnityEngine;

public class IntermittentPlatform : MonoBehaviour
{
    public float visibleTime = 2.5f;
    public float hiddenTime = 1.5f;

    private SpriteRenderer[] spriteRenderers;
    private Collider2D platformCollider;
    private float timer;
    private bool isVisible = true;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float currentDuration = isVisible ? visibleTime : hiddenTime;

        if (timer >= currentDuration)
        {
            timer = 0f;
            isVisible = !isVisible;
            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            {
                spriteRenderer.enabled = isVisible;
            }
            platformCollider.enabled = isVisible;
        }
    }
}
