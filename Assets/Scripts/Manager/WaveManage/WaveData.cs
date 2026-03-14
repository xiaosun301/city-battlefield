using System;
using UnityEngine;


namespace WaveSystem
{
    public enum EnemyType
        {
            Normal,  // 普通丧尸
            Fast,    // 快速丧尸
            Tank     // 坦克丧尸
        }
    [Serializable]
    public class EnemySpawnInfo
    {
        
        [Header("丧尸配置")]
        [Tooltip("丧尸预制体")]
        public GameObject enemyPrefab;
        public EnemyType enemyType; 
        [Tooltip("丧尸生成数量")]
        public int count;
        [Tooltip("丧尸生成点")]
        public Transform[] spawnPoints;
        [Tooltip("生成间隔时间变化系数")]
        [Range(0f, 1f)] public float spawnDelayVariation = 0.2f;
        [Header("自定义调整")]
        [Tooltip("自定义属性乘数，覆盖波次乘数")]
        public float customMultiplier = 1f;
     

    }
    [Serializable]
    public class WaveEvent
    {
        [Header("事件信息")]
        public string eventName;             // 事件名称
        [TextArea(2, 3)] public string message; // 显示消息
        public int rewardPoints = 100;       // 奖励分数
        
        [Header("视觉/音效")]
        public Color messageColor = Color.white; // 消息颜色
        public AudioClip soundEffect;        // 音效
        public GameObject visualEffect;      // 视觉效果预制体
        
        [Header("游戏调整")]
        public bool healPlayer = false;      // 是否治疗玩家
        public int healAmount = 0;           // 治疗量
        public bool refillAmmo = false;      // 是否补充弹药
    }
    [CreateAssetMenu(fileName ="WaveData",menuName ="Wave System/Wave Data")]
    public class WaveData:ScriptableObject
    {
        [Header("基本信息")]
        [Tooltip("波次编号")]
        public int waveNum=1;
        [Tooltip("波次名称")]
        public string waveName="波次 1";
        [TextArea(2, 3)] public string waveDescription = "波次描述";
        [Header("时间设置")]
        [Tooltip("波次持续时间")]
        [Min(60f)]public float duration=120f;
        [Tooltip("波次间隔时间")]
        [Min(5)]public float timeBetween=10f;
        [Header("丧尸设置")]
        [Tooltip("丧尸类型")]
        public EnemySpawnInfo[] enemyTypes;
        [Tooltip("生成时间间隔")]
        [Min(1f)]public float spawnIntervate=3f;
        
        [Header("奖励阈值")]
        [Range(0f,1f)]public float perfect=1f;
        [Range(0f,1f)]public float great=0.8f;
        [Range(0f,1f)]public float good=0.6f;
        [Header("金钱奖励设置")]
        [Tooltip("波次奖励乘数，影响所有金钱奖励")]
        public float rewardMultiplier = 1.0f;
        [Header("事件配置")]
        public WaveEvent perfaceClearEvent;//完美清除事件
        public WaveEvent greatClearEvent;//优秀清除事件
        public WaveEvent goodClearEvent;//良好清除事件
        public WaveEvent timeEndEvent;//时间结束事件
        public WaveEvent waveStartEvent;//波次开始事件
        public WaveEvent betweenWavesEvent;//波次间事件
        [Header("波次难度")]
        public float enemyHealthMultiplier = 1f;
        public float enemyDamageMultiplier = 1f;
        public float enemySpeedMultiplier = 1f;
        [Header("奖励设置")]
        public int baseReward = 100;
        public int perfectRewardBonus = 200;
        public int greatRewardBonus = 100;
        public int goodRewardBonus = 50;
    }
}
