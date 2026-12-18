using UnityEngine;

public class Trampoline : MonoBehaviour
{
    public float bounceImpulse = 17f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController2D player = collision.collider.GetComponent<PlayerController2D>();
        Collider2D trampolineCollider = GetComponent<Collider2D>();
        if (player != null && collision.collider.bounds.min.y >= trampolineCollider.bounds.max.y - 0.2f)
        {
            player.Bounce(bounceImpulse);
        }
    }
}
