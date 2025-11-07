using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class gameover_scene : MonoBehaviour
{
    public static float timing;
    public Text overText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string playerName = gameGodscript.playerName;
        int score = gameGodscript.score;
        SortedDictionary<string, int> ranking = gameGodscript.rankings;
        ranking[playerName] = score;
        gameGodscript.rankings = ranking;
        overText.text = string.Format("ThankYouForPlaying!\n名前：{0}\nスコア：{1}", gameGodscript.playerName, gameGodscript.score);
        timing = Time.time;
        StartCoroutine(LoadStageAfterDelay(5.0f));
    }

    private IEnumerator LoadStageAfterDelay(float delayTime)
    {
        //移動開始
        Debug.Log("ローディング画面での待機を開始します。");
        yield return new WaitForSeconds(delayTime);
        //スコアなどの初期化
        gameGodscript.score = 0;
        gameGodscript.zanki = 3;
        gameGodscript.scene = 1;
        gameGodscript.playerName = "";
        gameGodscript.card = new List<string>();
        gameGodscript.muteki = 0f;
        gameGodscript.plusscore = 1;
        // titleへ遷移
        SceneManager.LoadScene("title");
    }
    }
