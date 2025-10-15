using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class player_move_script : MonoBehaviour
{
    public float player_move_speed = 5.0f;

    void Update()
    {
        // �ړ�������ۑ�����ϐ���p�ӂ���
        Vector2 moveDirection = Vector2.zero;

        // ��L�[��������Ă�����AY������1��������
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            moveDirection.y += 1;
        }

        // ���L�[��������Ă�����AY������-1��������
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

        if (Input.GetKey(KeyCode.Q))
        {
            if (card_action("B", "O", "M", "B", ""))
            {
                GameObject[] objs = GameObject.FindGameObjectsWithTag("Enemy");
                GameObject obj = GameObject.FindWithTag("boss");
                for (int i = 0; i <= objs.Length; i++)
                {
                    Destroy(objs[i]);
                }
                if (obj)
                {
                    int hp = boss_move.HP;
                    hp -= 30;
                    boss_move.HP = hp;
                }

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
    
    bool card_action(string a,string b, string c, string d, string e)
    {
        List<string> mycard = gameGodscript.card;
        if (mycard.Contains(a))
        {
            if (mycard.Contains(b))
            {
                if (mycard.Contains(c))
                {
                    if (mycard.Contains(d))
                    {
                        if (mycard.Contains(e))
                        {
                            mycard.Remove(a);
                            mycard.Remove(b);
                            mycard.Remove(c);
                            mycard.Remove(d);
                            mycard.Remove(e);
                            gameGodscript.card = mycard;
                            return true;
                        }
                    }
                }
            }
        }
        return false;
    }
}