using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using WaveSystem;

public class EnemyFSM : MonoBehaviour
{
    [Header("敌人参数")]
    [Tooltip("敌人参数ScriptableObject")]
    public EnemyParameter enemyParameter;

    [Header("调试信息")]
    [Tooltip("当前状态，用于调试和外部访问")]
    public StateType currentStateType;//当前状态,enum
    /// <summary>
    /// 当前正在执行的状态
    /// 接口实现多态
    /// </summary>
    private IState currentState;
    /// <summary>
    /// 枚举类型映射实例
    /// 便于查找和状态切换
    /// </summary>
    private Dictionary<StateType,IState> statesDic=new Dictionary<StateType, IState>();

    private Transform enemyTransform;//敌人引用
    private Transform playerTransform;//玩家引用
    /// <summary>
    /// unity导航网格代理组件
    /// 自动寻路，方向判断目标追踪
    /// </summary>
    private NavMeshAgent navMeshAgent;
    /// <summary>
    /// 距离更新计时器
    /// </summary>
    private float distanceUpdateTimer;

    /// <summary>
    /// 距离间隔更新常量
    /// 每0.1s更新玩家距离
    /// </summary>
    private const float distanceUpdateInterval=0.1f;
    public Transform GetEnemyTransform()=>enemyTransform;
    public Transform GetPlayerTransform()=>playerTransform;
    /// <summary>
    /// 获取导航代理组件
    /// </summary>
    /// <returns></returns>
    public NavMeshAgent GetNavMeshAgent()=>navMeshAgent;
    //获取玩与玩家距离，只读
    public float currentPlayerDistance=>enemyParameter.diastanceFromPlayer;

    [Header("波次集成")]
    [Tooltip("波次扩展组件引用")]
    public EnemyFSM_Extension waveExtension;

    void Start()
    {
        playerTransform=GameObject.FindWithTag("Player").transform;
        InitializeComponents();//初始化组件
        RegisterStates();//注册所有可能状态
        InitializeEnemyParameters();//初始化敌人参数
        TransitionState(StateType.Idle);//默认为空闲状态
    }

    void Update()
    {
        UpdateEnemtToPlayerDistance();//计算玩家到敌人间的距离
        currentState.OnUpdate();
    }
    private void InitializeComponents()
    {
        enemyTransform=transform;
        if(enemyParameter==null)
        {
            Debug.LogError("缺少EnemyParameter组件");
            enabled=false;
            return;
        }
        enemyParameter.animator=GetComponent<Animator>();
        navMeshAgent=GetComponent<NavMeshAgent>();
        if(navMeshAgent==null)
        {
            Debug.LogError("缺少NavMeshAgent组件");
            enabled=false;
            return;
            
        }
        navMeshAgent.speed=enemyParameter.moveSpeed;
        GameObject playerObj=GameObject.FindWithTag("Player");

        //获取波次扩展组件
        waveExtension = GetComponent<EnemyFSM_Extension>();
    if (waveExtension == null)
    {
        // 如果不存在，可以动态添加
        waveExtension = gameObject.AddComponent<EnemyFSM_Extension>();
        
    }
    }
    /// <summary>
    /// 创建并注册所有状态实例
    /// </summary>
    private void RegisterStates()
    {
        //重置状态，清空字典
        statesDic.Clear();
        //注册所用映射
        statesDic.Add(StateType.Idle,new IdleState(this));
        statesDic.Add(StateType.Patrol,new PatrolState(this));
        statesDic.Add(StateType.React,new ReactState(this));
        statesDic.Add(StateType.Chase,new ChaseState(this));
        statesDic.Add(StateType.Attack,new AttackState(this));
        statesDic.Add(StateType.Hurt,new HurtState(this));
        statesDic.Add(StateType.Death,new DeathState(this));
    }
    private void InitializeEnemyParameters()
    {
        enemyParameter.currentHP=100;
        enemyParameter.maxHP=100;
        //初始化敌人信息
        //限制血量为零或者为负的情况
        enemyParameter.currentHP=Mathf.Max(1,enemyParameter.currentHP);
        enemyParameter.maxHP=Mathf.Max(1,enemyParameter.maxHP);
        //保证能够正常移动
        enemyParameter.moveSpeed=Mathf.Max(1,enemyParameter.moveSpeed);
        if(enemyParameter.IdleTime<=0)enemyParameter.IdleTime=2f;//静止时间
        if(enemyParameter.patrolDistance<=0)enemyParameter.patrolDistance=20f;//巡逻距离
        if(enemyParameter.HatredAreaRadius<=0)enemyParameter.HatredAreaRadius=10;//仇恨半径
    }
    public void TransitionState(StateType state)
    {
        if(!statesDic.ContainsKey(state))
        {
            Debug.LogError($"状态{state}不在字典中");
            return;
        }
        if(currentState!=null)
        {
            currentState.OnExit();//退出当前状态的执行
            SafeStopAgent();
        }
        currentState=statesDic[state];//更新当前状态的执行逻辑
        currentStateType=state;//更新当前状态
        currentState.OnEnter();//启用当前执行状态

        if (state == StateType.Death && waveExtension != null)
        {
            // 延迟通知，确保状态切换完成
         StartCoroutine(DelayedDeathRegistration());
        }
    }
    private void UpdateEnemtToPlayerDistance()
    {
        //避免每帧检测距离，减小开销
        distanceUpdateTimer+=Time.deltaTime;
        if(distanceUpdateTimer>=distanceUpdateInterval)
        {
            //计算敌人到玩家间的距离
            enemyParameter.diastanceFromPlayer=Vector3.Distance(enemyTransform.position,playerTransform.position);
            distanceUpdateTimer=0f;//重置计时器
        }
    }
    /// <summary>
    /// 转向
    /// </summary>
    public void TurnToPlayer()
    {
        // 空引用检查
        if (playerTransform == null) return;
        
        // 计算从敌人指向玩家的方向向量
        Vector3 targetDirection = playerTransform.position - enemyTransform.position;
        
        // 微小距离检查：避免在极近距离时产生无效旋转
        if (targetDirection.sqrMagnitude < 0.001f) return;
        
        // 将方向向量转换为旋转四元数
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        
        // 锁定X和Z轴旋转，只保留Y轴（水平方向）旋转
        // 防止敌人倾斜或翻转
        targetRotation = Quaternion.Euler(0f, targetRotation.eulerAngles.y, 0f);
        
        // 使用球面线性插值实现平滑旋转
        // TurnToSmoothTime参数控制旋转速度
        enemyTransform.rotation = Quaternion.Slerp(
            enemyTransform.rotation, 
            targetRotation, 
            enemyParameter.turnSmoothTime*Time.deltaTime);
    }
    /// <summary>
    /// 导航组件开关：启用或禁用NavMeshAgent
    /// 用于在特定状态（如死亡、受伤）停止导航
    /// </summary>
    public void EnableNavMeshAgent(bool istrue)
    {
        if(navMeshAgent==null)return;
        if(istrue)
        {
            // 启用导航代理
            navMeshAgent.enabled = true;
            // 确保代理在导航网格上
            if(navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.isStopped = false;
            }
        }
        else
        {
            // 先停止移动，再禁用 - 顺序很重要！
            if(navMeshAgent.isOnNavMesh && navMeshAgent.isActiveAndEnabled)
            {
                navMeshAgent.isStopped = true;
            }
            // 短暂延迟后再禁用，确保停止命令已处理
            StartCoroutine(DisableNavMeshAgentDelayed());
        }
        
    }
    /// <summary>
/// 延迟禁用NavMeshAgent，确保停止命令先执行
/// </summary>
private IEnumerator DisableNavMeshAgentDelayed()
{
    yield return new WaitForEndOfFrame();
    navMeshAgent.enabled = false;
}
/// <summary>
/// 安全地停止NavMeshAgent
/// </summary>
public void SafeStopAgent()
{
    if(navMeshAgent == null) return;
    
    if(navMeshAgent.isOnNavMesh && navMeshAgent.isActiveAndEnabled)
    {
        navMeshAgent.isStopped = true;
    }
}

/// <summary>
/// 安全地恢复NavMeshAgent移动
/// </summary>
public void SafeResumeAgent()
{
    if(navMeshAgent == null) return;
    
    if(!navMeshAgent.isActiveAndEnabled)
    {
        navMeshAgent.enabled = true;
    }
    
    if(navMeshAgent.isOnNavMesh)
    {
        navMeshAgent.isStopped = false;
    }
}
     // ========== 调试和可视化方法 ==========
    
    /// <summary>
    /// Unity编辑器调试绘制方法
    /// 在Scene视图中显示敌人的状态和感知范围
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // 空引用检查
        if (enemyParameter == null) return;
        
        // 设置Gizmo颜色为黄色（仇恨区域）
        Gizmos.color = Color.yellow;
        
        // 绘制仇恨区域线框球体
        Gizmos.DrawWireSphere(transform.position, enemyParameter.HatredAreaRadius);
        
        // 在Unity编辑器中显示状态标签
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(
            transform.position + Vector3.up * 2.5f, 
            $"状态: {currentStateType}\n距离: {enemyParameter.diastanceFromPlayer:F1}m\n生命: {enemyParameter.currentHP}/{enemyParameter.maxHP}",
            new GUIStyle() { 
                normal = { textColor = Color.white },
                fontStyle = FontStyle.Bold
            }
        );
        #endif
    }
    
    /// <summary>
    /// 获取当前状态实例（调试用途）
    /// </summary>
    /// <returns>当前状态对象</returns>
    public IState GetCurrentState() => currentState;
    //事件延迟触发
    private System.Collections.IEnumerator DelayedDeathRegistration()
    {
        yield return new WaitForSeconds(0.1f);
        if (waveExtension != null)
        {
            waveExtension.RegisterDeath();
        }
    }
    
}


