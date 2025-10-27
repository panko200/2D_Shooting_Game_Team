using UnityEngine;

public class shine : MonoBehaviour
{
    private float now_Timer = 0.0f;
    public float death_timer = 0.8f;

    public AudioClip hukkatuSound;
    public AudioClip hitSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (gameObject.name == "shine_bomb(Clone)")
        {
            audioSource.PlayOneShot(hitSound);
        }
        else if (gameObject.name == "barrier(Clone)")
        {
            audioSource.PlayOneShot(hukkatuSound);
        }
    }
    // Update is called once per frame
    void Update()
    {
        now_Timer += Time.deltaTime;
        if(now_Timer >= death_timer)
        {
            Destroy(gameObject);
        }
    }
}
