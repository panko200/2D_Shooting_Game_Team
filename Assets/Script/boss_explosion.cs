using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class boss_explosion : MonoBehaviour
{
    public AudioClip bosshitsound;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(bosshitsound);
        StartCoroutine(LoadMove(2.5f));
    }

    
    private IEnumerator LoadMove(float delayTime)
    {
        Debug.Log("ローディング画面での待機を開始します。");
        yield return new WaitForSeconds(delayTime);
        // Stage1へ遷移
        SceneManager.LoadScene($"load{gameGodscript.scene}");
    }
}
