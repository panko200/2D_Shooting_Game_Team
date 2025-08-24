using UnityEngine;

public class enemy_test_shoot_bullets1 : MonoBehaviour
{


    public GameObject enemy_bullets; //íeÇÃÉvÉåÉnÉu
    public Transform enemy_bullets_init_position; //î≠éÀà íu(èâä˙à íu)
    public float enemy_fireRate = 1f; //î≠éÀä‘äu

    private float nextFireTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            enemy_shoot();
            nextFireTime = Time.time + enemy_fireRate;
        }
    }

    // Update is called once per frame
    void enemy_shoot()
    {
        //íeÇê∂ê¨Ç∑ÇÈ
        Instantiate(enemy_bullets, enemy_bullets_init_position.position, enemy_bullets_init_position.rotation);
    }
}
