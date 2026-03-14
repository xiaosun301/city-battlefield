using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 游戏UI管理器 - 负责管理所有用户界面元素、交互和状态显示
/// 使用单例模式确保全局访问，协调游戏各个系统的UI表现
/// </summary>
public class UIManage : MonoBehaviour
{
    public static UIManage Instance;// 单例实例, 方便全局访问
    // ==================== 核心状态显示文本 ====================
	[Header("核心状态显示文本")]
	//public Text wantedText;           // 通缉等级显示：显示玩家当前的通缉级别(0/5到5/5)
	public TextMeshProUGUI moneyText;            // 金钱显示：实时显示玩家拥有的金钱数量，格式如"100$"
	//public TextMeshProUGUI bulletCountText;      // 子弹计数：显示当前武器的弹药状态(当前弹夹/总弹药)
	//public TextMeshProUGUI actionText;           // 动作提示：显示临时的动作反馈如"HeadShot"、"Nice Kill"等
	//public TextMeshProUGUI stuntTxt;             // 特技名称：显示当前正在执行的特技动作名称
	//public TextMeshProUGUI stuntScoreText;       // 特技分数：在特技模式下显示累计得分
	public TextMeshProUGUI moneyAddedText;       // 金钱获得提示：显示特技转换或拾取获得的金钱数量，如"+150"
	//public TextMeshProUGUI dateTxt;              // 日期时间：显示游戏内的时间信息(在手机界面中)
	public TextMeshProUGUI gameOverTxt;          // 游戏结束文本：显示随机选择的游戏结束提示信息
    public GameObject pauseMenuUI;// 暂停菜单UI面板引用
    public GameObject weaponUI;// 武器UI面板引用
    public GameObject EnterCarHintUI;// 进入车辆提示UI面板引用
    public GameObject AimUI;//准星UI
    public GameObject ShopPanel;//商店panel
    public GameObject BuyGunUI;//显示购买提示
    public GameObject NoMoneyUI;//显示余额不足
    public GameObject BankCountUI;//显示账户余额

	
	// ==================== UI面板和界面 ====================
	// [Header("UI面板系统")]
	
	// public GameObject Map;             // 地图面板：包含完整游戏地图和缩放功能
    // ==================== 商店和经济系统 ====================
	[Header("商店系统")]
	public TextMeshProUGUI[] shopPriceTxts;       // 商店价格文本数组：显示各个商品的价格信息
    // ==================== 文本内容配置 ====================
	[Header("文本内容配置")]
	public string[] actionMsgs;        // 动作消息池：随机显示的动作反馈文本，如"Nice!"、"Awesome!"
	public string[] gameOverMsgs;      // 游戏结束消息池：玩家死亡时随机显示的游戏结束语
    // // ==================== UI控制组件 ====================
	// [Header("UI控制组件")]
	// public Slider mapZSlider;          // 地图缩放滑块：控制地图的缩放级别
	// public Slider camSLider;           // 相机设置滑块：调整相机相关参数
    // // ==================== 地图系统组件 ====================
	// [Header("地图系统")]
	// public RectTransform mapImage;           // 地图背景：世界地图的UI变换组件
	// public RectTransform mapPlayerPos;       // 玩家位置标记：在地图上显示玩家当前位置
	// public RectTransform miniMap;            // 小地图背景：实时小地图的UI容器
	// public RectTransform miniMapRotAnchor;   // 小地图旋转锚点：确保小地图随玩家旋转
	// public RectTransform marker;             // 地图标记：玩家在地图上设置的目标标记
    // ==================== 内部组件引用 ====================
    private Grabber grabber;           // 抓取系统：处理玩家抓取物体的逻辑
	private Camera cam;                // 主相机引用：用于UI相关的相机操作
	private Animator anim;             // UI动画控制器：控制所有UI元素的动画效果
    public WeaponManager weaponManager;
    // ==================== 性能监控变量 ====================
	// [Header("性能监控")]
	// public float fpsUpdateFrequency = 2f;  // FPS更新频率：控制帧率显示的更新间隔(秒)
	// private int frames;                // 帧数计数器：用于计算实时帧率
	// public Text fps;
    // /// <summary>
	// /// 地图缩放回调函数 - 当玩家调整地图缩放滑块时调用
	// /// </summary>
	// public void OnMapZoomed()
	// {
	// 	// 根据滑块值调整地图图像的缩放比例
	// 	mapImage.localScale = Vector3.one * mapZSlider.value;
	// }
    void Awake()
    {
        Instance = this;
        grabber=Camera.main.GetComponent<Grabber>();
        anim = GetComponent<Animator>();
        
    }
    void Start()
    {
        //cam = Camera.main;// 获取主相机引用
        EnterCarHintUI.SetActive(false);
        UpdateMoneyText();
        //weaponManager.enabled=false;
        weaponUI.SetActive(false);
        
    }
    void Update()
    {
        
		 
    }
    /// <summary>
    /// 更新金钱显示文本
    /// </summary>
    public void UpdateMoneyText()
    {
        if(Bank.Instance!=null)
        {
            moneyText.text = Bank.Instance.GetCurrentMoney().ToString() + "$";
        }
    }
    private void UpdateMinMap()
    {
        // 小地图位置更新：根据玩家位置调整小地图显示区域
        // Vector3 playerPos = GameManager.Instance.player.transform.position;
        // miniMap.anchoredPosition = new Vector2(-playerPos.x, -playerPos.z);
        // 小地图旋转更新：确保小地图随玩家朝向旋转
        // float playerYRot = GameManager.Instance.player.transform.eulerAngles.y;
        // miniMapRotAnchor.localEulerAngles = new Vector3(0f, 0f, playerYRot);
    }
    
    public void ShowMessage()
    {
        anim.SetTrigger("ShowMsg");
    }
    /// <summary>
    /// 购买武器
    /// </summary>
    public void BuyWeapon()
    {
        GameObject objectInView = grabber.GetObjectInView();
        //获取枪的逻辑
    }
    public void BuyAmmo()
    {
        //Inventory.Instance.BuyAmmo();
        //获取弹药的逻辑
    }
    public void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;//显示鼠标
        Cursor.lockState = CursorLockMode.None;//解锁鼠标
    }
    public void KeepGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;//隐藏鼠标
        Cursor.lockState = CursorLockMode.Locked;//锁定鼠标
    }
    public void GameOver()
    {
        anim.SetTrigger("GameOver");
        gameOverTxt.text = gameOverMsgs[Random.Range(0, gameOverMsgs.Length)];//随机结束语
    }
    /// <summary>
    /// 保存游戏进度
    /// </summary>
    public void SaveGame()
    {
        //Inventory.Instance.SaveGameAll();
        Instance.ShowMessage();
    }
}
