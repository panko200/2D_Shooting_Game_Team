using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Threading;

public class gameclear_movie : MonoBehaviour
{
    public float timer = 0;
    public int i = 0;
    private float speed;
    public GameObject bomb;
    public GameObject player;
    public GameObject arien;
    public Image talkimage;
    public Image clearimage;
    public Text talkText;
    public Text clearText;
    public string[] texts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //しゃべり内容
        string Thetexts = "あ,り,が,と,う,、,\n,き,み,た,ち,の,お,か,げ,で,こ,の,学,校,を,支,配,す,る,こ,と,が,で,き,た,。,\n,次,は,ど,こ,を,支,配,す,る,の,か,考,え,て,お,い,て,く,れ,\n,で,は,、,さ,ら,ば,だ,。,";
        texts = Thetexts.Split(",");
        //ランキング表示
        string playerName = gameGodscript.playerName;
        int score = gameGodscript.score;
        SortedDictionary<string, int> ranking = gameGodscript.rankings;
        ranking[playerName] = score;
        gameGodscript.rankings = ranking;
        talkimage.enabled = false;
        clearimage.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        speed = 3.0f;
        Vector3 PLpos = player.transform.position;
        if (PLpos.x < 0)    //宇宙船真ん中移動
        {
            PLpos.x += speed * Time.deltaTime;
            player.transform.position = PLpos;
        }
        else if (PLpos.x >= 0)
        {
            if (PLpos.y > -2f)  //宇宙船下がる
            {
                PLpos.y -= speed * Time.deltaTime;
                player.transform.position = PLpos;
            }
            else if(PLpos.y <= -2f)
            {
                arien.SetActive(true);
                if (talkText.text != "ありがとう、\nきみたちのおかげでこの学校を支配することができた。\n次はどこを支配するのか考えておいてくれ\nでは、さらばだ。")   //テキストボックスが空のとき
                {
                    GameObject obj = GameObject.FindGameObjectWithTag("arien");
                    if (!obj)
                    {
                        Instantiate(arien, new Vector3(0, -2, -5.0f), new Quaternion(0f, 0f, 0f, 0f));
                    }
                    //しゃべり
                    TALK();
                }   //テキストボックスが入り終わったとき
                else
                {
                    clearimage.enabled = true;
                    float rdmX1 = Random.Range(-11.5f, 11.5f);
                    float rdmY1 = Random.Range(-11.5f, 11.5f);
                    float rdmX2 = Random.Range(-11.5f, 11.5f);
                    float rdmY2 = Random.Range(-11.5f, 11.5f);
                    Instantiate(bomb, new Vector3(rdmX1, rdmY1, 0f), new Quaternion(0f, 0f, 0f, 0f));
                    Instantiate(bomb, new Vector3(rdmX2, rdmY2, 0f), new Quaternion(0f, 0f, 0f, 0f));
                    clearText.text = string.Format("ThankYouForPlaying!\n名前：{0}\nスコア：{1}", gameGodscript.playerName, gameGodscript.score);
                    StartCoroutine(Gotitle(5.0f));
                }
            }
        }
    }

    private void TALK()
    {
        talkimage.enabled = true;
        if(timer == 0)
        {
            timer = Time.time;
            i = 0;
        }
        else if(timer + 0.08f <= Time.time)
            {
                talkText.text += texts[i];
                timer = Time.time;
                i++;
            }
    }
    
    private IEnumerator Gotitle(float times)
    {
        //スコアなどの初期化
        gameGodscript.score = 0;
        gameGodscript.zanki = 3;
        gameGodscript.scene = 1;
        gameGodscript.playerName = "";
        gameGodscript.card = new List<string>();
        gameGodscript.muteki = 0f;
        gameGodscript.plusscore = 1;
        yield return new WaitForSeconds(times);
        SceneManager.LoadScene("title");
    }
}
