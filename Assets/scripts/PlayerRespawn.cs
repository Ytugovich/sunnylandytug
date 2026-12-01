using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 respawnPoint;

    private Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position;
    }

    public void Respawn()
    {
        transform.position = respawnPoint;
        if(rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
    public void SetCheckpoint(Vector3 newposition)
    {
        respawnPoint = newposition;
    }
}
