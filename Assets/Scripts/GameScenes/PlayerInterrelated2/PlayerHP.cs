using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
 * 角色生命系统
 */
public class PlayerHP : MonoBehaviour
{
    
    public  int CurrentHealth=10; // 当前血量

    public  int MaxHealth = 100; // 最大血量

    public Image BloodSplatterImage; // 受伤血迹图片


    [Header("回血设置")]
    [Tooltip("开始回血所需时间")]
    public float BeginRecoveryTime = 5f;     // 开始回血所需时间
    [Tooltip("每次回血量")]
    public float BreatheRecoverySpeed = 2f;  // 每次回血量
    [Tooltip("回血间隔时间")]
    public float RecoveryInterval = 2f;      // 回血间隔
    //private float timer;
    private float recoveryCooldown;
    
    private float timer; // 呼吸回血计时器

    public int GetCurrentHealth() => CurrentHealth;
    public int GetMaxHealth() => MaxHealth;
    
    void Start()
    {
        CurrentHealth = MaxHealth;
        BloodSplatterImage.enabled = false;
    }
    
    // void FixedUpdate()
    // {
        
    //     timer += Time.deltaTime;
    //     //Debug.Log("PlayerHP" + CurrentHealth+"   timer   "+timer+"   BeginRecoveryTime  "+BeginRecoveryTime);
    //     // 脱战后一段时间开始回血
    //     if (timer >= BeginRecoveryTime)
    //     {
    //         //Debug.Log("Int");
    //         BreatheRecovery();
    //     }
    //     // 血量小于50%时屏幕出现血迹
    //     BloodSplatterImage.enabled = CurrentHealth <= MaxHealth * 0.5f;
    // }
    void Update() // 使用 Update 而不是 FixedUpdate
    {
        timer += Time.deltaTime;
        recoveryCooldown += Time.deltaTime;
        
        // 脱战后一段时间开始回血，并且间隔时间到了
        if (timer >= BeginRecoveryTime && recoveryCooldown >= RecoveryInterval)
        {
            BreatheRecovery();
            recoveryCooldown = 0f;
        }
        
        // 血量小于50%时屏幕出现血迹
        BloodSplatterImage.enabled = CurrentHealth <= MaxHealth * 0.5f;
    }
    // 受到伤害
    public void TakeDamage(int damageValue)
    {
        Debug.Log("调用玩家TakeDamage: "+damageValue);
        // 重置计数器
        timer = 0;
        // 扣除生命值
        CurrentHealth -= damageValue;
        if (CurrentHealth <= 0)
        {
            // 触发死亡
            Debug.Log("玩家死亡");
        }
    }

    // 增加生命值
    public void AddHealth(float addValue)
    {
        CurrentHealth += (int) addValue;
        if (CurrentHealth > MaxHealth)
        {
            CurrentHealth = MaxHealth;
        }
        //Debug.Log("调用AddHealth");
    }

    // 呼吸回血
    private void BreatheRecovery()
    {
        //Debug.Log("调用BreatheRecovery");
        if (CurrentHealth >= MaxHealth) return;
        AddHealth(BreatheRecoverySpeed );
    }
    
}
