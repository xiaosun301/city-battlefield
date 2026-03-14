using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class EnemyLifebar : MonoBehaviour
{
    public Image foreground;
    private Transform playerTransform;
    public GameObject lifebarCanvas;
    void Start()
    {
        playerTransform=GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        //保证血条始终朝向玩家
        transform.rotation=Quaternion.LookRotation(playerTransform.position-transform.position);
    }
    
    public void UpdateHPBar(float currentHp,float maxHP)
    {
        Debug.Log($"EnemyLifebar: UpdateHPBar: currentHp={currentHp}, maxHP={maxHP}");
        //血条填充范围
        //foreground.fillAmount=currentHp/maxHP;
        // 计算填充值
        float fillAmount = currentHp / maxHP;
        Debug.Log($"Calculated fill amount: {fillAmount}");
        
        // 确保填充值在合理范围内
        fillAmount = Mathf.Clamp01(fillAmount);
        
        // 更新血条
        foreground.fillAmount = fillAmount;
        Debug.Log($"Set foreground fillAmount to: {foreground.fillAmount}");
    }
    /// <summary>
    /// 该对象死亡，隐藏UI血条
    /// </summary>
    public void DisableBarUI()
    {
        lifebarCanvas.SetActive(false);
    }
}
