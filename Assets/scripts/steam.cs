using UnityEngine;

public class steam : MonoBehaviour
{
    private GameObject Iron;
    public float speed;

    public int damageValue;
    private Rigidbody2D rb;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Iron = GameObject.FindWithTag("Boss");
        if (Iron.transform.localScale.x > 0)
        {
            rb.linearVelocity = -transform.right * speed;
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else
        {
            rb.linearVelocity = transform.right * speed;
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }


    void Update()
    {
        Destroy(gameObject, 1f);



    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<health>().TakeDamage(damageValue);


            Destroy(gameObject);

        }
    }
}
