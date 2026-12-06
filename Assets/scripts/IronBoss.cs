using Unity.VisualScripting;
using UnityEngine;

public class IronBoss : MonoBehaviour
{
    public int health = 100;

    public int damage = 1;
    public static IronBoss instance;

    public Transform FirstPoint;
    public Transform SecondPoint;
    public Transform ThirdPoint;
    public Transform FourthPoint;


    public float speed = 2f;
    private Vector3 targPos;

    void Start()
    {
        transform.position = FirstPoint.position;
        targPos = FirstPoint.position;
    }


    public void takeDamage(int damage)
    {
        health = health - damage;
    }

    void Update()
    {
        if (health <= 95)
        {
            Escape();
        }
        if (health <= 0)
        {
            Destroy(gameObject);
        }


    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player") // проверяем коснулся ли персонаж по тэгу Player
        {
            collision.GetComponent<health>().TakeDamage(damage);
        }
    }
    public void Escape ()
    {
        targPos = SecondPoint.position;
        
        transform.position = Vector3.MoveTowards(transform.position, targPos, speed * Time.deltaTime);
        if (transform.position == targPos)
        {
            if (targPos == SecondPoint.position)
            {
                targPos = ThirdPoint.position;
            }
        }
        transform.position = Vector3.MoveTowards(transform.position, targPos, speed * Time.deltaTime);
        if (transform.position == targPos)
        {
            if (targPos == ThirdPoint.position)
            {
                targPos = FourthPoint.position;
            }
        }
        transform.position = Vector3.MoveTowards(transform.position, targPos, speed * Time.deltaTime);
    }
}
    

