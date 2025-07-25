using UnityEngine;

public class player_move_script : MonoBehaviour
{
    public float player_move_speed = 5.0f;

    void Update()
    {
        // 移動方向を保存する変数を用意する
        Vector2 moveDirection = Vector2.zero;

        // 上キーが押されていたら、Y方向に1を加える
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            moveDirection.y += 1;
        }

        // 下キーが押されていたら、Y方向に-1を加える
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            moveDirection.y -= 1;
        }

        // 左キーが押されていたら、X方向に-1を加える
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            moveDirection.x -= 1;
        }

        // 右キーが押されていたら、X方向に1を加える
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            moveDirection.x += 1;
        }

        // moveDirection.normalized で斜め移動でも速さが変わらないようにする
        // これがないと斜め移動だけ約1.4倍速くなってしまう
        transform.Translate(moveDirection.normalized * player_move_speed * Time.deltaTime);
    }
}