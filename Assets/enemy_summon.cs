using UnityEngine;

public class enemy_summon : MonoBehaviour
{
    public GameObject ufo_0; //�e�̃v���n�u
    public Transform init_position;
    public float SummonRate = 3.0f; //���ˊԊu
    private float nextSummonTime = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (Time.time == nextSummonTime)
        {
            float Xposition = Random.Range(0.0f,5.0f);
            ufo_summon(Xposition);
            nextSummonTime = Time.time + SummonRate;
        }
    }

    // Update is called once per frame
    void ufo_summon(float Xposition)
    {
        //�e�𐶐�����
        Instantiate(ufo_0, new Vector3 (Xposition, 5.0f, 0.0f), init_position.rotation);
    }
}
