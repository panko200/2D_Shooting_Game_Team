using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// 「loading」シーン内のGameObjectにアタッチ
public class loading : MonoBehaviour
{
    public static float timing;
    void Start()
    {
        // シーンロード直後に待機処理を開始する
        timing = Time.time;
        StartCoroutine(LoadStageAfterDelay(1.5f));
    }

    private IEnumerator LoadStageAfterDelay(float delayTime)
    {
        Debug.Log("ローディング画面での待機を開始します。");
        yield return new WaitForSeconds(delayTime);
        // Stage1へ遷移
        SceneManager.LoadScene($"Stage{gameGodscript.scene}");

    }
}