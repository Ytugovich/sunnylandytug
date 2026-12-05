using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    public Transform startP;
    public Transform finishP;
    public float speed = 2f;
    private Vector3 targPos;
    public int damage;
    void Update()
    {
        GetComponent<FallingSpikeTrigger>().
        transform.position = Vector3.MoveTowards(transform.position, targPos, speed * Time.deltaTime);
        if (transform.position == targPos)
        {
            if (targPos == startP.position)
            {
                targPos = finishP.position;
            }

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player") // проверяем коснулся ли персонаж по тэгу Player
        {
            collision.GetComponent<health>().TakeDamage(damage);
        } 
    }


}
