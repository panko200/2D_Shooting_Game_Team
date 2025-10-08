using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class scoreANDzanki : MonoBehaviour
{
    public Text zanki_text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    void Update()
    {
        zanki_text.text = string.Format("残り残機 {0}/3\nスコア：{0}", gameGodscript.zanki,gameGodscript.score);
    }
}
