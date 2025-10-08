using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Enemy") //�����A�G(�^�O)�ƂԂ�������
        {
            Destroy(other.gameObject); //�G��j��
            Destroy(gameObject); //�e��j��
        }
        else if (other.gameObject.tag == "boss")
        {
            int boss_hp = boss_move.HP;
            boss_hp--;
            boss_move.HP = boss_hp;
            if (boss_move.HP <= 0)
            {
                int scene_number = gameGodscript.scene;
                scene_number++;
                gameGodscript.scene = scene_number;
                Destroy(other.gameObject);
                SceneManager.LoadScene("loading");
            }
            Destroy(gameObject);
        }
    }
}
