using System;
using UnityEngine;

[Serializable]
public class EnemyParameter 
{
    [Tooltip("当前血量")]
    public int currentHP;
    [Tooltip("最大血量")]
    public int maxHP;
    [Tooltip("高度")]
    public float Height;
    public float moveSpeed;
    [Tooltip("原地空闲时间")]
    public float IdleTime;
    [Tooltip("巡逻移动距离")]
    public float patrolDistance;
    [Tooltip("巡逻时间上限")]
    public float patrolMaxTime;
    [Tooltip("仇恨半径")]
    public float HatredAreaRadius;
    [Tooltip("攻击距离")]
    public float AttackDistance;
    [Tooltip("初始位置")]
    public Transform initialPoint;
    [Tooltip("动画控制器")]
    public Animator animator;
    [Tooltip("与玩家的距离")]
    public float diastanceFromPlayer;
    [Tooltip("转向平滑参数")]
    public  float turnSmoothTime;
    [Tooltip("受伤概率")]
    public float injuryProbability;
    [Tooltip("Enemy的价值")]
    public float value;
}
