using System.Collections.Generic;
using Mono.Cecil.Cil;
using UnityEngine;

public class gameGodscript : MonoBehaviour
{
    public static int zanki;
    public static float muteki;
    public static int scene;
    public static int score;
    public static string playerName;
    public static int plusscore = 1;
    public static SortedDictionary<int, string> rankings = new SortedDictionary<int, string>();
    public static List<string> card;
    public GameObject rankingsUI;
    public static gameGodscript Instance { get; private set; }
    void Start()
    {
        zanki = 3; // zanki wo 3 ni simasu/残機を3にします
        muteki = 0f;
        scene = 1;
        score = 0;
        card = new List<string>(5);
        /*card.Add("H");
        card.Add("A");
        card.Add("R");
        card.Add("D");*/
        //card.Add("E");
        playerName = "";
        GameObject[] gameobj = GameObject.FindGameObjectsWithTag("God");
        if (gameobj.Length > 1)
        {
            Destroy(this.gameObject);
            return;
        }
        else DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(GameObject.FindWithTag("Ranking") != null)
            {
                Destroy(GameObject.FindWithTag("Ranking"));
            }
            else
            {
                Instantiate(rankingsUI, new Vector3(-7f, 0f, -8f), Quaternion.identity);
            }
        }
    }
}
