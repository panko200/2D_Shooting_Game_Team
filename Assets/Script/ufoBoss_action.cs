using UnityEngine;

public class ufoBoss_action : MonoBehaviour
{
    public GameObject bullet;
    public float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - timer > 3f)
        {
            Shoot();
            timer = Time.time;
        }
    }

    void Shoot()
    {
        for(int i = 0; i < 8; i++)
        {
            float rdm = Random.Range(-2.5f, 2.5f);
            GameObject newBullet = Instantiate(bullet, new Vector3(transform.position.x + rdm, transform.position.y, transform.position.z), Quaternion.identity);
            Vector3 scale = newBullet.transform.localScale;
            scale.x = 8f;
            scale.y = 8f;
            newBullet.transform.localScale = scale;
        }
    }
}
