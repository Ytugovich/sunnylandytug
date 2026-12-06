using UnityEngine;

public class steamFire : MonoBehaviour
{
    public Transform shootpos;
    public GameObject Bullet;

    
    

    public float fireRate = 0.5f;

    private float nextFireTime = 0f;

    void Start()
    {

    }


    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Instantiate(Bullet, shootpos.transform.position, transform.rotation);
            nextFireTime = Time.time + fireRate;
            
        }
    }
}
