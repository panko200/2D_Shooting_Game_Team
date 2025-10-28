using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class player_Bullet_action : MonoBehaviour
{
    public GameObject shine_bomb;
    public float player_bullet_speed = 4f;
    public GameObject[] card;

    //public AudioClip hitsound;
    public AudioClip shotsound;
    public AudioClip bosshitsound;
    private AudioSource audioSource;
    
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        // API変更対応済み
        rb.linearVelocity = transform.up * player_bullet_speed; 
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(shotsound);
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 敵 (Enemy) に当たった場合
        if (other.gameObject.tag == "Enemy") 
        {
            float random = UnityEngine.Random.Range(0f, 1.0f);
            
            // カード召喚ロジック
            if (random >= 0.2f)
            {
                int cardRandom = UnityEngine.Random.Range(0, card.Length);
                card_summon(other.gameObject, card[cardRandom]);
            }
            
            Instantiate(shine_bomb, other.transform.position, other.transform.rotation);
            Destroy(other.gameObject); // 敵を破壊
            Destroy(gameObject); // 弾を破壊
            
            // --- スコア加算ロジック修正: スコア飛び/二重加算を防止し、計算ロジックを適用 ---
            
            int baseScore = gameGodscript.plusscore;
            int multiplier = gameGodscript.scene * 20; // ステージ番号 * 20 を倍率とする
            int earnedScore = baseScore * multiplier;
            
            // 静的変数に直接加算する
            gameGodscript.score += earnedScore;
        }
        // ボス (boss) に当たった場合
        else if (other.gameObject.tag == "boss")
        {
            // boss_move class must be present
            if (boss_move.HP <= 0) 
            {
                // 次のステージ番号を計算し、現在のゲーム状態に保存
                int nextSceneNumber = gameGodscript.scene + 1;
                gameGodscript.scene = nextSceneNumber;
                
                // ボス撃破スコアを加算 (計算も直接静的変数に加算)
                gameGodscript.score += (nextSceneNumber * 1000 * gameGodscript.plusscore);
                audioSource.PlayOneShot(bosshitsound);
                Instantiate(shine_bomb, other.gameObject.transform.position, other.gameObject.transform.rotation);
                Destroy(other.gameObject);

                // 次のロードシーンへ移動
                SceneManager.LoadScene($"load{gameGodscript.scene}");
            }
            Destroy(gameObject); // 弾を破壊
        }
    }

    void card_summon(GameObject enemy, GameObject card)
    {
        // カードを生成
        Instantiate(card, enemy.transform.position, enemy.transform.rotation);
    }
}