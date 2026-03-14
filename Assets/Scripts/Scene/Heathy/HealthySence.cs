using System.Collections;
using System.Collections.Generic;
using Boo.Lang.Compiler.TypeSystem.Services;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthySence : MonoBehaviour
{
    private int currentSceneIndex;

    private void Start()
    {
        StartCoroutine(LoadNextScene());
    }
    IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(1.5f);
        currentSceneIndex=SceneManager.GetActiveScene().buildIndex;
        if(currentSceneIndex==0)
        {
            SceneManager.LoadScene(currentSceneIndex+1);
        }
    }


}
