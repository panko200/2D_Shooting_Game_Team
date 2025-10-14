using UnityEngine;

public class Enemy_move_Straight : MonoBehaviour
{
    public float enemy_move_straight_speed = 2f; // �G�̈ړ����x�i�C���X�y�N�^�[�ŕύX�\�j
    void Update()
    {
        Vector3 move = transform.position;
        move.y -= Time.deltaTime * enemy_move_straight_speed;
        // ��ʊO�ɏo����폜�i�I�v�V�����j
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
        transform.position = move;
    }
}
