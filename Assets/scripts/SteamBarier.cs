using Unity.VisualScripting;
using UnityEngine;

public class SteamBarier : MonoBehaviour
{
    public Transform pointOne;
    public Transform pointTwo;
    public float speed = 5f;
    private Vector3 targPos;
    public bool go = false;
    void Start()
    {   // ставим платформу на старт и ведём на финиш
        transform.position = pointOne.position;
        

    }

    public void Update ()
    {
      if (go == true)
        {
            targPos = pointTwo.position;
            transform.position = Vector3.MoveTowards(transform.position, targPos, speed * Time.deltaTime);
        }
    }
}
