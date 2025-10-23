using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class gameover_scene : MonoBehaviour
{
    public static float timing;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string playerName = gameGodscript.playerName;
        int score = gameGodscript.score;
        SortedDictionary<int, string> ranking = gameGodscript.rankings;
        ranking.Add(score, playerName);
        gameGodscript.rankings = ranking;
        timing = Time.time;
        StartCoroutine(LoadStageAfterDelay(1.5f));
    }

    private IEnumerator LoadStageAfterDelay(float delayTime)
    {
        Debug.Log("ローディング画面での待機を開始します。");
        yield return new WaitForSeconds(delayTime);
        // titleへ遷移
        SceneManager.LoadScene("title");
    }
    }
