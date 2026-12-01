using UnityEngine;

public class platformMove : MonoBehaviour
{
    public Transform startP;
    public Transform finishP;
    public float speed = 2f;
    private Vector3 targPos;


    void Start()
    {   // ставим платформу на старт и ведём на финиш
        transform.position = startP.position;
        targPos = finishP.position;

    }

    
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targPos, speed * Time.deltaTime);
        if (transform.position==targPos)
        {
            if (targPos == finishP.position)
            {
                targPos = startP.position;
            }
            else
            {
                targPos = finishP.position;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        collision.transform.SetParent(transform);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(null);
    }
    private void OnDrawGizmos()
    {
       Gizmos.color = Color.green;
        Gizmos.DrawLine(startP.position, finishP.position);
    }
}
