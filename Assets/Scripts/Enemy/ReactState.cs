using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ReactState : IState
{
    //发现
    private EnemyFSM stateManager;
    
    private EnemyParameter enemyParameter;

    private AnimatorStateInfo animatorStateInfo;//动画播放信息，检测动画播放状态
    public ReactState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
    }
    public void OnEnter()
    {
        enemyParameter.animator.SetBool("React",true);
    }
    public void OnUpdate()
    {
        //敌人面向玩家
        stateManager.TurnToPlayer();
        //超出警戒范围
        if(enemyParameter.diastanceFromPlayer>enemyParameter.HatredAreaRadius)
        {
            stateManager.TransitionState(StateType.Idle);
        }
        //获取当前动画播放进度
        animatorStateInfo=enemyParameter.animator.GetCurrentAnimatorStateInfo(0);
        //动画即将播放完，过度到下一状态
        if(animatorStateInfo.normalizedTime>=0.9f)
        {
            stateManager.TransitionState(StateType.Chase);
        }
        
    }
    public void OnExit()
    {
        enemyParameter.animator.SetBool("React",false);
    }
}
