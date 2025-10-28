using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class scoreANDzanki : MonoBehaviour
{
    public Text zanki_text;
    public Text score_text;
    public TextMeshProUGUI card_text;

    void Update()
    {
        // 静的変数を参照
        zanki_text.text = string.Format("残り残機 {0}/3\n", gameGodscript.zanki);
        score_text.text = string.Format("スコア：{0}", gameGodscript.score);
        
        // List<string> の card をスペース区切りで表示]
        card_text.text = string.Join(" ", gameGodscript.card);
    }
}