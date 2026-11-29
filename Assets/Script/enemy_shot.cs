using UnityEngine;

public class enemy_shot : MonoBehaviour
{
    public GameObject enemy_bullets; 
    public Transform enemy_bullets_init_position;
    public float enemy_fireRate = 1f;
    private float nextFireTime = 0f;
    void Update()
    {
        if (Time.time >= nextFireTime)
        {
            enemy_shoot();
            nextFireTime = Time.time + enemy_fireRate;
        }
    }
    void enemy_shoot()
    {
        enemy_bullets_init_position = this.transform;
        Instantiate(enemy_bullets, enemy_bullets_init_position.position, enemy_bullets_init_position.rotation);
    }
}