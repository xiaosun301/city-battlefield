using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 武器提示
/// </summary>
public class PickWeapons : MonoBehaviour
{
    [Tooltip("武器数据")]
    public WeaponData weaponData;
    [Tooltip("武器提示面板")]
    public GameObject weaponHintPanel;
    [Tooltip("提示文字")]
    public TextMeshProUGUI weaponHintText;
    [Tooltip("武器图片")]
    public Image weaponHintImg;

    public static string hintText = "按 F 拾取武器 ";

    void Start()
    {
        HideWeaponHintPanel();
    }

    public void UpdeteWeaponHintPanel(GunTypes guntype)
    {
        //string hinttext=
        foreach (var weapon in weaponData.GunDataList)
        {
            if (weapon.name.Equals(guntype.gunName))
            {
                weaponHintText.text = hintText+guntype.gunName;//更新提示枪的名字
                weaponHintImg.sprite = weapon.GunSprite;//更新提示枪的Sprite
                ShowWeaponHintPanel();
                break;
            }
        }

    }
    public void HideWeaponHintPanel()
    {
        weaponHintPanel.SetActive(false);
    }
    public void ShowWeaponHintPanel()
    {
        weaponHintPanel.SetActive(true);
    }
}
