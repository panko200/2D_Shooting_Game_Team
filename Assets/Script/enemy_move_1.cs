using UnityEngine;

public class enemy_move_1 : MonoBehaviour
{
    // �ړ��̐����ʒu�i���J�ϐ��j
    public float limit_position_left;
    public float limit_position_right;

    // �ړ����x
    public float moveSpeed = 2.0f;

    // ���݁A�E�����ɓ����Ă��邩�ǂ����̃t���O
    private bool isMovingRight;

    void Start()
    {
        int rightORleft = Random.Range(0, 2);
        if (rightORleft == 0)
        {
            isMovingRight = true;
        }
        if (rightORleft == 1) {
            isMovingRight = false;
        }
    }

    void Update()
    {
        // ���݂̈ʒu���擾
        Vector3 currentPosition = transform.position;

        // X���̈ړ�����������
        if (isMovingRight)
        {
            // �E�Ɉړ�
            currentPosition.x += moveSpeed * Time.deltaTime;
        }
        else
        {
            // ���Ɉړ�
            currentPosition.x -= moveSpeed * Time.deltaTime;
        }

        currentPosition.y -= moveSpeed * Time.deltaTime;
        if (currentPosition.y <= -10f)
        {
            Destroy(gameObject);
        }
        // �ʒu���X�V
        transform.position = currentPosition;

        // ���E�̋��E�ɒB�������`�F�b�N
        if (transform.position.x <= limit_position_left)
        {
            // ���[�ɒB������A�E�����ɐ؂�ւ���
            isMovingRight = true;
        }
        else if (transform.position.x >= limit_position_right)
        {
            // �E�[�ɒB������A�������ɐ؂�ւ���
            isMovingRight = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // "Enemy"タグを持つオブジェクトとの衝突で、かつ方向転換が可能な場合のみ実行
        if (other.gameObject.tag == "Enemy")
        {
            isMovingRight = !isMovingRight;
        }
        else if (other.gameObject.tag == "Player")
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}