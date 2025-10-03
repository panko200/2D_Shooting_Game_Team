using UnityEngine;

public class enemy_bullets_action : MonoBehaviour
{


    public float enemy_bullets_1_speed = 4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = - (transform.up * enemy_bullets_1_speed);

    }

    // Update is called once per frame
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            
            Destroy(other.gameObject);
            
            Destroy(gameObject);
        }
    }
}
