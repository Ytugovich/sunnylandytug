using UnityEngine;

public class enemyTeapot : MonoBehaviour
{
    public int health;

    public int damage = 1;
    public static enemyTeapot instance;

    


    public LayerMask groundLayer;

    void Start()
    {
        
    }


    public void takeDamage(int damage)
    {
        health = health - damage;
    }

    private void Update()
    {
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
    
}

