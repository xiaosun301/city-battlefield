using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settingPanel;
    public GameObject buttons;
    public GameObject controlExplain;
    private void Start()
    {
        CloseSettingPanel();
    }
    /// <summary>
    /// 加载下一个场景
    /// </summary>
    public void LoadNextScene()
    {
        int currentSceneIndex=SceneManager.GetActiveScene().buildIndex;
        if(currentSceneIndex==1)
        {
            SceneManager.LoadScene(2);
        }
    }
    public void ShowSettingPanel()
    {
        settingPanel.SetActive(true);
        buttons.SetActive(false);
    }
    public void CloseSettingPanel()
    {
        settingPanel.SetActive(false);
        buttons.SetActive(true);
    }
    /// <summary>
    /// 退出游戏
    /// </summary>
    public void ExitGame()
    {
        Application.Quit();
    }
    public void ShowExplain()
    {
        controlExplain.SetActive(true);
    }
    public void CloseExplain()
    {
        controlExplain.SetActive(false);
    }
}
