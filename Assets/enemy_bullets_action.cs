using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class enemy_bullets_action : MonoBehaviour
{
    public float enemy_bullets_1_speed = 4f;
    // public GameObject player; // gameGodscriptに任せるため削除
    public GameObject shine_bomb;

    //public AudioClip hitsound;
    public AudioClip shotsound;
    //public AudioClip killsound;
    //public AudioClip hukattusound;
    private AudioSource audioSource;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        // Rigidbody2D.linearVelocity は Rigidbody2D.velocity に変更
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
        // gameGodscript.muteki は無敵時間が終わる時刻が格納されていると仮定
        float mutekitimeEnd = gameGodscript.muteki; 
        
        // プレイヤーに衝突し、かつ無敵時間が終わっているかを確認
        if (other.gameObject.CompareTag("Player") && Time.time >= mutekitimeEnd)
        {
            // 爆発エフェクトを生成
            Instantiate(shine_bomb, transform.position, transform.rotation);
            
            // 現在のプレイヤーオブジェクトを破壊
            Destroy(other.gameObject); 
            
            // GodScriptに残機処理を依頼
            bool isGameOver = gameGodscript.ApplyDamage(); 
            
            if (!isGameOver)
            {
                // 残機があるため、復活処理をGodScriptに依頼
                gameGodscript.RespawnPlayer(); 
                // 無敵時間の設定は RespawnPlayer() 内で行われます
            }
            else
            {
                // ゲームオーバー
                SceneManager.LoadScene("gameover");
            }
            
            Destroy(gameObject); // 弾を破壊
        }
        // 他のオブジェクトとの衝突処理はここに追加
    }
    
    // hukkatsu メソッドは gameGodscript に移動したため削除
}