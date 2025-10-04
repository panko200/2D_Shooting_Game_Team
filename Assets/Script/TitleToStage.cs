using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
public class TitleToStage : MonoBehaviour
{
    public void ChangeScene()
    {
        SceneManager.LoadScene("loading");
    }
}
