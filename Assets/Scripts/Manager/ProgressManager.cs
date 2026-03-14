using UnityEngine;
using UnityEngine.Analytics;

/// <summary>
/// 游戏进度和设置管理器
/// 负责管理玩家进度、游戏设置、场景加载和数据分析
/// 使用单例模式确保全局访问
/// </summary>
public class ProgressManager : MonoBehaviour
{
	// 单例实例，允许从任何地方访问
	public static ProgressManager Instance;

	// ========== 玩家进度数据 ==========
	
	/// <summary>
	/// 玩家死亡次数统计
	/// 用于游戏难度调整和成就系统
	/// </summary>
	public int deaths;

	// ========== 图形设置 ==========
	
	/// <summary>
	/// 绘制距离乘数 (默认1f)
	/// 影响游戏对象的渲染距离
	/// 1f = 100% 原距离，0.5f = 50% 原距离
	/// </summary>
	public float drawDistanceMultiplyer = 1f;

	/// <summary>
	/// 鼠标/镜头灵敏度 (默认11f)
	/// 控制玩家视角旋转速度
	/// </summary>
	public float sensitivity = 11f;

	/// <summary>
	/// 当前画质等级
	/// 对应Unity Quality Settings中的等级
	/// 0 = 最低画质，通常数值越高画质越好
	/// </summary>
	public int qualityLevel;

	/// <summary>
	/// 是否显示FPS计数器
	/// 用于性能监控和调试
	/// </summary>
	public bool ShowFps;

	/// <summary>
	/// SMKs - 特定功能标志 (含义需根据游戏上下文确定)
	/// 可能是特殊模式、作弊码或功能开关
	/// </summary>
	public bool SMKs;

	/// <summary>
	/// 存储显示器的最大分辨率
	/// 用于全屏模式和分辨率设置
	/// </summary>
	public Vector2 maxRes;

	/// <summary>
	/// 阴影效果开关
	/// true = 启用阴影，false = 禁用阴影
	/// </summary>
	public bool shadowStatus = true;

	// ========== 生命周期方法 ==========

	/// <summary>
	/// Awake - 脚本初始化时调用
	/// 建立单例模式，确保只有一个实例存在
	/// </summary>
	private void Awake()
	{
		// 单例模式实现
		// 如果实例不存在，设置为当前对象
		if (Instance == null)
		{
			Instance = this;
			DontDestroyOnLoad(gameObject); // 建议添加：场景切换时不销毁
		}
		// 如果已存在实例，销毁新创建的对象
		else
		{
			Destroy(gameObject);
		}
	}

	/// <summary>
	/// Start - 在第一帧更新前调用
	/// 初始化游戏设置和分辨率数据
	/// </summary>
	private void Start()
	{
		// 获取并存储当前显示器的最大分辨率
		// 用于后续的全屏和分辨率设置
		maxRes = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
		
		// 可以在这里添加设置加载逻辑
		// LoadSettings();
	}

	// ========== 游戏流程控制 ==========

	/// <summary>
	/// 重新开始游戏
	/// 重置时间尺度，增加死亡计数，重新加载当前关卡
	/// </summary>
	public void Restart()
	{
		// 确保游戏时间正常流动 (可能从暂停状态恢复)
		Time.timeScale = 1f;
		
		// 增加死亡计数器
		deaths++;
		
		// 输出死亡次数到控制台 (调试用)
		Debug.Log("Deaths: " + deaths);
		
		// 通过Loader系统重新加载场景
		// 参数含义需要参考Loader类的实现
		// 可能是：场景ID = 2, 加载延迟 = 0
		//Loader.Instance.StartLoading(2, 0);
	}

	/// <summary>
	/// 加载游戏场景
	/// 从菜单或其他场景切换到主游戏场景
	/// </summary>
	public void LoadGameScene()
	{
		// 通过Loader系统加载游戏场景
		// 参数含义：场景ID = 2, 加载延迟 = 2
		//Loader.Instance.StartLoading(2, 2);
	}

	/// <summary>
	/// 加载菜单场景
	/// 从游戏场景返回到主菜单
	/// </summary>
	public void LoadMenuScene()
	{
		// 通过Loader系统加载菜单场景
		// 参数含义：场景ID = 1, 加载延迟 = 2
		//Loader.Instance.StartLoading(1, 2);
	}

	// ========== 设置管理方法 ==========

	/// <summary>
	/// 设置游戏画质等级
	/// 统一管理图形质量设置
	/// </summary>
	/// <param name="id">画质等级ID (对应Unity Quality Settings)</param>
	/// <param name="drawDist">绘制距离乘数</param>
	public void SetQuality(int id, float drawDist)
	{
		// 设置Unity内置画质等级
		QualitySettings.SetQualityLevel(id);
		
		// 设置自定义的绘制距离乘数
		drawDistanceMultiplyer = drawDist;
		
		// 更新本地存储的画质等级
		qualityLevel = id;
		
		// 可以在这里添加设置保存逻辑
		// SaveSettings();
	}

	// ========== 数据分析方法 ==========

	/// <summary>
	/// 报告找到磁带事件
	/// 用于游戏数据分析，追踪收集品获取情况
	/// </summary>
	public void ReportFoundCassette()
	{
		// 向Unity Analytics发送自定义事件
		Analytics.CustomEvent("Cassette Found");
		
		// 可以添加额外的参数来提供更多上下文
		// Analytics.CustomEvent("Cassette Found", new Dictionary<string, object>
		// {
		//     { "death_count", deaths },
		//     { "time_played", Time.time }
		// });
	}

	/// <summary>
	/// 报告枪支购买事件
	/// 用于分析玩家购买行为和武器偏好
	/// </summary>
	/// <param name="gunName">购买的武器名称</param>
	public void ReportGunPurchase(string gunName)
	{
		// 向Unity Analytics发送自定义事件，包含武器名称
		Analytics.CustomEvent("Bought Gun: " + gunName);
		
		// 可以添加更多购买相关信息
		// Analytics.CustomEvent("Gun Purchase", new Dictionary<string, object>
		// {
		//     { "gun_name", gunName },
		//     { "price", price },
		//     { "player_level", currentLevel }
		// });
	}

	// ========== 建议添加的额外方法 ==========
	
	/*
	/// <summary>
	/// 保存游戏设置到PlayerPrefs或文件
	/// </summary>
	public void SaveSettings()
	{
		PlayerPrefs.SetFloat("Sensitivity", sensitivity);
		PlayerPrefs.SetInt("QualityLevel", qualityLevel);
		PlayerPrefs.SetInt("Deaths", deaths);
		PlayerPrefs.SetInt("Shadows", shadowStatus ? 1 : 0);
		PlayerPrefs.Save();
	}
	
	/// <summary>
	/// 从存储中加载游戏设置
	/// </summary>
	public void LoadSettings()
	{
		sensitivity = PlayerPrefs.GetFloat("Sensitivity", 11f);
		qualityLevel = PlayerPrefs.GetInt("QualityLevel", 2);
		deaths = PlayerPrefs.GetInt("Deaths", 0);
		shadowStatus = PlayerPrefs.GetInt("Shadows", 1) == 1;
	}
	
	/// <summary>
	/// 应用图形设置到当前场景
	/// </summary>
	private void ApplyGraphicsSettings()
	{
		QualitySettings.SetQualityLevel(qualityLevel);
		// 应用其他图形设置...
	}
	*/
}