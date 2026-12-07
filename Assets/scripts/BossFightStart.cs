using Unity.VisualScripting;
using UnityEngine;

public class BossFightStart : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip newsound;
    public bool isActivated;//замок: false открыт, true пройден

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isActivated = true;
            GetComponent<SteamBarier>().go = true;
        }
    }
}
