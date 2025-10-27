using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

public class player_move_script : MonoBehaviour
{
    public float player_move_speed = 5.0f;

    public GameObject shine_bomb;
    public GameObject barrier;
    public GameObject bullet;

    public GameObject muteki_effect;

    public AudioClip bombsound;
    public AudioClip hukkatusound;
    private AudioSource audioSource;

    public GameObject boss;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(hukkatusound);
    }
    void Update()
    {
        if (gameGodscript.muteki + 3.0f <= Time.time)
        {
            muteki_effect.SetActive(false);
        }
        else
        {
            muteki_effect.SetActive(true);
        }

        // プレイヤーの移動処理
        Vector2 moveDirection = Vector2.zero;

        // 上方向の入力を受け取る
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            moveDirection.y += 1;
        }

        // 下方向の入力を受け取る
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            moveDirection.y -= 1;
        }

        // ���L�[��������Ă�����AX������-1��������
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            moveDirection.x -= 1;
        }

        // �E�L�[��������Ă�����AX������1��������
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            moveDirection.x += 1;
        }

        // moveDirection.normalized �Ŏ΂߈ړ��ł��������ς��Ȃ��悤�ɂ���
        // ���ꂪ�Ȃ��Ǝ΂߈ړ�������1.4�{�����Ȃ��Ă��܂�
        transform.Translate(moveDirection.normalized * player_move_speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Q))    //cardAction
        {
            if (card_action("B", "O", "M", "B"))    //BOMB action
            {
                GameObject[] objs = GameObject.FindGameObjectsWithTag("Enemy");
                GameObject obj = GameObject.FindWithTag("boss");
                for (int i = 0; i < objs.Length; i++)
                {
                    Instantiate(shine_bomb, objs[i].transform.position, objs[i].transform.rotation);
                    Destroy(objs[i]);
                    audioSource.PlayOneShot(bombsound);
                }
                if (obj)
                {
                    Instantiate(shine_bomb, obj.transform.position, obj.transform.rotation);
                    int hp = boss_move.HP;
                    hp -= 30;
                    boss_move.HP = hp;
                    audioSource.PlayOneShot(bombsound);
                }
            }
            else if (card_action("G", "U", "A", "R", "D"))  //GUARD action
            {
                Instantiate(barrier, gameObject.transform.position, gameObject.transform.rotation);
            }
            else if (card_action("L", "I", "F", "E"))   //LIFE action
            {
                int life = gameGodscript.zanki;
                life += 2;
                gameGodscript.zanki = life;
            }
            else if (card_action("S", "K", "I", "P"))   //SKIP action
            {
                int skip_scene = gameGodscript.scene;
                skip_scene++;
                gameGodscript.scene = skip_scene;
                SceneManager.LoadScene($"load{gameGodscript.scene}");
            }
            else if (card_action("S", "P", "E", "E", "D"))  //SPEED action
            {
                player_move_speed += 2.0f;
            }
            else if (card_action("F", "I", "R", "E"))   //FIRE action
            {
                Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation);
            }
            else if (card_action("S", "C", "O", "R", "E"))
            {  //SCORE action
                int scores = gameGodscript.score;
                scores *= 3 + gameGodscript.plusscore;
                gameGodscript.score = scores;
            }
            else if (card_action("B", "A", "C", "K"))   //BACK action
            {
                gameGodscript.scene -= 1;
                SceneManager.LoadScene($"load{gameGodscript.scene}");
            }
            else if (card_action("S", "T", "A", "R"))   //STAR action
            {
                gameGodscript.muteki = Time.time + 2.0f;
            }
            else if(card_action("H","A","R","D")) //HARD action
            {
                gameGodscript.zanki = 0;
                gameGodscript.plusscore = 2;
            }
        }
        // card removed by key
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            List<string> card_rm_list = gameGodscript.card;
            card_rm_list.RemoveAt(0);
            gameGodscript.card = card_rm_list;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            List<string> card_rm_list = gameGodscript.card;
            card_rm_list.RemoveAt(1);
            gameGodscript.card = card_rm_list;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            List<string> card_rm_list = gameGodscript.card;
            card_rm_list.RemoveAt(2);
            gameGodscript.card = card_rm_list;
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            List<string> card_rm_list = gameGodscript.card;
            card_rm_list.RemoveAt(3);
            gameGodscript.card = card_rm_list;
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            List<string> card_rm_list = gameGodscript.card;
            card_rm_list.RemoveAt(4);
            gameGodscript.card = card_rm_list;
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            List<string> card_rm_list = gameGodscript.card;
            card_rm_list.RemoveAt(5);
            gameGodscript.card = card_rm_list;
        }
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "word" && gameGodscript.card.Count <= 5)
        {
            string cardName = other.gameObject.name;
            cardName = cardName.Replace("(Clone)", "");
            List<string> cards = gameGodscript.card;
            cards.Add(cardName);
            gameGodscript.card = cards;
            Destroy(other.gameObject);
        }
    }

    bool card_action(params string[] requiredCards)
    {
        List<string> mycard = gameGodscript.card;
        
        // 全ての必要なカードが手札に含まれているかチェック
        foreach (string card in requiredCards)
        {
            // 1枚でも足りなければ false
            if (!mycard.Contains(card))
            {
                return false;
            }
        }

        // 全て揃っていた場合、カードを消費 (1枚ずつ削除)
        foreach (string card in requiredCards)
        {
            mycard.Remove(card);
        }
        
        // GameGodScript.card は参照型なので再代入は不要だが、コードの明確性のために記述する
        // gameManager.card = mycard; 
        
        return true;
    }
}