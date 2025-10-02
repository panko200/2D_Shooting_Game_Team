using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements.Experimental;

public class enemy_summon : MonoBehaviour
{
    public GameObject ufo_0; //�e�̃v���n�u
    public Transform summon_init_position;
    public float SummonRate = 1.0f; //���ˊԊu
    private float nextSummonTime = 0f;
    public int maxEnemy = 5;
    public int minEnemy = 1;
    void Update()
    {
        if (Time.time >= nextSummonTime)
        {
            for (int value = 1; value <= Random.Range(minEnemy, maxEnemy); value++)
            {
                float x = Random.Range(-10f, 10f);
                ufo_summon(x);
            }
            nextSummonTime = Time.time + SummonRate + Random.Range(-0.5f,0.5f);
        }
    }

    // Update is called once per frame
    void ufo_summon(float Xrandom)
    {
        //�e�𐶐�����
        Instantiate(ufo_0, new Vector3 (Xrandom,5.0f,0f), summon_init_position.rotation);
    }
}
