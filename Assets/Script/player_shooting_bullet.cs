using UnityEngine;

public class player_shooting_bullet : MonoBehaviour
{


    public GameObject player_bullet; //�e�̃v���n�u
    public Transform init_position; //���ˈʒu(�����ʒu)
    public float fireRate = 0.5f; //���ˊԊu

    private float nextFireTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if ((Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.LeftShift)) && Time.time >= nextFireTime)
        {
            Debug.Log("ShiftKey");
            player_shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    // Update is called once per frame
    void player_shoot()
    {
        //�e�𐶐�����
        Instantiate(player_bullet, init_position.position, init_position.rotation);
    }
}
