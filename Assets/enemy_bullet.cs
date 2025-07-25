using UnityEngine;

public class enemy_bullet : MonoBehaviour
{

    public float bullet_speed = 8f;   //弾の速度
    
    void Update()
    {
        transform.Translate(Vector2.up * bullet_speed * Time.deltaTime);
        if (transform.position.y < -10f)
        {
            Destroy(gameObject); //画面外に出たら弾を破壊
        }
    }

    void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.CompareTag("Player"))
        {
            //残機減らしたい！
            Destroy(gameObject); //弾を破壊
        }
    }
}