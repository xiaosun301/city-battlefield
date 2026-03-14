using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHPUI : MonoBehaviour
{
    [Tooltip("玩家血量数字")]
    public TextMeshProUGUI playerHPText;
    [Tooltip("玩家血量进度条")]
    public Slider playerHPSlider;
    [Tooltip("玩家血量脚本引用")]
    public PlayerHP playerHP;//玩家血量脚本引用
    [Tooltip("血量恢复速度")]
    public float ReHPspeed=10f;//血量恢复速度

    void Update()
    {
        UpdateHPUI(playerHP.GetCurrentHealth());
    }
    
    private void UpdateHPUI(int currentHP)
    {
        //Debug.Log("PlayerHPUI" + currentHP);
        int currentSliderValue = (int)playerHPSlider.value;
        if (currentSliderValue == currentHP) return;//UIHP值与当前血量相等则不更新
        if (currentSliderValue < currentHP)
        {
            currentSliderValue += (int)ReHPspeed;
            currentSliderValue = Mathf.Min(currentSliderValue, currentHP);//防止超过当前血量
        }
        else
        {
            currentSliderValue -= (int)ReHPspeed;
            currentSliderValue = Mathf.Max(currentSliderValue, currentHP);//防止低于当前血量
        }
        playerHPSlider.value = currentSliderValue;
        playerHPText.text = currentSliderValue.ToString();
    }
}
