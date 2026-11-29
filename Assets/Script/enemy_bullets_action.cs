using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class enemy_bullets_action : MonoBehaviour
{
    public float enemy_bullets_1_speed = 4f;
    public GameObject shine_bomb;
    public AudioClip shotsound;
    private AudioSource audioSource;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * -enemy_bullets_1_speed; 
        audioSource = GetComponent<AudioSource>();
        if (shotsound != null)
        {
            audioSource.PlayOneShot(shotsound);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        float mutekitimeEnd = gameGodscript.muteki; 
        // プレイヤーに衝突し、かつ無敵時間が終わっているかを確認
        if (other.gameObject.CompareTag("Player") && Time.time >= mutekitimeEnd)
        {
            // 爆発エフェクトを生成
            Instantiate(shine_bomb, transform.position, transform.rotation);
            // 現在のプレイヤーオブジェクトを破壊
            Destroy(other.gameObject);
            bool isGameOver = gameGodscript.ApplyDamage(); 
            if (!isGameOver)
            {
                gameGodscript.RespawnPlayer(); 
            }
            else
            {
                // ゲームオーバー
                SceneManager.LoadScene("gameover");
            }
            
            Destroy(gameObject); // 弾を破壊
        }
    }
}