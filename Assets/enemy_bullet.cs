using UnityEngine;

public class enemy_bullet : MonoBehaviour
{
    public GameObject shine_bomb;
    public float bullet_speed = 8f;  //弾の移動速度

    void Update()
    {
        transform.Translate(Vector2.up * bullet_speed * Time.deltaTime);
        if (transform.position.y < -10f)
        {
            Destroy(gameObject); //��ʊO�ɏo����e��j��
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //�c�@���炵�����I
            Instantiate(shine_bomb, transform.position, transform.rotation);
            Destroy(gameObject); //�e��j��
        }
    }
}
