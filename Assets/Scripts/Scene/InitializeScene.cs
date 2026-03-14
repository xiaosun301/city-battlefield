using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InitializeScene : MonoBehaviour
{
    private float waitTime=1.5f;
   //游戏启动时，只运行一次
    //强制最先加载索引0的场景
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void StartScene0()
    {
        int currentSceneIndex=SceneManager.GetActiveScene().buildIndex;
        if(currentSceneIndex!=0)
        {
            SceneManager.LoadScene(0);
        }
        if(SceneManager.GetActiveScene().buildIndex==0)
        {
            
        }
    }
}
