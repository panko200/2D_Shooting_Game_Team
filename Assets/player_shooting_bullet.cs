using UnityEngine;

public class player_shooting_bullet : MonoBehaviour
{


    public GameObject player_bullet; //íeÇÃÉvÉåÉnÉu
    public Transform init_position; //î≠éÀà íu(èâä˙à íu)
    public float fireRate = 0.5f; //î≠éÀä‘äu

    private float nextFireTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (Input.GetKey(KeyCode.Z) && Time.time >= nextFireTime)
        {
            Debug.Log("Zkey");
            player_shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    // Update is called once per frame
    void player_shoot()
    {
        //íeÇê∂ê¨Ç∑ÇÈ
        Instantiate(player_bullet, init_position.position, init_position.rotation);
    }
}
