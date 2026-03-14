using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class WeaponUI : MonoBehaviour
{
    [Tooltip("武器数据")]
    public WeaponData weaponData;
    [Tooltip("武器面板")]
    public GameObject weaponUIPanel;
    [Tooltip("武器Img")]
    public Image gunImg;
    [Tooltip("武器名字")]
    public TextMeshProUGUI gunNameTMP;
    [Tooltip("当前子弹数目")]
    public TextMeshProUGUI currentBulletNumTMP;
    [Tooltip("备用子弹数量")]
    public TextMeshProUGUI maxAmmoBulletNumTmp;

    void Start()
    {
        //HideWeaponPanel();
        //ShowWeaponPanel();
    }

    public void UpdateWeaponUIPanel(string gunName)
    {
        Debug.Log("UpdateWeaponUIPanel被调用");
        if (gunName == null)
            Debug.Log("gunName为空");
        else
            Debug.Log(gunName);
            foreach (var gundata in weaponData.GunDataList)
            {
                if (gunName.Equals(gundata.name))
            {
                Debug.Log("匹配成功" + gunName);
                    gunNameTMP.text = gunName;
                    gunImg.sprite = gundata.GunSprite;
                    ShowWeaponPanel();
                    break;
                }
            }
    }
    public void UpdateBulletText(int currentBullet,int maxAmmoBullet)
    {
        currentBulletNumTMP.text = currentBullet.ToString();
        maxAmmoBulletNumTmp.text = maxAmmoBullet.ToString();
    }
    public void ShowWeaponPanel()
    {
        weaponUIPanel.SetActive(true);
    }
    public void HideWeaponPanel()
    {
        weaponUIPanel.SetActive(false);
    }
}
