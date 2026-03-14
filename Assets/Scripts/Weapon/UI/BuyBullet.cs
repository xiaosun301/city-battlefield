using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyBullet : MonoBehaviour
{
    public Slider buyslider;
    public TextMeshProUGUI buyNum;
    private float buyMoney;
    [Tooltip("可禁用武器操作")]
    public WeaponManager currentWeapon;
    [Tooltip("购买成功弹窗")]
    public GameObject HintPanenl;

    void Start()
    {
        buyslider.value=0;
    }
    void Update()
    {
        UpdateText();
    } 
    private void UpdateText()
    {
        buyNum.text=buyslider.value.ToString();
    }
    public void AddNum()
    {
        if(buyslider.value>0)
        {
            buyslider.value+=1;
        }
    }
    public void JianNum()
    {
        if(buyslider.value<600)
        {
            buyslider.value-=1;
        }
    }
    public void MakeBulletNum()
    {
        buyMoney=buyslider.value*5;
        Bank.Instance.ReduceMoney(buyMoney);
        currentWeapon.GetCarriedWeapon().BuyBulled((int)buyslider.value);
        ShowHintPanel();

    }
    public void ShowHintPanel()
    {
        Debug.Log("调用ShowHintPanel");
        HintPanenl.SetActive(true);
    }
    public void CloseHintPanel()
    {
        Debug.Log("调用CloseHintPanel");
        HintPanenl.SetActive(false);
    }
}
