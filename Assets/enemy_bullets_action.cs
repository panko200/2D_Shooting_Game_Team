using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class enemy_bullets_action : MonoBehaviour
{
    public float enemy_bullets_1_speed = 4f;
    public GameObject player;
    public GameObject shine_bomb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = -(transform.up * enemy_bullets_1_speed);

    }

    // Update is called once per frame
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        float mutekitime = gameGodscript.muteki;
        if (other.gameObject.CompareTag("Player") && (mutekitime + 3.0f) <= Time.time)
        {
            Instantiate(shine_bomb, transform.position, transform.rotation);
            Destroy(other.gameObject);
            int breakzanki = gameGodscript.zanki;
            breakzanki--;
            if (breakzanki >= 0)
            {
                hukkatsu(player);
                mutekitime = Time.time;
                gameGodscript.muteki = mutekitime;
            }
            else
            {
                SceneManager.LoadScene("title");    //atode kaeru => gameover scene
            }
            gameGodscript.zanki = breakzanki;
            Destroy(gameObject);
        }
    }

    void hukkatsu(GameObject player)
    {
        Instantiate(player, new Vector3(0f,-3f,0f), new Quaternion(0f,0f,0f,0f));
    }
}
