using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;
    public  bool IsGamePaused = false;
    public GameObject pauseMenuUI;
    void Awake()
    {
        Instance=this;
    }
    private void Start()
    {
        KeepGame();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!IsGamePaused)
            {
                PauseGame();
            }
            else
            {
                KeepGame();
            }
                
        }
    }

    public void PauseGame()
    {
        IsGamePaused = true;
        pauseMenuUI.SetActive(true);
        Time.timeScale=0f;
        Cursor.visible = true;//显示鼠标
        Cursor.lockState = CursorLockMode.None;//解锁鼠标
        UIManage.Instance.weaponManager.enabled=false;
        Debug.Log(Time.timeScale);
        
    }

    public void KeepGame()
    {
        IsGamePaused = false;
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;//隐藏鼠标
        Cursor.lockState = CursorLockMode.Locked;//锁定鼠标
        UIManage.Instance.weaponManager.enabled=true;
    }
    public void ReStartGame()
    {
        // 恢复时间尺度，确保游戏不会在暂停状态下重新开始
        Time.timeScale = 1f;
        // 获取当前场景名称并重新加载
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);

        // 重置暂停状态
        IsGamePaused = false;
    }
}
