using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DeathState : IState
{
    private EnemyFSM stateManager;
    
    private EnemyParameter enemyParameter;
    public DeathState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
    }
    public void OnEnter()
    {
        enemyParameter.animator.SetBool("Death",true);
    }
    public void OnUpdate()
    {
        
    }
    public void OnExit()
    {
        enemyParameter.animator.SetBool("Death",false);
    }
}
