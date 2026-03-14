using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class PatrolState : IState
{
    private EnemyFSM stateManager;
    private EnemyParameter enemyParameter;
    private NavMeshAgent navMeshAgent;
    private Vector3 randomPatrolPosition;//随机生成巡逻目标位置
    private Vector3 enemyPosition;//敌人的初始位置
    private float time;//巡逻计时器
    public PatrolState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
        navMeshAgent=manager.GetNavMeshAgent();
        enemyPosition=stateManager.GetEnemyTransform().position;
    }
    public void OnEnter()
    {
        enemyParameter.animator.SetBool("Patrol",true);
        stateManager.EnableNavMeshAgent(true);//启用导航
        navMeshAgent.isStopped=false;//开始导航

        navMeshAgent.SetDestination(randomPatrolPosition);//设置导航目标点
    }
    public void OnUpdate()
    {
        time+=Time.deltaTime;
        //接近目的地或计时器超时，转为空闲状态
        if(navMeshAgent.remainingDistance<=1f||time>=enemyParameter.patrolMaxTime)
        {
            stateManager.TransitionState(StateType.Idle);
        }
    }
    public void OnExit()
    {
        time=0;
        enemyParameter.animator.SetBool("Patrol",false);
        if(navMeshAgent != null && navMeshAgent.isOnNavMesh && navMeshAgent.isActiveAndEnabled)
        {
            navMeshAgent.isStopped = true;
        }
        // navMeshAgent.isStopped=true;
        // stateManager.EnableNavMeshAgent(false);
    }
    /// <summary>
    /// 生成随机巡逻点
    /// </summary>
        public Vector3 GetRandomPosition(float distance)
    {
        //在距离内生成一个随机点
        Vector3 randomDirection=Random.insideUnitSphere*distance;
        Vector3 randomPoint=enemyPosition+randomDirection;
        NavMeshHit navHit;
        //采样
        if (NavMesh.SamplePosition(randomPoint, out navHit, distance, NavMesh.AllAreas))
        {
            return navHit.position;
        }
        return enemyPosition;
    }
}
