using UnityEngine;

public class airplainBoss_action : MonoBehaviour
{
    public GameObject airplain;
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
        for(int i = 0; i < 3; i++)
        {
            float rdm = Random.Range(-3f, 3f);
            Instantiate(airplain, new Vector3(transform.position.x + rdm, transform.position.y, transform.position.z), Quaternion.identity);
        }
    }
}
