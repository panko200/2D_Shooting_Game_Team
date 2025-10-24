using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class player_Bullet_action : MonoBehaviour
{


    public GameObject shine_bomb;
    public float player_bullet_speed = 4f;
    public GameObject[] card;

    public AudioClip hitsound;
    public AudioClip shotsound;
    public AudioClip bosshitsound;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.up * player_bullet_speed;
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(shotsound);
    }

    // Update is called once per frame
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Enemy") //�����A�G(�^�O)�ƂԂ�������
        {
            float random = UnityEngine.Random.Range(0f, 1.0f);
            audioSource.PlayOneShot(hitsound);
            if (random >= 0.2f)
            {
                int cardRandom = UnityEngine.Random.Range(0, card.Length);
                card_summon(other.gameObject, card[cardRandom]);
            }
            Instantiate(shine_bomb, other.transform.position, other.transform.rotation);
            Destroy(other.gameObject); //�G��j��
            Destroy(gameObject); //�e��j��
            int scores = gameGodscript.score;
            int scene_number = gameGodscript.scene;
            scores += scene_number * 20 * gameGodscript.plusscore;
            gameGodscript.score = scores;
            
        }
        else if (other.gameObject.tag == "boss")
        {
            if (boss_move.HP <= 0)
            {
                int scene_number = gameGodscript.scene;
                scene_number++;
                gameGodscript.scene = scene_number;
                int scores = gameGodscript.score;
                scores += scene_number * 1000 * gameGodscript.plusscore;
                gameGodscript.score = scores;
                Destroy(other.gameObject);
                SceneManager.LoadScene($"load{gameGodscript.scene}");
                audioSource.PlayOneShot(bosshitsound);
            }
            else { audioSource.PlayOneShot(hitsound); }
            Destroy(gameObject);
        }
    }

    void card_summon(GameObject enemy, GameObject card)
    {
        //�e�𐶐�����
        Instantiate(card, enemy.transform.position, enemy.transform.rotation);
    }
}
