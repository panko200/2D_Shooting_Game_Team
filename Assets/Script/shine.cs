using UnityEngine;

public class shine : MonoBehaviour
{
    private float now_Timer = 0.0f;
    public float death_timer = 0.8f;

    // Update is called once per frame
    void Update()
    {
        now_Timer += Time.deltaTime;
        if(now_Timer >= death_timer)
        {
            Destroy(gameObject);
        }
    }
}
