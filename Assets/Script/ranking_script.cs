using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq; 

public class ranking_script : MonoBehaviour
{
    private Text ranking_text;
    
    void Start()
    {
        ranking_text = GetComponent<Text>();
        ranking_text.text = ""; // 毎回初期化して、新しいランキングを上書き
        SortedDictionary<string, int> rankingData = gameGodscript.rankings;
        var sortedRanking = rankingData.OrderByDescending(item => item.Value);
        foreach(var item in sortedRanking)
        {
            ranking_text.text += string.Format("{0} : {1}\n", item.Key, item.Value);
        }
    }
}