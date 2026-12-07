using UnityEngine;

public class FallingSpikeTrigger : MonoBehaviour
{
    public float fallGravity = 2f;

    public GameObject fallingS;
    void Start()
    {
         Rigidbody2D rb = GetComponent<Rigidbody2D>();
         rb.gravityScale = fallGravity;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fallingS.GetComponent<Rigidbody2D>().gravityScale = fallGravity;
        }
    }

}


