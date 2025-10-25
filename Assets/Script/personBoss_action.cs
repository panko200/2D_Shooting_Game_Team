using UnityEngine;

public class personBoss_action : MonoBehaviour
{
    public GameObject person;
    public GameObject bullet;
    public float timerSummon;
    public float timerShot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerSummon = Time.time;
        timerShot = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - timerSummon > 3f)
        {
            Summon();
            timerSummon = Time.time;
        }
        else if (Time.time - timerShot > 5f)
        {
            Shoot();
            timerShot = Time.time;
        }
    }

    void Summon()
    {
        for (int i = 0; i < 3; i++)
        {
            float rdm = Random.Range(-3f, 3f);
            Instantiate(person, new Vector3(transform.position.x + rdm, transform.position.y, transform.position.z), Quaternion.identity);
        }
    }
    
    void Shoot()
    {
        for (int i = 0; i < 5; i++)
        {
            float rdm = Random.Range(-2f, 2f);
            GameObject newPerson = Instantiate(bullet, new Vector3(transform.position.x + rdm, transform.position.y, transform.position.z), Quaternion.identity);
            Vector3 scale = newPerson.transform.localScale;
            scale.x = 7f;
            scale.y = 7f;
            newPerson.transform.localScale = scale;
        }
    }
}
