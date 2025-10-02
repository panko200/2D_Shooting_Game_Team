using UnityEngine;
using UnityEngine.SceneManagement;
public class TitleToStage : MonoBehaviour
{
    public void ChangeScene()
{
    SceneManager.LoadScene("loading");
    // ここではもう待機処理は開始しない
}
}
