using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopManage : MonoBehaviour
{
    public static ShopManage Instance;
    private bool inShop=false;
    private Slider bulletSlider;
    

    void Awake()
    {
        Instance=this;
        
    }
    void Update()
    {
        InputKey();
    }
    private void InputKey()
    {
        bool getT=Input.GetKeyDown(KeyCode.H);
        if(getT)
        {
            if(!inShop)
            {
                ShowShopUI();//打开商店面板
            }
            else if(inShop)
            {
                CloseShopUI();//关闭商店面板
            }
        }
    }
    private void ShowShopUI()
    {
        UIManage.Instance.ShopPanel.SetActive(true);
        UIManage.Instance.ShopPanel.GetComponentInChildren<Slider>().value=0;;
        
        inShop=true;
        PauseTime();
    }
    private void CloseShopUI()
    {
        UIManage.Instance.ShopPanel.SetActive(false);
        inShop=false;
        KeepTime();
    }
    /// <summary>
    /// 暂停游戏，解锁鼠标
    /// </summary>
    public void PauseTime()
    {
        Time.timeScale=0f;
        Cursor.visible = true;//显示鼠标
        Cursor.lockState = CursorLockMode.None;//解锁鼠标
        UIManage.Instance.weaponManager.enabled=false;
    }
    /// <summary>
    /// 继续游戏
    /// </summary>
    public void KeepTime()
    {
        Time.timeScale = 1f;
        Cursor.visible = false;//隐藏鼠标
        Cursor.lockState = CursorLockMode.Locked;//锁定鼠标
        UIManage.Instance.weaponManager.enabled=true;
    }
}
