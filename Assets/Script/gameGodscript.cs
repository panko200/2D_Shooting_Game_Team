using System.Collections.Generic;
using UnityEngine;
using System.Linq; // List.Clear() を使うために using System.Linq; は不要ですが、念のため

public class gameGodscript : MonoBehaviour
{
    // 静的変数
    public static int zanki;
    public static float muteki;
    public static int scene;
    public static int score;
    public static string playerName;
    public static int plusscore = 1;
    public static SortedDictionary<int, string> rankings = new SortedDictionary<int, string>();
    public static List<string> card;
    
    // インスペクターで設定する変数
    public GameObject rankingsUI;
    public GameObject playerPrefab; // プレイヤーのPrefabを設定
    
    // シングルトンパターン（シーンを跨いでこのオブジェクトを維持する）
    public static gameGodscript Instance { get; private set; }

    void Awake()
    {
        // シングルトンの初期化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // 初期化処理
        zanki = 3; 
        muteki = 0f;
        scene = 1;
        score = 0;
        
        // Listの初期化には new List<string>() を使います
        // new List<string>(5) は「容量5の空のリスト」を作成しますが、要素はまだありません
        card = new List<string>(); 
        
        playerName = "";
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
                // Instantiate の回転は Quaternion.identity が推奨されます
                Instantiate(rankingsUI, new Vector3(-7f, 0f, -8f), Quaternion.identity);
            }
        }
    }
    
    // --- プレイヤーダメージ・復活処理 (enemy_bullets_action.cs から呼ばれる) ---
    
    // ダメージ処理を実行し、残機を減らす。ゲームオーバーなら true を返す
    public static bool ApplyDamage()
    {
        zanki--;
        
        if (zanki < 0)
        {
            return true; // ゲームオーバー
        }
        else
        {
            return false; // 復活が必要
        }
    }

    // プレイヤーを復活させる
    public static void RespawnPlayer()
    {
        // 静的メソッドから非静的変数 (playerPrefab) にアクセスするため Instance 経由で呼び出す
        if (Instance != null && Instance.playerPrefab != null)
        {
            // プレイヤーを初期位置 (0, -3, 0) に生成
            Instantiate(Instance.playerPrefab, new Vector3(0f, -3f, 0f), Quaternion.identity);
            
            // 無敵時間を設定 (現在時刻から 3.0 秒後まで無敵)
            muteki = Time.time + 3.0f; 
        }
    }
}