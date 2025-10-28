using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq; // ★ LINQを使うために必要

public class ranking_script : MonoBehaviour
{
    private Text ranking_text;
    
    void Start()
    {
        // 既存のテキストをクリア
        ranking_text = GetComponent<Text>();
        ranking_text.text = ""; // 毎回初期化して、新しいランキングを上書きします
        
        // gameGodscriptからデータを取得
        SortedDictionary<string, int> rankingData = gameGodscript.rankings;

        var sortedRanking = rankingData.OrderByDescending(item => item.Value);

        foreach(var item in sortedRanking)
        {
            ranking_text.text += string.Format("{0} : {1}\n", item.Key, item.Value);
        }
    }
}