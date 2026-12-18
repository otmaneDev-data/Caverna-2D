using UnityEngine;

// La cámara sigue al jugador con Lerp sin salirse de los límites del nivel.
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector2 offset = new Vector2(2f, 1f);
    public float followSpeed = 6f;
    public Vector2 levelMin = new Vector2(-8f, -5f);
    public Vector2 levelMax = new Vector2(192f, 12f);

    private Camera cameraComponent;
    private float shakeTimer;
    private float shakeStrength;

    private void Awake()
    {
        cameraComponent = GetComponent<Camera>();
    }

    private void Start()
    {
        if (target != null) transform.position = Destination();
    }

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 destination = Vector3.Lerp(transform.position, Destination(), followSpeed * Time.deltaTime);
        if (shakeTimer > 0f)
        {
            destination += (Vector3)Random.insideUnitCircle * shakeStrength;
            shakeTimer -= Time.deltaTime;
        }
        transform.position = destination;
    }

    public void Shake(float duration, float strength)
    {
        shakeTimer = duration;
        shakeStrength = strength;
    }

    private Vector3 Destination()
    {
        float halfHeight = cameraComponent.orthographicSize;
        float halfWidth = halfHeight * cameraComponent.aspect;
        float x = Mathf.Clamp(target.position.x + offset.x, levelMin.x + halfWidth, levelMax.x - halfWidth);
        float y = Mathf.Clamp(target.position.y + offset.y, levelMin.y + halfHeight, levelMax.y - halfHeight);
        return new Vector3(x, y, transform.position.z);
    }
}
