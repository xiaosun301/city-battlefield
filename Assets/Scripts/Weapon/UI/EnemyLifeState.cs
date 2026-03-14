using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyLifeState : MonoBehaviour
{
    private static readonly System.Random random = new System.Random();
    private EnemyFSM stateManager;
    private EnemyLifebar enemyLifebar;
    public GameObject enemyControllerPerfab;
    public float diswaitTime=1f;
    void Start()
    {
        stateManager=GetComponent<EnemyFSM>();
        if (stateManager == null)
        {
            Debug.LogError("EnemyLifeState: 找不到 EnemyFSM 组件！", this);
        }
        enemyLifebar=GetComponentInChildren<EnemyLifebar>();
         if (enemyLifebar == null)
        {
            Debug.LogError("找不到 EnemyLifebar 组件！", this);
        }
        else
        {
            enemyLifebar.lifebarCanvas.SetActive(true);
            enemyLifebar.UpdateHPBar((float)stateManager.enemyParameter.currentHP,(float)stateManager.enemyParameter.maxHP);
            Debug.Log("成功找到 EnemyLifebar 组件");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damageValue)
    {
        Debug.Log("调用EnemyLifeState:TakeDamage: "+damageValue);
        // 检查 stateManager 是否为空
        if (stateManager == null)
        {
            Debug.LogError($"EnemyLifeState: stateManager is null on {gameObject.name}");
            return;
        }

        // 检查 enemyParameter 是否为空
        if (stateManager.enemyParameter == null)
        {
            Debug.LogError($"EnemyLifeState: enemyParameter is null on {gameObject.name}");
            return;
        }
        //死亡状态不更新UI
        if(stateManager.currentStateType==StateType.Death)
        return;
        //更新当前血量
        stateManager.enemyParameter.currentHP-=damageValue;
        Debug.Log($"EnemyLifeState:TakeDamage: damage {damageValue} , current HP: {stateManager.enemyParameter.currentHP}");
        //更新血条UI
        enemyLifebar.UpdateHPBar((float)stateManager.enemyParameter.currentHP,(float)stateManager.enemyParameter.maxHP);
        //对象死亡，禁用血条UI
        if(stateManager.enemyParameter.currentHP<=0)
        {
            Debug.Log("账户增加："+stateManager.enemyParameter.value);
            if(Bank.Instance!=null)
            {
                Bank.Instance.AddMoney(stateManager.enemyParameter.value);
            }
            else
            {
                Debug.LogError("EnemyLifeState:TakeDamage:Bank.Instance==null");
            }
            enemyLifebar.DisableBarUI();
            stateManager.TransitionState(StateType.Death);
            StartCoroutine(DisableEnemyAfterDelay()); 
        }
    }
    public bool ProbabilisticTrigger (float probability)
    {
        double num=random.NextDouble();//0.0~1.0
        return num<probability;
    }

    private IEnumerator DisableEnemyAfterDelay()
    {
        yield return new WaitForSeconds(diswaitTime);
        if(enemyControllerPerfab!=null)
        {
            enemyControllerPerfab.SetActive(false);
        }
    }
}
