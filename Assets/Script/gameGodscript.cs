using System.Collections.Generic;
using Mono.Cecil.Cil;
using UnityEngine;

public class gameGodscript : MonoBehaviour
{
    public static int zanki;
    public static float muteki;
    public static int scene;
    public static int score;
    public static List<string> card;
    public static gameGodscript Instance { get; private set; }
    void Start()
    {
        zanki = 3; // zanki wo 3 ni simasu/残機を3にします
        muteki = 0f;
        scene = 1;
        score = 0;
        card = new List<string>(5);
        card.Add("B");
        card.Add("O");
        card.Add("M");
        card.Add("B");
        card.Add("");
        DontDestroyOnLoad(gameObject);
    }
}
