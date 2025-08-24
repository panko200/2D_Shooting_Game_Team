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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) //もし、プレイヤー(タグ)とぶつかったら
        {
            Destroy(collision.gameObject); //敵を破壊
            Destroy(gameObject); //弾を破壊
        }
    }
}
