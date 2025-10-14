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
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "word")
        {
            for (char i='a'; i <= 'z'; i++)
            {
                string cardName = i.ToString();
                if (other.gameObject.name == cardName)
                {
                    List<string> cards = gameGodscript.card;
                    cards.Add(cardName);
                    gameGodscript.card = cards;
                    Destroy(other.gameObject);
                    return;
                }
            }
        }
    }
}