using UnityEngine;

public class enemy_bullet : MonoBehaviour
{

    public float bullet_speed = 8f;  //’e‚Ì‘¬“x

    void Update()
    {
        transform.Translate(Vector2.up * bullet_speed * Time.deltaTime);
        if (transform.position.y < -10f)
        {
            Destroy(gameObject); //‰æ–ÊŠO‚Éo‚½‚ç’e‚ð”j‰ó
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //Žc‹@Œ¸‚ç‚µ‚½‚¢I
            Destroy(gameObject); //’e‚ð”j‰ó
        }
    }
}
