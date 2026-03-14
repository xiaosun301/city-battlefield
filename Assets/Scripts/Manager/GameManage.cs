using UnityEngine;

namespace WaveSystem
{
    /// <summary>
    /// 游戏管理器 - 协调所有系统
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        
        public static GameManager Instance{get;private set;}
        
        [Header("系统引用")]
        public WaveManager waveManager;
        public WaveUIManager uiManager;
        
        [Header("玩家引用")]
        public GameObject player;
        
        [Header("游戏设置")]
        public bool autoStartGame = true;
        [Tooltip("游戏开始延迟")]
        public float startDelay = 2f;
        void Awake()
        {
            Instance=this;
        }
        void Start()
        {
            // 确保有必要的组件
            if (waveManager == null)
                waveManager = FindObjectOfType<WaveManager>();
                
            if (uiManager == null)
                uiManager = FindObjectOfType<WaveUIManager>();
                
        }
        public void StartWave()
        {
            // 延迟开始，等待初始化
                Invoke("InitializeGame", startDelay);
        }
        void InitializeGame()
        {
           
            WaveUIManager.Instance.WaveInfoPanel.SetActive(true);
            WaveUIManager.Instance.EnemyCountPanel.SetActive(true);
            // 显示开始提示
            if (uiManager != null && waveManager != null)
            {
                // 如果UI管理器有开始提示方法，调用它
                // 否则直接开始第一波
                waveManager.StartWave(0);
            }
        }
        
        void Update()
        {
            // // 暂停菜单
            // if (Input.GetKeyDown(KeyCode.Escape))
            // {
            //     TogglePause();
            // }
            
            // 测试按键
            if (Input.GetKeyDown(KeyCode.N))
            {
                if (waveManager != null)
                    waveManager.SkipNextWave();
            }
            
            // 重新开始当前波次
            if (Input.GetKeyDown(KeyCode.M))
            {
                if (waveManager != null)
                    waveManager.RestartCurrentWave();
            }
            
        }
        
        void TogglePause()
        {
            if (Time.timeScale > 0)
            {
                Time.timeScale = 0;
                Debug.Log("游戏已暂停");
            }
            else
            {
                Time.timeScale = 1;
                Debug.Log("游戏已恢复");
            }
        }
        
        /// <summary>
        /// 玩家死亡处理
        /// </summary>
        public void OnPlayerDied()
        {
            Debug.Log("玩家死亡，游戏结束");
            
            // 暂停游戏
            Time.timeScale = 0;
            
            // 显示游戏结束界面
            // 可以在这里添加游戏结束UI逻辑
        }
        
        /// <summary>
        /// 重新开始游戏
        /// </summary>
        public void RestartGame()
        {
            Time.timeScale = 1;
            
            // 重置波次管理器
            if (waveManager != null)
            {
                waveManager.RestartCurrentWave();
            }
            
            
        }
    }
}