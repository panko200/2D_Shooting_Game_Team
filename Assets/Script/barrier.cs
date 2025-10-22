using Unity.Mathematics;
using UnityEngine;

public class barrier : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Quaternion rotate = transform.rotation;
        rotate.z = 180f;
        transform.rotation = rotate;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "enemyBullet")
        {
            Destroy(collision.gameObject);
        }
    }
}
