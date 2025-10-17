using UnityEngine;

public class move_background : MonoBehaviour
{
    public float speed = 1.0f;
    public float Yposition = 12;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 FirstBP = transform.position;
        FirstBP.x = 0;
        FirstBP.y = Yposition;
        transform.position = FirstBP;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 BackgroundPosition = transform.position;
        BackgroundPosition.y -= speed * Time.deltaTime;
        if (BackgroundPosition.y <= -1 * Yposition)
        {
            BackgroundPosition.y = Yposition;
        }
        transform.position = BackgroundPosition;
    }
}
