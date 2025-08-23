using UnityEngine;

public class player_Bullet_action : MonoBehaviour
{


    public float player_bullet_speed = 4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * player_bullet_speed;

    }

    // Update is called once per frame
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision) 
    { 
        if (collision.gameObject.CompareTag("Enemy")) //‚à‚µA“G(ƒ^ƒO)‚Æ‚Ô‚Â‚©‚Á‚½‚ç
        {
            Destroy(collision.gameObject); //“G‚ğ”j‰ó
            Destroy(gameObject); //’e‚ğ”j‰ó
        }
    }
}
