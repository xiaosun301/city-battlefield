using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ChaseState : IState
{
    //zuizong
    private EnemyFSM stateManager;
    
    private EnemyParameter enemyParameter;
    private NavMeshAgent navMeshAgent;
    private Transform playerTransform;
    public ChaseState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
        navMeshAgent=stateManager.GetNavMeshAgent();
        playerTransform=stateManager.GetPlayerTransform();
    }
    public void OnEnter()
    {
        enemyParameter.animator.SetBool("Chase",true);
        
        stateManager.EnableNavMeshAgent(true);
        // ??????
        if (IsNavMeshAgentValid())
        {
            navMeshAgent.isStopped = false;
            
            // ?????
            if (playerTransform != null)
            {
                navMeshAgent.SetDestination(playerTransform.position);
            }
            else
            {
                Debug.LogWarning("Player transform is null in ChaseState!");
                stateManager.TransitionState(StateType.Idle);
                return;
            }
        }
        else
        {
            Debug.LogWarning("NavMeshAgent not valid in ChaseState OnEnter!");
            stateManager.TransitionState(StateType.Idle);
            return;
        }

    }
    public void OnUpdate()
    {
        //更新敌人位置为玩家位置
        //navMeshAgent.SetDestination(stateManager.GetPlayerTransform().position);
        // ????
        if (!IsNavMeshAgentValid() || playerTransform == null)
        {
            stateManager.TransitionState(StateType.Idle);
            return;
        }
        // ???????????
        if (navMeshAgent.isOnNavMesh && !navMeshAgent.isStopped)
        {
            navMeshAgent.SetDestination(playerTransform.position);
        }
        if(enemyParameter.diastanceFromPlayer<=enemyParameter.AttackDistance)
        {
            //????
            stateManager.TransitionState(StateType.Attack);
        }
        else if(enemyParameter.diastanceFromPlayer>=enemyParameter.HatredAreaRadius)
        {
            //超出警戒范围
            stateManager.TransitionState(StateType.Idle);
        }
        else if(enemyParameter.currentHP<=0)
        {
            stateManager.TransitionState(StateType.Death);
        }

    }
    public void OnExit()
    {
        enemyParameter.animator.SetBool("Chase",false);
        navMeshAgent.isStopped=true;
        stateManager.EnableNavMeshAgent(false);
    }
     // ??NavMeshAgent???????
    private bool IsNavMeshAgentValid()
    {
        return navMeshAgent != null && 
               navMeshAgent.isActiveAndEnabled && 
               navMeshAgent.isOnNavMesh;
    }
}
