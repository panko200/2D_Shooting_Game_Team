using UnityEngine;

public class enemy_move_1 : MonoBehaviour
{
    // �ړ��̐����ʒu�i���J�ϐ��j
    public float limit_position_left;
    public float limit_position_right;

    // �ړ����x
    public float moveSpeed = 2.0f;

    // �ŏ��ɉE�����ɓ������ǂ���
    public bool right_start;

    // ���݁A�E�����ɓ����Ă��邩�ǂ����̃t���O
    private bool isMovingRight;

    void Start()
    {
        // right_start�̐ݒ�ɉ����ď�������������
        isMovingRight = right_start;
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

    void OntriggerEnter(Collider other){
        if(other.gameObject.CompareTag("Enemy")){
            if(isMovingRight == true){
                isMovingRight = false;
            }
            else if(isMovingRight == false) {
                isMovingRight = true;
            }
        }
    }
}