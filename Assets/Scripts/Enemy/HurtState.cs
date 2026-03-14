using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HurtState :IState
{
    private EnemyParameter enemyParameter;
    private EnemyFSM stateManager;
    private AnimatorStateInfo animatorStateInfo;
    public HurtState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
    }

    public void OnEnter()
    {
        enemyParameter.animator.SetBool("Hurt",true);

    }
    public void OnUpdate()
    {
        //¹¥»÷ºó×ªÎª¿ÕÏÐ×´Ì¬
        animatorStateInfo=enemyParameter.animator.GetCurrentAnimatorStateInfo(0);
        if(animatorStateInfo.normalizedTime>=0.8f&&animatorStateInfo.IsName("Base.Hurt"))
        {
            stateManager.TransitionState(StateType.Idle);
        }
    }
    public void OnExit()
    {
        enemyParameter.animator.SetBool("Hurt",false);
    }

}
