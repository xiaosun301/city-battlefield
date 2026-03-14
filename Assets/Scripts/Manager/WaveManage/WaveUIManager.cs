using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace WaveSystem
{
    public class WaveUIManager : MonoBehaviour
    {
        
        public static WaveUIManager Instance{get;private set;}
        
        /// <summary>对WaveManager的引用，用于获取波次数据和控制波次逻辑</summary>
        public WaveManager waveManager;
        public GameObject WaveInfoPanel;//到计时面板
        public GameObject EnemyCountPanel;//丧尸数量面板
        #region 波次信息UI组件
        [Header("=== 波次信息 ===")]
        [Tooltip("显示当前波次编号的TextMeshPro组件（如：波次: 3/10）")]
        public TextMeshProUGUI waveNumberText;
        
        [Tooltip("显示当前波次名称的TextMeshPro组件（如：丧尸狂潮、精英部队等）")]
        public TextMeshProUGUI waveNameText;
        
        [Tooltip("显示当前波次描述的TextMeshPro组件（可选的详细描述）")]
        public TextMeshProUGUI waveDescriptionText;
        
        [Tooltip("显示波次倒计时的TextMeshPro组件（格式：00:00）")]
        public TextMeshProUGUI waveTimerText;
        #endregion

        #region 丧尸计数UI组件
        [Header("=== 丧尸计数 ===")]
        [Tooltip("显示丧尸击杀数的TextMeshPro组件（格式：已击杀/总数）")]
        public TextMeshProUGUI enemyCountText;
        
        [Tooltip("丧尸击杀进度条Slider组件，显示当前击杀比例")]
        public Slider enemyProgressSlider;
        
        [Tooltip("进度条填充区域的Image组件，颜色根据击杀比例变化")]
        public Image enemyProgressFill;
        #endregion

        #region 丧尸类型统计UI组件
        [Header("=== 丧尸类型统计 ===")]
        [Tooltip("普通丧尸击杀数量的TextMeshPro显示组件")]
        public TextMeshProUGUI normalEnemyCountText;
        
        [Tooltip("快速丧尸击杀数量的TextMeshPro显示组件")]
        public TextMeshProUGUI fastEnemyCountText;
        
        [Tooltip("坦克丧尸击杀数量的TextMeshPro显示组件")]
        public TextMeshProUGUI tankEnemyCountText;
        
        [Tooltip("普通丧尸类型图标Image组件，用于视觉标识")]
        public Image normalEnemyIcon;
        
        [Tooltip("快速丧尸类型图标Image组件，用于视觉标识")]
        public Image fastEnemyIcon;
        
        [Tooltip("坦克丧尸类型图标Image组件，用于视觉标识")]
        public Image tankEnemyIcon;
        #endregion

        #region 波次间界面UI组件
        [Header("=== 波次间界面 ===")]
        [Tooltip("波次间休息面板的根GameObject，控制整个界面的显示/隐藏")]
        public GameObject betweenWavesPanel;
        
        [Tooltip("波次间界面的标题TextMeshPro组件（如：第3波完成！）")]
        public TextMeshProUGUI betweenWavesTitle;
        
        [Tooltip("显示波次间倒计时的TextMeshPro组件")]
        public TextMeshProUGUI betweenWavesTimerText;
        
        [Tooltip("显示下一波次信息的TextMeshPro组件（下一波名称和描述）")]
        public TextMeshProUGUI nextWaveInfoText;
        
        [Tooltip("显示下一波次详细描述的TextMeshPro组件")]
        public TextMeshProUGUI nextWaveDescriptionText;
        #endregion

        #region 事件消息UI组件
        [Header("=== 事件消息 ===")]
        [Tooltip("事件消息面板的根GameObject，用于显示临时消息（如完美清除）")]
        public GameObject eventMessagePanel;
        
        [Tooltip("事件消息文本的TextMeshPro组件")]
        public TextMeshProUGUI eventMessageText;
        
        [Tooltip("事件消息面板的CanvasGroup组件，用于实现淡出效果")]
        public CanvasGroup eventMessageCanvasGroup;
        
        [Tooltip("消息淡出效果的持续时间（秒），控制透明度渐变的速度")]
        public float messageFadeTime = 0.5f;
        
        [Tooltip("消息完全显示的时间（秒），在淡出前保持完全可见的时间")]
        public float messageDisplayTime = 3f;
        #endregion

        #region 颜色配置
        [Header("=== 颜色设置 ===")]
        [Tooltip("击杀比例较高时进度条的颜色（通常为绿色，表示进度良好）")]
        public Color progressGoodColor = Color.green;
        
        [Tooltip("击杀比例中等时进度条的颜色（通常为黄色，表示需要注意）")]
        public Color progressMediumColor = Color.yellow;
        
        [Tooltip("击杀比例较低时进度条的颜色（通常为红色，表示进度危险）")]
        public Color progressLowColor = Color.red;
        
        [Tooltip("普通丧尸图标的颜色（用于视觉区分丧尸类型）")]
        public Color normalEnemyColor = Color.gray;
        
        [Tooltip("快速丧尸图标的颜色（用于视觉区分丧尸类型）")]
        public Color fastEnemyColor = Color.cyan;
        
        [Tooltip("坦克丧尸图标的颜色（用于视觉区分丧尸类型）")]
        public Color tankEnemyColor = Color.red;
        #endregion

        #region 私有字段
        
        
        /// <summary>当前波次中普通丧尸的击杀数量</summary>
        private int normalEnemysKilled = 0;
        
        /// <summary>当前波次中快速丧尸的击杀数量</summary>
        private int fastEnemysKilled = 0;
        
        /// <summary>当前波次中坦克丧尸的击杀数量</summary>
        private int tankEnemysKilled = 0;
        #endregion

        #region 
        void Awake()
        {
            Instance=this;
        }
        private void Start()
        {
           
            if(waveManager==null)
            {
                Debug.LogError("WaveUIManager 缺少WaveManager组件");
                return;
            }
            //添加监听波次开始，执行事件
            waveManager.OnWaveStarted.AddListener(OnWaveStarted);
        }
        private void Update()
        {
            if(waveManager==null)return;
            UpdataWaveTimer();
            UpdateEnemyCount();
            UpdateEnemyTypeStats();
        }
        #endregion
        #region WaveManager 绑定事件
        /// <summary>
        /// 波次开始时处理方法
        /// </summary>
        /// <param name="waveIndex"></param>
        private void OnWaveStarted(int waveIndex)
        {
            ResetEnemyStats();
            if(waveNumberText!=null)
            {
                //更新波次编号
                waveNumberText.text=$"波次:{waveManager.CurrentWaveNum}/{waveManager.TotalWaves}";
            }
            //更新波次名称和描述
            if(waveNameText!=null&&waveManager.CurrentWaveNum<=waveManager.TotalWaves)
            {
                var waveData=waveManager.GetComponent<WaveManager>().waveConfigs[waveIndex];
                waveNameText.text=waveData.waveName;

                if(waveDescriptionText!=null&&!string.IsNullOrEmpty(waveData.waveDescription))
                {
                    waveDescriptionText.text=waveData.waveDescription;
                    StartCoroutine(ClearWaveDescriptionTMP());
                }
            }
            
        }
        private IEnumerator ClearWaveDescriptionTMP()
        {
            yield return new WaitForSeconds(1f);
            waveDescriptionText.text="";
        }
        /// <summary>
        /// 波次结束事件处理方法
        /// </summary>
        /// <param name="waveIndex"></param>
        /// <param name="killRatio"></param>
        private void OnWaveEnded(int waveIndex,float killRatio)
        {
            if(betweenWavesPanel.activeSelf)
            betweenWavesPanel.SetActive(false);
        }

        /// <summary>
        /// 波次间事件处理方法
        /// </summary>
        /// <param name="waveIndex"></param>
        /// <param name="time"></param>
        private void OnBetWeenWavesStarted(int waveIndex,float time)
        {
            //显示波次间界面
            ShowBetweenWavePanel(waveIndex,time);
        }
        /// <summary>
        /// 消灭所有丧尸，触发事件
        /// </summary>
        private void OnAllWaveCompleted()
        {
            //显示游戏完成界面和统计信息
            ShowGameCompletePanel();
        }
        /// <summary>
        /// 波次事件触发函数
        /// (完美清除，优秀等)
        /// </summary>
        /// <param name="waveEvent"></param>
        private void OnWaveEventTriddered(WaveEvent waveEvent)
        {
            if(waveEvent!=null&&!string.IsNullOrEmpty(waveEvent.message))
            {
                ShowEventMessage(waveEvent.message,waveEvent.messageColor);
            }
        }
        private void OnEnemyDied(GameObject enemy)
        {
            EnemyFSM_Extension enemyFSM_Extension=enemy.GetComponent<EnemyFSM_Extension>();
            if(enemyFSM_Extension!=null)
            {
                // 根据丧尸类型增加相应的击杀计数
                switch (enemyFSM_Extension.GetEnemyType())
                {
                    case EnemyType.Normal:
                        normalEnemysKilled++;
                        Debug.Log($"普通丧尸击杀+1，总数: {normalEnemysKilled}");
                        break;
                    case EnemyType.Fast:
                        fastEnemysKilled++;
                        Debug.Log($"快速丧尸击杀+1，总数: {fastEnemysKilled}");
                        break;
                    case EnemyType.Tank:
                        tankEnemysKilled++;
                        Debug.Log($"坦克丧尸击杀+1，总数: {tankEnemysKilled}");
                        break;
                }
            }
        }
        #endregion
        #region 更新部分
        /// <summary>
        /// 更新倒计时文本
        /// </summary>
        private void UpdataWaveTimer()
        {
            if(waveTimerText==null)return;
            Debug.Log("调用UpdataWaveTimer");
            if(waveManager.IsWaveActive)
            {
                float time=waveManager.WaveTimeRemaining;//波次剩余时间,mm:ss
                int minutes=Mathf.FloorToInt(time/60);
                int seconds=Mathf.FloorToInt(time%60);
                waveTimerText.text=$"{minutes:00}:{seconds:00}";

                if(time<30f)
                {
                    waveTimerText.color=Color.red;
                }
                else if(time<60f)
                {
                    waveTimerText.color=Color.yellow;
                }
                else
                {
                    waveNumberText.color=Color.green;
                }
            }
            else
            {
                float time=waveManager.BetweenWavesTimeRemaining;//波次间剩余倒计时
                waveTimerText.text=$"下一波:{time:F1}秒";
                waveTimerText.color=Color.cyan;
            }
        }
        /// <summary>
        /// 更新击杀进度条
        /// </summary>
        private void UpdateEnemyCount()
        {
            if(enemyCountText==null||enemyProgressSlider==null)return;
            int killed=waveManager.CurrentWaveEnemyKilled;
            int total=waveManager.CurrentWaveTotalEnemy;
            float ratio=waveManager.CurrentWaveKillRatio;
            //击杀/总数
            enemyCountText.text=$"{killed}/{total}";
            //更新进度条
            enemyProgressSlider.maxValue=total;
            enemyProgressSlider.value=killed;

            if(enemyProgressFill!=null)
            {
                if(ratio>=0.8f)
                enemyProgressFill.color=progressGoodColor;
                else if(ratio>=0.5f)
                enemyProgressFill.color=progressMediumColor;
                else
                enemyProgressFill.color=progressLowColor;
            }
        }
        /// <summary>
        /// 更新各类丧尸击杀数量
        /// </summary>
        private void UpdateEnemyTypeStats()
        {
            if(normalEnemyCountText!=null)
            {
                normalEnemyCountText.text=normalEnemysKilled.ToString();
            }
            if(fastEnemyCountText!=null)
            {
                fastEnemyCountText.text=fastEnemysKilled.ToString();
            }
            if(tankEnemyCountText!=null)
            {
                tankEnemyCountText.text=tankEnemysKilled.ToString();
            }
        }
        /// <summary>
        /// 重置丧尸统计数目
        /// </summary>
        private void ResetEnemyStats()
        {
            normalEnemysKilled=0;
            fastEnemysKilled=0;
            tankEnemysKilled=0;
        }
        #endregion
        #region 面板控制逻辑
        /// <summary>
        /// 显示波次间界面
        /// 提供下一波信息和倒计时
        /// </summary>
        /// <param name="waveIndex"></param>
        /// <param name="time"></param>
        private void ShowBetweenWavePanel(int waveIndex,float time)
        {
            if(betweenWavesPanel==null)return;
            // 设置面板标题（显示刚刚完成的波次）
            betweenWavesTitle.text = $"第 {waveManager.CurrentWaveNum} 波完成！";
            // 如果还有下一波，显示下一波的信息
            if (nextWaveInfoText != null && waveManager.CurrentWaveNum < waveManager.TotalWaves)
            {
                // 获取下一波的配置数据
                var nextWaveData = waveManager.GetComponent<WaveManager>().waveConfigs[waveIndex + 1];
                nextWaveInfoText.text = $"下一波: {nextWaveData.waveName}";
                
                // 如果有下一波的描述，也显示
                if (nextWaveDescriptionText != null && !string.IsNullOrEmpty(nextWaveData.waveDescription))
                    nextWaveDescriptionText.text = nextWaveData.waveDescription;
            }
            betweenWavesPanel.SetActive(true);
        }
        /// <summary>
        /// 显示事件消息(完美清除，优秀等)
        /// </summary>
        /// <param name="message"></param>
        /// <param name="color"></param>
        private void ShowEventMessage(string message,Color color)
        {
            if(eventMessagePanel==null)return;
            
            eventMessageText.text=message;
            eventMessageText.color=color;
            eventMessagePanel.SetActive(true);

            StartCoroutine(FadeOutMessage());
        }
        /// <summary>
        /// 实现渐变，并隐藏
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator FadeOutMessage()
        {
            if(eventMessageCanvasGroup==null)yield break;
            yield return new WaitForSeconds(messageDisplayTime);
            float elapsedTime=0f;
            while(elapsedTime<messageFadeTime)
            {
                elapsedTime+=Time.deltaTime;
                //颜色变淡
                eventMessageCanvasGroup.alpha=1f-(elapsedTime/messageFadeTime);
                yield return null;
            }
            eventMessagePanel.SetActive(false);
            eventMessageCanvasGroup.alpha=1f;
        }
        private void ShowGameCompletePanel()
        {
            Debug.Log("游戏完成！");
            
            // 构建最终统计文本
            string statsText = $"=== 最终统计 ===\n" +
                              $"普通丧尸: {normalEnemysKilled}\n" +
                              $"快速丧尸: {fastEnemysKilled}\n" +
                              $"坦克丧尸: {tankEnemysKilled}\n" +
                              $"总击杀: {normalEnemysKilled + fastEnemysKilled + tankEnemysKilled}\n" +
                              $"恭喜完成游戏！";
            
            // 输出到控制台（实际项目中可以显示在UI上）
            Debug.Log(statsText);
        }
        #endregion
    }

}