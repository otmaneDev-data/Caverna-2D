using UnityEngine;

public class SwitchDoor : MonoBehaviour
{
    public GameObject door;
    public float openingSpeed = 3f;
    public float openingHeight = 3f;

    public bool isActivated { get; private set; }

    private SpriteRenderer spriteRenderer;
    private Vector3 doorTarget;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!isActivated || door == null) return;

        door.transform.position = Vector3.MoveTowards(
            door.transform.position, doorTarget, openingSpeed * Time.deltaTime);

        if (Vector3.Distance(door.transform.position, doorTarget) < 0.02f)
            door.SetActive(false);
    }

    public void Activate()
    {
        if (isActivated) return;

        isActivated = true;
        MusicaFondo.Sonido("Interruptor");
        if (door != null)
        {
            doorTarget = door.transform.position + Vector3.up * openingHeight;
            Collider2D doorCollider = door.GetComponent<Collider2D>();
            if (doorCollider != null) doorCollider.enabled = false;
        }

        if (spriteRenderer != null) spriteRenderer.color = new Color(0.35f, 1f, 0.9f);
        Debug.Log("Interruptor activado: la puerta se está abriendo.", this);
    }
}
