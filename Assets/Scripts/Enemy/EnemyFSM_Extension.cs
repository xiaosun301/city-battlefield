using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace WaveSystem
{
    public class EnemyFSM_Extension : MonoBehaviour
    {
        [Header("波次管理器引用")]
        public WaveManager waveManager;
        
        [Header("丧尸类型")]
        public EnemyType enemyType = EnemyType.Normal;
        [Tooltip("击杀奖励分数")]
        public int killPoints = 10;
        private EnemyFSM enemyFSM;
        private bool deathRegistered=false;//是否注册死亡

        private void Start()
        {
            enemyFSM=GetComponent<EnemyFSM>();
            if(enemyFSM==null)
            {
                Debug.LogError("EnemyFSM_Extension: Start: enemyFSM==null");
                return;
            }
            if(waveManager==null)
            {
                waveManager=FindObjectOfType<WaveManager>();
            }
        }
        private void Update()
        {
            if(enemyFSM==null||waveManager==null)return;
            ChackRegisterDeath();//主动检测
        }
        /// <summary>
        /// 检测是否注册死亡事件
        /// </summary>
        private void ChackRegisterDeath()
        {
            if(deathRegistered)return;
            if(enemyFSM.currentStateType==StateType.Death)
            {
                RegisterDeath();
            }
        }
        public void RegisterDeath()
        {
            if(deathRegistered)return;
            deathRegistered=true;
            if(waveManager!=null)
            {
                waveManager.RegisterEnemyDeath(gameObject);
            }
        }
        /// <summary>
        /// 应用波次难度
        /// </summary>
        /// <param name="enemyhp"></param>
        /// <param name="enemydamage"></param>
        /// <param name="enemyspeed"></param>
        public void ApplyWaveDiffiet(float enemyhp,float enemydamage,float enemyspeed)
        {
            if(enemyFSM==null||enemyFSM.enemyParameter==null)return;
            EnemyParameter param=enemyFSM.enemyParameter;
            param.maxHP=Mathf.RoundToInt(param.maxHP*enemyhp);
            param.currentHP=Mathf.Max(1,param.maxHP);
            param.moveSpeed*=enemyspeed;
        }
        /// <summary>
        /// 获取丧尸类型
        /// </summary>
        /// <returns></returns>
        public EnemyType GetEnemyType()
        {
            return enemyType;
        }
        /// <summary>
        /// 获取击杀分数
        /// </summary>
        /// <returns></returns>
        public int GetKillPoints()
        {
            return killPoints;
        }
    }
}
