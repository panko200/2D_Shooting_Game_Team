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
        SortedDictionary<int, string> rankingData = gameGodscript.rankings;

        // 【★修正点】
        // 1. LinqのOrderByDescendingを使って、Key（スコア）を降順（大きい順）に並べ替えます。
        var sortedRanking = rankingData.OrderByDescending(item => item.Key);

        // 2. 並べ替えた結果をループして表示
        foreach(var item in sortedRanking)
        {
            // 表示形式は「名前 : スコア\n」
            ranking_text.text += string.Format("{0} : {1}\n", item.Value, item.Key);
        }
    }
}