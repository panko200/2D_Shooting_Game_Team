using UnityEngine;

public class card_move : MonoBehaviour
{
    public float card_move_speed = 2f;
    void Update()
    {
        Vector3 move = transform.position;
        move.y -= Time.deltaTime * card_move_speed;
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
        transform.position = move;
    }
}