using UnityEngine;

public class EnemyStraight : MonoBehaviour
{
    public float speed = 5f; // 敵の移動速度（インスペクターで変更可能）

    void Update()
    {
        // 毎フレーム、下方向に移動させる（ワールド座標）
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // 画面外に出たら削除（オプション）
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }
}
