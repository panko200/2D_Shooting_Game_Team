using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class enemy_summon : MonoBehaviour
{
    public GameObject enemy; //�e�̃v���n�u
    public GameObject boss;
    public Transform summon_init_position;
    public float SummonRate = 1.0f; //���ˊԊu
    private float nextSummonTime = 0f;
    public int maxEnemy = 5;
    public int minEnemy = 1;
    private bool boss_summon = false;

    private float Times = loading.timing;

    public Slider slider;
    void Update()
    {
        if ((Time.time - Times) >= nextSummonTime && (Time.time - Times) < 30.0f)
        {
            slider.gameObject.SetActive(false);
            for (int value = 1; value <= Random.Range(minEnemy, maxEnemy + 1); value++)
            {
                float x = Random.Range(-10f, 10f);
                enemy_summmon(enemy, x);
            }
            nextSummonTime = Time.time - Times + SummonRate + Random.Range(-0.5f, 0.5f);
        }
        else if ((Time.time - Times) >= 30.0f && boss_summon == false)
        {
            enemy_summmon(boss, 0.0f);
            if (gameGodscript.scene == 1)
            {
                int hitpoint = 30;
                boss_move.HP = hitpoint;
            }
            else if (gameGodscript.scene == 2)
            {
                int hitpoint = 50;
                boss_move.HP = hitpoint;
            }
            else if (gameGodscript.scene == 3)
            {
                int hitpoint = 100;
                boss_move.HP = hitpoint;
            }
            slider.maxValue = boss_move.HP;
            slider.value = boss_move.HP;
            boss_summon = true;
            slider.gameObject.SetActive(true);
        }
        else if(boss_summon == true)
        {
            slider.value = boss_move.HP;
        }
    }

    // Update is called once per frame
    void enemy_summmon(GameObject monsters, float Xrandom)
    {
        //�e�𐶐�����
        Instantiate(monsters, new Vector3 (Xrandom,5.0f,0f), summon_init_position.rotation);
    }
}
