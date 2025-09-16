using UnityEngine;

public class enemy_move_1 : MonoBehaviour
{
    // 移動の制限位置（公開変数）
    public float limit_position_left;
    public float limit_position_right;

    // 移動速度
    public float moveSpeed = 2.0f;

    // 最初に右向きに動くかどうか
    public bool right_start;

    // 現在、右向きに動いているかどうかのフラグ
    private bool isMovingRight;

    void Start()
    {
        // right_startの設定に応じて初期方向を決定
        isMovingRight = right_start;
    }

    void Update()
    {
        // 現在の位置を取得
        Vector3 currentPosition = transform.position;

        // X軸の移動方向を決定
        if (isMovingRight)
        {
            // 右に移動
            currentPosition.x += moveSpeed * Time.deltaTime;
        }
        else
        {
            // 左に移動
            currentPosition.x -= moveSpeed * Time.deltaTime;
        }

        // 位置を更新
        transform.position = currentPosition;

        // 左右の境界に達したかチェック
        if (transform.position.x <= limit_position_left)
        {
            // 左端に達したら、右向きに切り替える
            isMovingRight = true;
        }
        else if (transform.position.x >= limit_position_right)
        {
            // 右端に達したら、左向きに切り替える
            isMovingRight = false;
        }
    }
}