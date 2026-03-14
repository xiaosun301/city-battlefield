using System.Collections;
using System.Collections.Generic;
using System.Runtime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace WaveSystem
{
    /// <summary>
    /// 波次管理器
    /// 控制波次的开始，过度，结束，以及触发过程中的事件
    /// </summary>
    public class WaveManager:MonoBehaviour
    {
        public enum SpawnMode
        {
            SpawnPoint,//使用预设生成点
            AreaRandom,//仅使用区域随机生成
            Mixed//混合模式
        }
        #region 
        [Header("===波次配置===")]
        [Tooltip("波次配置数据")]
        public WaveData[] waveConfigs;

        [Header("===生成物设置===")]
        [Tooltip("选择生成方式")]
        public SpawnMode 
        spawnMode=SpawnMode.AreaRandom;
        [Header("区域生成设置")]
        [Tooltip("生成区域中心点")]
        public Transform aeraSpawnCenter;
        [Tooltip("生成区域大小")]
        public Vector3 spawnArea=new Vector3(20f,0f,20f);
        [Tooltip("Y轴偏移")]
        public float yoffset=0f;

        [Tooltip("丧尸父物体，用于组织场景中的丧尸")]
        public Transform enemyContainer;
        [Header("=== 金钱奖励设置 ===")]
        [Tooltip("基础击杀奖励 - 普通丧尸")]
        public float baseEnemyReward = 10f;

        [Tooltip("快速丧尸奖励倍率")]
        public float fastEnemyMultiplier = 1.5f;

        [Tooltip("坦克丧尸奖励倍率")]  
        public float tankEnemyMultiplier = 2.5f;

        [Tooltip("波次奖励基础值")]
        public float waveBaseReward = 100f;

        [Tooltip("完美清除奖励倍率")]
        public float perfectClearMultiplier = 2.0f;

        [Tooltip("优秀清除奖励倍率")]
        public float greatClearMultiplier = 1.5f;

        [Tooltip("良好清除奖励倍率")]
        public float goodClearMultiplier = 1.2f;

        // 私有字段
        private Dictionary<EnemyType, int> enemyTypeKills = new Dictionary<EnemyType, int>();
        [Header("===事件回调===")]
        [Tooltip("波次开始事件")]
        public UnityEvent<int> OnWaveStarted;
        [Tooltip("波次结束事件")]
        public UnityEvent<int,float> OnWaveEnded;
        [Tooltip("波次间开始事件")]
        public UnityEvent<int,float> OnBetweenWaveStart;
        [Tooltip("所有波次完成事件")]
        public UnityEvent OnAllWaveCompleted;
        [Tooltip("丧尸生成事件")]
        public UnityEvent<GameObject> OnEnemySpawned;
        public UnityEvent<GameObject> OnEnemyDied;//丧尸死亡事件
        [Tooltip("波次事件触发")]
        public UnityEvent<WaveEvent> OnWaveEventTriggered;
        #endregion
        #region 私有字段
        private int currentWaveIndex = -1;           // 当前波次索引
        private WaveData currentWaveData;           // 当前波次数据
        private bool isWaveActive = false;          // 波次是否进行中
        private bool isBetweenWaves = false;        // 是否在波次间
        private float waveTimer = 0f;               // 波次倒计时
        private float betweenWavesTimer = 0f;       // 波次间倒计时
        private int enemyToSpawn = 0;             // 需要生成的丧尸总数
        private int enemySpawned = 0;             // 已生成的丧尸数
        private int enemyKilled = 0;              // 已消灭的丧尸数
        
        private List<GameObject> activeEnemyObjs = new List<GameObject>(); // 活跃丧尸列表
        private List<EnemyFSM>activeEnemyFSMs=new List<EnemyFSM>();
        private Coroutine spawnCoroutine;           // 生成协程引用
        private Coroutine waveTimerCoroutine;       // 计时器协程引用
        private Dictionary<int, WaveStats> waveStats = new Dictionary<int, WaveStats>(); // 波次统计数据
        #endregion
        #region 属性
        public int CurrentWaveNum=>currentWaveIndex+1;// 当前波次从编号1开始
        public int TotalWaves=>waveConfigs?.Length??0;//获取波次总数
        public bool IsWaveActive=>isWaveActive;//波次是否在进行
        public bool IsBetweenWaves=>isBetweenWaves;//是否在波次间隔中
        public float WaveTimeRemaining=>waveTimer;//波次剩余时间
        public float BetweenWavesTimeRemaining=>betweenWavesTimer;//波次间剩余时间
        public int CurrentWaveEnemyKilled=>enemyKilled;//当前波次已经消灭丧尸数量
        public int CurrentWaveTotalEnemy=>enemyToSpawn;//当前波次需要生成总丧失数
        public float CurrentWaveKillRatio=>enemyToSpawn>0?(float)enemyKilled/enemyToSpawn:0f;//当前波次击杀比例
        #endregion
        #region 生命周期
        private void Awake()
        {
            for(int i=0;i<waveConfigs.Length;i++)
            {
                waveStats[i]=new WaveStats();
            }
            //未指定区域中心，使用自身
            if(aeraSpawnCenter==null)
            aeraSpawnCenter=transform;
        }
        private void OnDestroy()
        {
            StopAllCoroutines();
        }
        #endregion

        #region 波次控制
        /// <summary>
        /// 开始指定波次
        /// </summary>
        /// <param name="waveIndex"></param>
        public void StartWave(int waveIndex)
        {
            Debug.Log("调用StartWave");
            if(waveIndex<0||waveIndex>=waveConfigs.Length)
            {
                Debug.LogError($"无效波次索引:{waveIndex}");
                return;
            }
            if(isWaveActive)
            {
                Debug.LogWarning("波次正在进行中，无法开始新的波次");
                return;
            }
            //设置当前波次
            currentWaveIndex=waveIndex;
            currentWaveData=waveConfigs[waveIndex];
            Debug.Log("调用");
            //重置状态
            ResetWaveState();
            //更新波次状态
            isWaveActive=true;
            isBetweenWaves=false;
            //触发波次开始事
            TriggerWaveEvent(currentWaveData.waveStartEvent);
            OnWaveStarted?.Invoke(currentWaveIndex);//同步执行委托，等同直接调用/将currentWaveIndex传给OnWaveStarted绑定的所有方法
            StartWaveTime();//开始波次计时
            StartEnemySpawning();//开始生成丧尸
        } 
        /// <summary>
        /// 跳过当前波次/间隔
        /// </summary>
        public void SkipNextWave()
        {
            if(isWaveActive)
            {
                EndWave(true);
            }
            else if(isBetweenWaves)
            {
                betweenWavesTimer=0.1f;//改变间隔时间，让协程快速结束
            }
        }
        /// <summary>
        /// 重新开始当前波次
        /// </summary>
        public void RestartCurrentWave()
        {
            if(isWaveActive||isBetweenWaves)
            {
                CleanupCurrentWave();
            }
            StartWave(currentWaveIndex);
        }
        #endregion
        #region 丧尸接口
        /// <summary>
        /// 初始化丧尸类型击杀统计
        /// </summary>
        private void InitializeEnemyTypeStats()
        {
            enemyTypeKills[EnemyType.Normal] = 0;
            enemyTypeKills[EnemyType.Fast] = 0;
            enemyTypeKills[EnemyType.Tank] = 0;
        }
        /// <summary>
        /// 丧尸死亡统计
        /// </summary>
        public void RegisterEnemyDeath(GameObject enemy)
        {
            if(!isWaveActive)return;
            enemyKilled++;
            if(waveStats.ContainsKey(currentWaveIndex))
            {
                waveStats[currentWaveIndex].enemyKilled++;
            }
            EnemyFSM enemyFSM=enemy.GetComponent<EnemyFSM>();
            //从管理列表中移除死亡的丧尸
            if(enemyFSM!=null&&activeEnemyFSMs.Contains(enemyFSM))
            {
                activeEnemyFSMs.Remove(enemyFSM);
            }
            if(activeEnemyObjs.Contains(enemy))
            {
                activeEnemyObjs.Remove(enemy);
            }
            OnEnemyDied?.Invoke(enemy);
            if(enemyKilled>=enemyToSpawn)
            {
                EndWave(true);//波次全部消灭
            }
            // 添加丧尸类型统计
            EnemyFSM_Extension zombieExtension = enemy.GetComponent<EnemyFSM_Extension>();
            if (zombieExtension != null)
            {
                EnemyType type = zombieExtension.GetEnemyType();
                if (enemyTypeKills.ContainsKey(type))
                    enemyTypeKills[type]++;
                else
                    enemyTypeKills[type] = 1;
            }
            // 计算并奖励击杀金钱
            RewardKillMoney(enemy);
        }
        /// <summary>
        /// 奖励击杀单个丧尸的金钱
        /// </summary>
        private void RewardKillMoney(GameObject enemy)
        {
            // 确保银行系统存在
            if (Bank.Instance == null)
            {
                Debug.LogWarning("银行系统未初始化，无法奖励金钱");
                return;
            }
            
            EnemyFSM_Extension enemyExtension = enemy.GetComponent<EnemyFSM_Extension>();
            if (enemyExtension == null)
            {
                Debug.LogWarning("丧尸没有EnemyFSM_Extension组件，无法确定类型");
                return;
            }
            
            float reward = baseEnemyReward;
            EnemyType enemyType = enemyExtension.GetEnemyType();
            
            // 根据丧尸类型调整奖励
            switch (enemyType)
            {
                case EnemyType.Normal:
                    reward = baseEnemyReward;
                    break;
                case EnemyType.Fast:
                    reward = baseEnemyReward * fastEnemyMultiplier;
                    break;
                case EnemyType.Tank:
                    reward = baseEnemyReward * tankEnemyMultiplier;
                    break;
            }
            
            // 应用波次难度乘数（如果存在）
            if (currentWaveData != null)
            {
                reward *= currentWaveData.rewardMultiplier;
            }
            
            // 四舍五入到整数
            int finalReward = Mathf.RoundToInt(reward);
            
            // 奖励玩家
            Bank.Instance.AddMoney(finalReward);
            
            Debug.Log($"奖励击杀金钱: {finalReward} (类型: {enemyType})");
        }
        /// <summary>
        /// 奖励波次完成的金钱
        /// </summary>
        private void RewardWaveCompletion(float killRatio, bool allZombiesKilled)
        {
            if (Bank.Instance == null)
            {
                Debug.LogWarning("银行系统未初始化，无法奖励波次完成金钱");
                return;
            }
            
            // 基础波次奖励
            float reward = waveBaseReward;
            
            // 根据波次索引增加奖励（越后面的波次奖励越多）
            reward *= (1f + (currentWaveIndex * 0.1f)); // 每波增加10%
            
            // 根据击杀比例调整奖励
            float killRatioMultiplier = GetKillRatioMultiplier(killRatio, allZombiesKilled);
            reward *= killRatioMultiplier;
            
            // 奖励击杀特定类型丧尸的额外奖励
            reward += CalculateBonusForEnemyTypes();
            
            // 应用波次难度乘数
            if (currentWaveData != null)
            {
                reward *= currentWaveData.rewardMultiplier;
            }
            
            int finalReward = Mathf.RoundToInt(reward);
            
            // 奖励玩家
            Bank.Instance.AddMoney(finalReward);
            
            Debug.Log($"波次完成奖励: {finalReward} (击杀比例: {killRatio:P0})");
        }
        /// <summary>
        /// 根据击杀比例获取奖励倍率
        /// </summary>
        private float GetKillRatioMultiplier(float killRatio, bool allEnmyKilled)
        {
            if (allEnmyKilled && killRatio >= currentWaveData.perfect)
                return perfectClearMultiplier;
            else if (killRatio >= currentWaveData.great)
                return greatClearMultiplier;
            else if (killRatio >= currentWaveData.good)
                return goodClearMultiplier;
            else
                return 1.0f; // 时间结束只给基础奖励
        }
        /// <summary>
        /// 计算击杀特定类型丧尸的额外奖励
        /// </summary>
        private float CalculateBonusForEnemyTypes()
        {
            float bonus = 0f;
            
            // 击杀快速丧尸额外奖励
            if (enemyTypeKills.ContainsKey(EnemyType.Fast) && enemyTypeKills[EnemyType.Fast] > 0)
            {
                bonus += enemyTypeKills[EnemyType.Fast] * 5f; // 每个快速丧尸额外奖励5
            }
            
            // 击杀坦克丧尸额外奖励
            if (enemyTypeKills.ContainsKey(EnemyType.Tank) && enemyTypeKills[EnemyType.Tank] > 0)
            {
                bonus += enemyTypeKills[EnemyType.Tank] * 15f; // 每个坦克丧尸额外奖励15
            }
            
            // 击杀全部类型的丧尸（成就奖励）
            if (enemyTypeKills.Count >= 3 && 
                enemyTypeKills[EnemyType.Normal] > 0 && 
                enemyTypeKills[EnemyType.Fast] > 0 && 
                enemyTypeKills[EnemyType.Tank] > 0)
            {
                bonus += 50f; // 完成"全类型杀手"成就
            }
            
            return bonus;
        }

        /// <summary>
        /// 获取当前波次统计数据
        /// UI显示
        /// </summary>
        /// <returns></returns>
        public WaveStats GetCurrentWaveState()
        {
            return waveStats.ContainsKey(currentWaveIndex)
            ?waveStats[currentWaveIndex]
            :new WaveStats();
        }
        #endregion
        #region 波次逻辑
        

        
        #endregion
        #region 核心逻辑
        /// <summary>
        /// 重置波次状态
        /// 开始新波次调用
        /// </summary>
        private void ResetWaveState()
        {
            
            enemyToSpawn=0;
            foreach(var enemyType in currentWaveData.enemyTypes)
            {
                enemyToSpawn+=enemyType.count;//累计每种丧尸的数量
            }
            //充值计数器
            enemySpawned=0;
            enemyKilled=0;
            waveTimer=currentWaveData.duration;
            Debug.Log($"调用ResetWaveState：{waveTimer}");
            //清理上一波次活跃的丧尸
            CleanupActiveEnemy();
            activeEnemyFSMs.Clear();
            activeEnemyObjs.Clear();
            // 重置丧尸类型击杀统计
            InitializeEnemyTypeStats();
        }
        /// <summary>
        /// 清除波次中的所有丧尸
        /// </summary>
        private void CleanupActiveEnemy()
        {
            foreach(var enemy in activeEnemyObjs)
            {
                if(enemy!=null)
                {
                    Destroy(enemy);
                }
            }
        }   
        /// <summary>
        /// 清理当前波次状态
        /// 波次重启
        /// </summary>
        private void CleanupCurrentWave()
        {
            
            CleanupActiveEnemy();
            activeEnemyObjs.Clear();
            activeEnemyFSMs.Clear();
            if(spawnCoroutine!=null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine=null;
            }
            if(waveTimerCoroutine!=null)
            {
                StopCoroutine(waveTimerCoroutine);
                waveTimerCoroutine=null;
            }
        }
        /// <summary>
        /// 开始波次计时器
        /// </summary>
        private void StartWaveTime()
        {
            Debug.Log("调用StartWaveTime");
            if(waveTimerCoroutine!=null)
            {
                StopCoroutine(waveTimerCoroutine);
            }
            waveTimerCoroutine=StartCoroutine(WaveTimeCoroutine());
        }
        /// <summary>
        /// 波次计时协程
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaveTimeCoroutine()
        {
            Debug.Log("调用WaveTimeCoroutine");
            while(waveTimer>0&&isWaveActive)
            {
                yield return null;
                waveTimer-=Time.deltaTime;
                if(waveTimer<=0)
                {
                    yield break;
                }
            }
        }
        /// <summary>
        /// 开始生成丧尸
        /// </summary>
        private void StartEnemySpawning()
        {
            Debug.Log("调用StartEnemySpawning");
            if(spawnCoroutine!=null)
            StopCoroutine(spawnCoroutine);
            spawnCoroutine=StartCoroutine(SpawnEnemyCoroutine());
        }
        /// <summary>
        /// 丧尸生成协程-按间隔生成
        /// </summary>
        /// <returns></returns>
        private IEnumerator SpawnEnemyCoroutine()
        {
            foreach(var enemyType in currentWaveData.enemyTypes)
            {
                //按该类型数量循环生成
                for(int i=0;i<enemyType.count;i++)
                {
                    if(!isWaveActive)yield break;
                    SpawnSingleEnemy(enemyType);
                    enemySpawned++;//累计已经生成的丧尸
                    // 等待间隔时间（除非是最后一个）
                    if(i < enemyType.count - 1 || // 当前类型的最后一个丧尸
                    enemySpawned < enemyToSpawn) // 或者不是整个波次的最后一个丧尸
                    {
                        float spawnTime = currentWaveData.spawnIntervate;
                        if(enemyType.spawnDelayVariation > 0)
                        {
                            spawnTime *= Random.Range(
                                1f - enemyType.spawnDelayVariation,
                                1f + enemyType.spawnDelayVariation
                            );
                        }
                        yield return new WaitForSeconds(spawnTime);
                    }
                }
                
            }
        }
        /// <summary>
        /// 生成单个丧尸
        /// </summary>
        /// <param name="enemyType"></param>
        private void SpawnSingleEnemy(EnemySpawnInfo enemyType)
        {
            Vector3 spawnPosition;
            Quaternion spawnRotation;

            switch(spawnMode)
            {
                case SpawnMode.SpawnPoint://使用预设点
                Transform spawnPoint=GetRandomSpawnPoint(enemyType);
                spawnPosition=spawnPoint.position;
                spawnRotation=spawnPoint.rotation;
                break;
                case SpawnMode.AreaRandom://使用区域随机点
                spawnPosition=AreaSpawnPosition();
                spawnRotation=AreaSpawnRotation(spawnPosition);
                break;
                case SpawnMode.Mixed://混合模式
                default:
                    if(enemyType.spawnPoints!=null
                    &&enemyType.spawnPoints.Length>0
                    &&UnityEngine.Random.value>0.5)
                    {
                        Transform point =GetRandomSpawnPoint(enemyType);
                        spawnPosition=point.position;
                        spawnRotation=point.rotation;
                    }
                    else
                    {
                        spawnPosition=AreaSpawnPosition();
                        spawnRotation=AreaSpawnRotation(spawnPosition);
                    }
                    break;
            }
            //实例化丧尸
            GameObject enemy=Instantiate(
                enemyType.enemyPrefab,
                spawnPosition,
                spawnRotation
            );
            //将丧尸放入指定容器
            if(enemyContainer!=null)
            {
                enemy.transform.parent=enemyContainer;
            }
            activeEnemyObjs.Add(enemy);
            ConfigureEnemyFSM(enemy,enemyType);
            //触发丧尸生成事件
            OnEnemySpawned?.Invoke(enemy);
        }
        /// <summary>
        /// 从enemyType.spawnPoint数组中获取随机生成点
        /// </summary>
        /// <param name="enemyType"></param>
        /// <returns></returns>
        private Transform GetRandomSpawnPoint(EnemySpawnInfo enemyType)
        {
            if(enemyType.spawnPoints==null||enemyType.spawnPoints.Length==0)
            {
                return aeraSpawnCenter;
            }
            //随机选择一个生成点
            return enemyType.spawnPoints[
                UnityEngine.Random.Range(0,enemyType.spawnPoints.Length)
            ];
        } 
        /// <summary>
        /// 以某点为中心，区范围随机点
        /// </summary>
        /// <returns></returns>
        private Vector3 AreaSpawnPosition()
        {
            Vector3 basePosition=aeraSpawnCenter.position;
            //偏移量
            Vector3 randomOffset=new Vector3(
                UnityEngine.Random.Range(-spawnArea.x/2,spawnArea.x/2),
                yoffset,
                UnityEngine.Random.Range(-spawnArea.z/2,spawnArea.z/2)
            );
            return basePosition+randomOffset;
        }
        //获取方向
        private Quaternion AreaSpawnRotation(Vector3 spawnPosition)
        {
            return Quaternion.identity;
        }
        /// <summary>
        /// 配置波次难度
        /// </summary>
        /// <param name="enemy"></param>
        /// <param name="enemyType"></param>
        private void ConfigureEnemyFSM(GameObject enemy,EnemySpawnInfo enemyType)
        {
            EnemyFSM enemyFSM=enemy.GetComponent<EnemyFSM>();
            if(enemyFSM==null)
            {
                Debug.LogWarning("No EnemyFSM组件");
                return;
            }
            activeEnemyFSMs.Add(enemyFSM);
            EnemyParameter enemyParameter=enemyFSM.enemyParameter;
            if(enemyParameter==null)
            {
                Debug.LogWarning("No EnemyParameter组件");
                return;
            }
            //调整波次难度
            ApplyWaveDiffit(enemyParameter,enemyType);
            //配置不通丧尸属性
            EnemySpecialNature(enemyParameter,enemyType);
        }
        /// <summary>
        /// 根据波次调整丧尸属性
        /// </summary>
        /// <param name="enemyParameter"></param>
        /// <param name="enemyType"></param>
        private void ApplyWaveDiffit(EnemyParameter enemyParameter,EnemySpawnInfo enemyType)
        {
            if(currentWaveData==null)return;
            //调整丧尸生命值
            enemyParameter.maxHP=Mathf.RoundToInt(enemyParameter.maxHP*currentWaveData.enemyHealthMultiplier);
            enemyParameter.currentHP=enemyParameter.maxHP;
            //调整速度
            enemyParameter.moveSpeed*=currentWaveData.enemySpeedMultiplier;
            //自定义乘数，覆盖波次乘数
            if(enemyType.customMultiplier>0)
            {
                enemyParameter.maxHP = Mathf.RoundToInt(enemyParameter.maxHP * enemyType.customMultiplier);
                enemyParameter.currentHP = enemyParameter.maxHP;
            }
        }
        /// <summary>
        /// 配置多种丧尸属性
        /// </summary>
        /// <param name="enemyParameter"></param>
        /// <param name="enemySpawnInfo"></param>
        private void EnemySpecialNature(EnemyParameter enemyParameter,EnemySpawnInfo enemySpawnInfo)
        {
            switch(enemySpawnInfo.enemyType)
            {
                case EnemyType.Normal://普通使用默认值
                break;
                case EnemyType.Fast:
                enemyParameter.moveSpeed*=1.5f;
                enemyParameter.maxHP=Mathf.RoundToInt(enemyParameter.maxHP*0.7f);
                enemyParameter.currentHP=enemyParameter.maxHP;
                break;
                case EnemyType.Tank:
                enemyParameter.moveSpeed*=0.7f;
                enemyParameter.maxHP=Mathf.RoundToInt(enemyParameter.maxHP*2.0f);
                enemyParameter.currentHP=enemyParameter.maxHP;
                break;
                default:
                break;
            }
        }
        #endregion
        #region 波次结束及事件处理
        private void EndWave(bool allEnemyKilled)
        {
            if(!isWaveActive)return;
    
            isWaveActive=false;
            //停止生成丧尸协程
            if(spawnCoroutine!=null)
            {
                StopCoroutine(spawnCoroutine);
                spawnCoroutine=null;
            }
            if(waveTimerCoroutine!=null)
            {
                StopCoroutine(waveTimerCoroutine);
                waveTimerCoroutine=null;
            }
            float killRatio=CurrentWaveKillRatio;//计算击杀比例
            //根据击杀情况触发(完美/优秀/良好/时间结束)
            // 奖励波次完成金钱
            RewardWaveCompletion(killRatio, allEnemyKilled);
            WaveEvent triggerdEvent=DecideWaveEvent(killRatio,allEnemyKilled);
            TriggerWaveEvent(triggerdEvent);
            //统计并更新本次波次数据
            if(waveStats.ContainsKey(currentWaveIndex))
            {
                //完成时间=波次持续时间-倒计时
                waveStats[currentWaveIndex].completionTime=currentWaveData.duration-waveTimer;
                waveStats[currentWaveIndex].killRatio=killRatio;
                waveStats[currentWaveIndex].waveCompleted=true;
            }
            //触发波次结束事件
            OnWaveEnded?.Invoke(currentWaveIndex,killRatio);
            if(currentWaveIndex<waveConfigs.Length-1)
            {
                StartBetweenWave();//开始波次间隔逻辑
            }
            else
            {
                AllWavesCompleted();//所有波次完成
            }
        }
        /// <summary>
        /// 两波次间隔时间
        /// </summary>
        private void StartBetweenWave()
        {
            isBetweenWaves=true;
            betweenWavesTimer=currentWaveData.timeBetween;
            //触发波次间事件
            TriggerWaveEvent(currentWaveData.betweenWavesEvent);
            OnBetweenWaveStart?.Invoke(currentWaveIndex,betweenWavesTimer);
            StartCoroutine(BetweenWaveTimeCoroutine());
        }
        /// <summary>
        /// 波次间计时-倒计时下一波开始
        /// </summary>
        /// <returns></returns>
        private IEnumerator BetweenWaveTimeCoroutine()
        {
            while(betweenWavesTimer>0&&isBetweenWaves)
            {
                yield return null;
                betweenWavesTimer-=Time.deltaTime;
                if(betweenWavesTimer<=0)
                {
                    StartNextWave();//开始下一波
                    yield break;//结束协程
                }
            }
        }
        /// <summary>
        /// 开始下一个波次
        /// </summary>
        private void StartNextWave()
        {
            isBetweenWaves=false;
            StartWave(currentWaveIndex+1);
        }
        private void AllWavesCompleted()
        {
            Debug.Log("完成所有波次");
            OnAllWaveCompleted?.Invoke();//触发完成所有波次事件
            //显示游戏统计
            DisplayFinalStats();
        }
        /// <summary>
        /// 根据击杀比例触发事件
        /// 全灭/优秀/良好/时间结束
        /// </summary>
        /// <param name="killRatio"></param>
        /// <param name="allEnemyKilled"></param>
        /// <returns></returns>
        private WaveEvent DecideWaveEvent(float killRatio,bool allEnemyKilled)
        {
            if(allEnemyKilled&&killRatio>=currentWaveData.perfect)
            {
                return currentWaveData.perfaceClearEvent;
            }
            else if(killRatio>=currentWaveData.great)
            {
                return currentWaveData.greatClearEvent;
            }
            else if(killRatio>=currentWaveData.good)
            {
                return currentWaveData.goodClearEvent;
            }
            else
                return currentWaveData.timeEndEvent;
        }
        /// <summary>
        /// 根据触发的事件执行相应的效果
        /// </summary>
        /// <param name="waveEvent"></param>
        private void TriggerWaveEvent(WaveEvent waveEvent)
        {
            if(waveEvent==null)return;
            
            OnWaveEventTriggered?.Invoke(waveEvent);
            //应用具体事件
            ApplyWaveEventEffects(waveEvent);
        }
        /// <summary>
        /// 应用效果
        /// </summary>
        /// <param name="waveEvent"></param>
        private void ApplyWaveEventEffects(WaveEvent waveEvent)
        {
            if (waveEvent.soundEffect != null)
            {
                AudioSource.PlayClipAtPoint(waveEvent.soundEffect, Camera.main.transform.position);
            }

        }
        /// <summary>
        /// 完成所有波次
        /// 显示数据
        /// </summary>
        private void DisplayFinalStats()
        {
            int totalEnemyKilled=0;
            float totalTime=0f;
            int completedWaves=0;
            foreach(var stat in waveStats.Values)
            {
                totalEnemyKilled+=stat.enemyKilled;
                totalTime+=stat.completionTime;
                completedWaves++;
            }
            // 输出统计信息（可改为UI显示）
            Debug.Log($"=== 游戏统计 ===");
            Debug.Log($"完成波次: {completedWaves}/{waveConfigs.Length}");
            Debug.Log($"总消灭丧尸: {totalEnemyKilled}");
            Debug.Log($"总游戏时间: {totalTime:F1}秒");
        }
        #endregion
    }
    #region 数据结构
    /// <summary>
    /// 波次统计数据
    /// </summary>
    [System.Serializable]
    public class WaveStats
    {
        public int enemyKilled = 0;       // 丧尸击杀数
        public float completionTime = 0f;   // 完成时间
        public float killRatio = 0f;        // 击杀比例
        public bool waveCompleted = false;  // 是否完成
        public WaveStats Clone()
        {
            return new WaveStats
            {
                enemyKilled=this.enemyKilled,
                completionTime=this.completionTime,
                killRatio=this.killRatio,
                waveCompleted=this.waveCompleted
            };
        }
    }
    #endregion

}