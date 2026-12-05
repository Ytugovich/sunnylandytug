using UnityEngine;

public class FallingSpikeTrigger : MonoBehaviour
{






    public bool floa = false;


    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.tag == "Player")
        {
            bool floa = true;
        }



    }

}


