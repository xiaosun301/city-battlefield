using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class IdleState : IState
{
    private EnemyFSM stateManager;
    
    private EnemyParameter enemyParameter;
    private float time;//空闲状态计时器
    public IdleState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
    }
    public void OnEnter()
    {
        enemyParameter.animator.SetBool("Idle",true);
    }
    public void OnUpdate()
    {
        time+=Time.deltaTime;
        //达到空闲时间后，切换到巡逻状态
        if(time>=enemyParameter.IdleTime)
        {
            stateManager.TransitionState(StateType.Patrol);
        }
        //进入发现范围，切换到追踪状态
        if(enemyParameter.diastanceFromPlayer<=enemyParameter.HatredAreaRadius)
        {
            stateManager.TransitionState(StateType.React);
        }
    }
    public void OnExit()
    {
        time=0;
        enemyParameter.animator.SetBool("Idle",false);
    }
}
