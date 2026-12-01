using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool isActivated;//замок: false открыт, true пройден

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isActivated = true;
            collision.GetComponent<PlayerRespawn>().SetCheckpoint(transform.position);
        }
    }


}
