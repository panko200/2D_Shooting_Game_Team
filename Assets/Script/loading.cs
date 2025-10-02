using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// 「loading」シーン内のGameObjectにアタッチ
public class loading : MonoBehaviour
{
    void Start()
    {
        // シーンロード直後に待機処理を開始する
        StartCoroutine(LoadStageAfterDelay(2.5f));
    }

    private IEnumerator LoadStageAfterDelay(float delayTime)
    {
        Debug.Log("ローディング画面での待機を開始します。");

        yield return new WaitForSeconds(delayTime);

        Debug.Log("待機終了。Stage1へ遷移します。");

        // Stage1へ遷移
        SceneManager.LoadScene("Stage1");
    }
}