using UnityEngine;

public class CheckpointFlag : MonoBehaviour
{
    public Vector2 respawnOffset = new Vector2(0f, -0.1f);
    public SpriteRenderer flag;
    private bool isActivated;

    public void Activate(PlayerController2D player)
    {
        player.SetCheckpoint((Vector2)transform.position + respawnOffset);
        if (!isActivated)
        {
            isActivated = true;
            if (flag != null) flag.color = new Color(0.35f, 1f, 0.9f);
            Debug.Log("Checkpoint activado.", this);
        }
    }
}
