using UnityEngine;

public class cherry : MonoBehaviour
{
    public float add;

    public AudioClip healSound;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.GetComponent<health>().AddHealth(add);
            AudioSource.PlayClipAtPoint(healSound, Camera.main.transform.position);
            Destroy(gameObject);
        }
    }
}
