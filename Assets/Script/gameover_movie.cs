using System.Threading;
using UnityEngine;

public class gameover_movie : MonoBehaviour
{
    public GameObject player;
    public GameObject boom;
    public float timer;
    //public AudioClip gameover_bgm;
    //private AudioSource audioSource;
    void Start()
    {
        timer = Time.time;

        //audioSource = gameObject.AddComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update()
    {
        float speed = 4.3f;
        Vector3 pos = player.transform.position;
        pos.x += speed * Time.deltaTime;
        player.transform.position = pos;
        player.transform.Rotate(0, 0, 360 * Time.deltaTime);
        if( timer + 0.8f <= Time.time)
        {
            timer = Time.time;
            //audioSource.PlayOneShot(gameover_bgm);
            float boom_posX = Random.Range(-1.5f, 1.5f);
            float boom_posY = Random.Range(-1.5f, 1.5f);
            Instantiate(boom, player.transform.position + new Vector3(boom_posX, boom_posY, 0), Quaternion.identity);
        }
    }
}
