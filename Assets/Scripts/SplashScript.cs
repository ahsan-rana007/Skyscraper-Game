using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashScript : MonoBehaviour
{
    public Text loadingText;
    void Start()
    {
        StartCoroutine(LoadingDelay());
    }

   IEnumerator LoadingDelay(){
        
        loadingText.text = Random.Range(1,21).ToString();
        yield return new WaitForSeconds(1f);
        loadingText.text = Random.Range(21 ,41).ToString();
        yield return new WaitForSeconds(1f);
        loadingText.text = Random.Range(41 ,61).ToString();
        yield return new WaitForSeconds(1f);
        loadingText.text = Random.Range(61,81).ToString();
        yield return new WaitForSeconds(1f);
        loadingText.text = Random.Range(81,101).ToString();
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(1);

   }
}
