// using System.Collections;
// using UnityEngine;
// using UnityEngine.InputSystem;
// using InputSystem;
// using UnityStandardAssets.Utility;
// using UnityStandardAssets.Characters.FirstPerson;

// [RequireComponent(typeof(CharacterController))]
// [RequireComponent(typeof(AudioSource))]
// [RequireComponent(typeof(Animator))]
// public class CompletePlayerController : MonoBehaviour
// {
//     //玩家控制器，涵盖了移动、跳跃、视角、音频、健康、布娃娃、抓取、交互等多个系统。
//     #region 配置数据类
//     /// <summary>
//     /// 移动相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class MovementSettings
//     {
//         [Header("移动参数")]
//         public float walkSpeed = 5.0f;           // 行走速度
//         public float runSpeed = 10.0f;           // 奔跑速度
//         public float crouchSpeed = 2.5f;         // 下蹲速度
//         public float airControl = 0.3f;          // 空中控制系数
//         [Range(0f, 1f)] public float runstepLenghten = 0.7f;  // 奔跑时步长延长系数
//         public float speedSmoothTime = 0.1f;     // 速度平滑过渡时间
        
//     }

//     /// <summary>
//     /// 跳跃相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class JumpSettings
//     {
//         [Header("跳跃参数")]
//         public float jumpSpeed = 8.0f;           // 跳跃速度
//         public float stickToGroundForce = 10.0f; // 地面吸附力
//         public float gravityMultiplier = 2.0f;   // 重力乘数
//         public float fallGravityMultiplier = 3.0f; // 下落重力乘数
//         public int maxAirJumps = 0;              // 最大空中跳跃次数
//         public float coyoteTime = 0.1f;          // 土狼时间（离开地面后仍可跳跃的时间）
//         public float jumpBufferTime = 0.1f;      // 跳跃缓冲时间（提前按跳跃的有效时间）
//     }

//     /// <summary>
//     /// 视角相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class ViewSettings
//     {
//         [Header("视角参数")]
//         public float turnSmoothTime = 0.1f;      // 转向平滑时间
//         public float baseFOV = 60f;              // 基础视野
//         public float runFOV = 65f;               // 奔跑时视野
//         public float fovTransitionSpeed = 2f;    // 视野过渡速度
//         public float aimSensitivityMultiplier = 0.5f; // 瞄准时鼠标灵敏度乘数
//     }

//     /// <summary>
//     /// 音频相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class AudioSettings
//     {
//         [Header("音效参数")]
//         public float footstepVolume = 1f;        // 脚步声音量
//         public float stepInterval = 0.5f;        // 脚步间隔时间
//         public AudioClip[] footstepSounds;       // 脚步声数组
//         public AudioClip jumpSound;              // 跳跃音效
//         public AudioClip landSound;              // 落地音效
//     }

//     /// <summary>
//     /// 生命值相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class HealthSettings
//     {
//         [Header("健康参数")]
//         public int maxHealth = 100;              // 最大生命值
//         public float fallDamageThreshold = 3f;   // 摔落伤害阈值
//         public float fallDamageMultiplier = 8f;  // 摔落伤害乘数
//         public float healInterval = 8f;          // 自动恢复间隔
//         public int healAmount = 3;               // 每次恢复量
//     }

//     /// <summary>
//     /// 布娃娃系统参数配置
//     /// </summary>
//     [System.Serializable]
//     public class RagdollSettings
//     {
//         [Header("布娃娃设置")]
//         public Transform ragdollTransform;       // 布娃娃变换组件
//         public Transform ragdollCamera;          // 布娃娃摄像机
//         public Rigidbody rootRigidbody;          // 根刚体组件
//         public Vector3 deathForce = new Vector3(0, 5f, 5f); // 死亡时施加的力
//     }

//     /// <summary>
//     /// 游戏相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class GameSettings
//     {
//         [Header("游戏设置")]
//         public float normalWalkSpeed = 9f;       // 正常行走速度
//     }
//     #endregion

//     #region 序列化字段
//     [Header("配置引用")]
//     [SerializeField] private MovementSettings movementSettings = new MovementSettings();
//     [SerializeField] private JumpSettings jumpSettings = new JumpSettings();
//     [SerializeField] private ViewSettings viewSettings = new ViewSettings();
//     [SerializeField] private AudioSettings audioSettings = new AudioSettings();
//     [SerializeField] private HealthSettings healthSettings = new HealthSettings();
//     [SerializeField] private RagdollSettings ragdollSettings = new RagdollSettings();
//     [SerializeField] private GameSettings gameSettings = new GameSettings();

//     [Header("组件引用")]
//     [SerializeField] private MouseLook mouseLook = new MouseLook();          // 鼠标视角控制
//     [SerializeField] private FOVKick fovKick = new FOVKick();                // 视野冲击效果
//     [SerializeField] private CurveControlledBob headBob = new CurveControlledBob(); // 头部摆动效果
//     [SerializeField] private LerpControlledBob jumpBob = new LerpControlledBob();   // 跳跃摆动效果

//     [Header("引用对象")]
//     [SerializeField] private Transform playerRagdoll;    // 玩家布娃娃对象
//     [SerializeField] private Transform ragdollCam;       // 布娃娃摄像机
//     [SerializeField] private Rigidbody playerRoot;       // 玩家根刚体
//     [SerializeField] private Rigidbody grabBody;         // 抓取物体的刚体参考点
//     [SerializeField] private Transform armRig;           // 手臂装备
//     [SerializeField] private Grabber grabber;            // 抓取组件

//     [Header("特效引用")]
//     [SerializeField] private ParticleSystem landParticles;   // 落地粒子效果
//     [SerializeField] private ParticleSystem jumpParticles;   // 跳跃粒子效果
//     [SerializeField] private ParticleSystem deathParticles;  // 死亡粒子效果
//     #endregion

//     #region 私有变量
//     // 组件引用
//     private Camera _mainCamera;                   // 主摄像机
//     private CharacterController _characterController; // 角色控制器
//     private AudioSource _audioSource;             // 音频源
//     private Animator _animator;                   // 动画控制器

//     // 输入系统
//     private PlayerInputActions _inputActions;     // 输入动作资源
//     private Vector2 _moveInput;                   // 移动输入
//     private Vector2 _lookInput;                   // 视角输入
//     private bool _jumpInput;                      // 跳跃输入
//     private bool _runInput;                       // 奔跑输入
//     private bool _aimInput;                       // 瞄准输入
//     private bool _grabInput;                      // 抓取输入
//     private bool _selfieInput;                    // 自拍模式输入（保留未使用）

//     // 移动状态
//     private Vector3 _moveDirection = Vector3.zero; // 移动方向向量
//     private float _turnSmoothVelocity;            // 转向平滑速度
//     private float _currentSpeed;                  // 当前速度
//     private float _speedSmoothVelocity;           // 速度平滑速度

//     // 跳跃状态
//     private bool _jumpBuffered;                   // 跳跃缓冲标志
//     private float _jumpBufferTimer;               // 跳跃缓冲计时器
//     private bool _coyoteTimeActive;               // 土狼时间激活标志
//     private float _coyoteTimer;                   // 土狼时间计时器
//     private int _airJumpCount;                    // 空中跳跃计数
//     private bool _isJumping;                      // 跳跃状态标志

//     // 视角状态
//     private Vector3 _originalCameraPosition;      // 摄像机原始位置
//     private float _targetFOV;                     // 目标视野值

//     // 音频状态
//     private float _stepCycle;                     // 脚步周期
//     private float _nextStep;                      // 下一步时间

//     // 角色状态
//     private int _currentHealth;                   // 当前生命值
//     private bool _isAlive = true;                 // 生存状态
//     private bool _isAiming = false;               // 瞄准状态
//     private bool _isRunning = false;              // 奔跑状态
//     private bool _isCrouching = false;            // 下蹲状态
//     private bool _inSelfieMode = false;           // 自拍模式状态（保留未使用）
//     private bool _godMode = false;                // 上帝模式
//     private float _airTime;                       // 空中时间（用于摔落伤害计算）
//     private int _groundFrameCount;                // 地面帧计数（用于落地检测）

//     // 抓取系统
//     private SpringJoint _grabbedSpring;           // 抓取的弹簧关节
//     private FixedJoint _grabbedFixedJoint;        // 抓取的固定关节
//     private Rigidbody _grabbedRigidbody;          // 抓取的刚体

//     // 游戏状态
//     //private MobileInputGet _carToDrive;           // 可驾驶的车辆

//     // 事件系统
//     public event System.Action<int, int> OnHealthChanged;    // 生命值变化事件
//     public event System.Action OnDeath;                      // 死亡事件
//     public event System.Action<bool> OnAimStateChanged;      // 瞄准状态变化事件
//     public event System.Action<bool> OnRunStateChanged;      // 奔跑状态变化事件
//     public event System.Action<bool> OnCrouchStateChanged;   // 下蹲状态变化事件
//     public event System.Action<float> OnAirTimeChanged;      // 空中时间变化事件

//     [HideInInspector] public float inverseDirection = 1f;    // 反向移动方向（用于特殊移动）
//     #endregion

//     #region 属性
//     public bool IsAlive => _isAlive;                          // 生存状态
//     public bool IsAiming => _isAiming;                        // 瞄准状态
//     public int Health => _currentHealth;                      // 当前生命值
//     public int MaxHealth => healthSettings.maxHealth;         // 最大生命值
//     public bool IsGrounded => _characterController.isGrounded; // 地面检测
//     public bool GodMode => _godMode;                          // 上帝模式状态
//     public float CurrentSpeed => _currentSpeed;               // 当前速度
//     public float MaxSpeed => _isRunning ? movementSettings.runSpeed : movementSettings.walkSpeed; // 最大速度
//     public Vector3 Velocity => _characterController.velocity; // 角色速度
//     public CharacterController Controller => _characterController; // 角色控制器引用
//     //public MobileInputGet CarToDrive => _carToDrive;          // 可驾驶车辆
//     #endregion

//     #region 生命周期方法
//     /// <summary>
//     /// 初始化组件和系统
//     /// </summary>
//     private void Awake()
//     {
//         InitializeComponents();
//         InitializeInputSystem();
//         InitializeSettings();
//     }

//     /// <summary>
//     /// 初始化所有必要的组件引用
//     /// </summary>
//     private void InitializeComponents()
//     {
//         _characterController = GetComponent<CharacterController>();
//         _mainCamera = Camera.main;
//         _audioSource = GetComponent<AudioSource>();
//         _animator = GetComponent<Animator>();

//         if (_mainCamera == null)
//         {
//             Debug.LogError("CompletePlayerController: 未找到主摄像机!");
//         }

//         if (_audioSource == null)
//         {
//             Debug.LogWarning("CompletePlayerController: 未找到AudioSource组件!");
//         }

//         // 自动查找Grabber组件
//         if (grabber == null)
//             grabber = GetComponentInChildren<Grabber>();
//     }

//     /// <summary>
//     /// 初始化输入系统
//     /// </summary>
//     private void InitializeInputSystem()
//     {
//         _inputActions = new PlayerInputActions();
//         _inputActions.Player.Enable();
//     }

//     /// <summary>
//     /// 初始化游戏设置和状态
//     /// </summary>
//     private void InitializeSettings()
//     {
//         _currentHealth = healthSettings.maxHealth;
//         _originalCameraPosition = _mainCamera.transform.localPosition;
//         _targetFOV = viewSettings.baseFOV;

//         // 初始化组件
//         fovKick.Setup(_mainCamera);
//         headBob.Setup(_mainCamera, audioSettings.stepInterval);
//         mouseLook.Init(transform, _mainCamera.transform);

//         // 设置光标
//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;

//         // 启动自动恢复生命值
//         if (healthSettings.healAmount > 0)
//         {
//             InvokeRepeating(nameof(AutoHeal), healthSettings.healInterval, healthSettings.healInterval);
//         }
//     }

//     /// <summary>
//     /// 游戏开始时的初始化
//     /// </summary>
//     private void Start()
//     {
//         Debug.Log("CompletePlayerController: 初始化完成");
//     }

//     /// <summary>
//     /// 每帧更新输入、视角和动画
//     /// </summary>
//     private void Update()
//     {
//         if (!_isAlive) return;

//         ReadInput();
//         UpdateTimers();
//         UpdateCameraFOV();
//         UpdateAnimation();
//     }

//     /// <summary>
//     /// 固定时间步长更新物理相关逻辑
//     /// </summary>
//     private void FixedUpdate()
//     {
//         if (!_isAlive) return;

//         HandleMovement();
//         HandleJumping();
//         ApplyGravity();
//         UpdateGroundDetection();
//         UpdateFallDamage();
//         ApplyMovement();
//         UpdateAudio();
//     }

//     /// <summary>
//     /// 启用时激活输入系统
//     /// </summary>
//     private void OnEnable()
//     {
//         _inputActions?.Player.Enable();
//     }

//     /// <summary>
//     /// 禁用时停用输入系统
//     /// </summary>
//     private void OnDisable()
//     {
//         _inputActions?.Player.Disable();
//     }

//     /// <summary>
//     /// 销毁时清理资源
//     /// </summary>
//     private void OnDestroy()
//     {
//         CleanupInputSystem();
//         CleanupEvents();
//     }
//     #endregion

//     #region 输入处理
//     /// <summary>
//     /// 读取玩家输入
//     /// </summary>
//     private void ReadInput()
//     {
//         // 使用手动移动输入处理
//         _moveInput = GetManualMoveInput();
        
//         // 其他输入正常使用Input System
//         _lookInput = _inputActions.Player.Look.ReadValue<Vector2>();
//         _jumpInput = _inputActions.Player.Jump.triggered;
//         _runInput = _inputActions.Player.Run.IsPressed();
//         _aimInput = _inputActions.Player.Aim.triggered;
//         _grabInput = _inputActions.Player.Grab.triggered;
//     }

//     private Vector2 GetManualMoveInput()
//     {
//         Vector2 input = Vector2.zero;
        
//         if (Keyboard.current != null)
//         {
//             // 前进/后退 (W/S)
//             if (Keyboard.current.wKey.isPressed) input.y += 1;
//             if (Keyboard.current.sKey.isPressed) input.y -= 1;
            
//             // 左右移动 (A/D)
//             if (Keyboard.current.aKey.isPressed) input.x -= 1;
//             if (Keyboard.current.dKey.isPressed) input.x += 1;
//         }
        
//         // 归一化对角线移动
//         if (input.magnitude > 1f)
//         {
//             input.Normalize();
//         }
        
//         return input;
//     }

//     /// <summary>
//     /// 更新各种计时器
//     /// </summary>
//     private void UpdateTimers()
//     {
//         if (_jumpBufferTimer > 0) _jumpBufferTimer -= Time.deltaTime;
//         if (_coyoteTimer > 0) _coyoteTimer -= Time.deltaTime;
//     }
//     #endregion

//     #region 移动系统
//     /// <summary>
//     /// 处理角色移动逻辑
//     /// </summary>
//     private void HandleMovement()
//     {
//         // 处理奔跑输入
//         if (_runInput && !_isRunning)
//         {
//             SetRunning(true);
//         }
//         else if (!_runInput && _isRunning)
//         {
//             SetRunning(false);
//         }

//         // 处理瞄准输入
//         if (_aimInput && !_isAiming)
//         {
//             ToggleAim();
//         }

//         // 处理抓取输入
//         if (_grabInput)
//         {
//             if (grabber != null && !grabber.IsGrabbing)
//                 GrabObject();
//             else
//                 DropObject();
//         }

//         // 无输入时平滑减速
//         if (_moveInput.sqrMagnitude < 0.01f)
//         {
//             _currentSpeed = Mathf.SmoothDamp(_currentSpeed, 0f, ref _speedSmoothVelocity, movementSettings.speedSmoothTime);
//             return;
//         }

//         // 计算目标速度
//         float targetSpeed = GetTargetSpeed();
//         _currentSpeed = Mathf.SmoothDamp(_currentSpeed, targetSpeed, ref _speedSmoothVelocity, movementSettings.speedSmoothTime);

//         // 计算移动方向
//         Vector3 inputDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
        
//         if (inputDirection.magnitude >= 0.1f)
//         {
//             // 计算目标角度（考虑摄像机方向）
//             float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
//             float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, viewSettings.turnSmoothTime);
            
//             transform.rotation = Quaternion.Euler(0f, angle, 0f);

//             // 计算移动方向向量
//             Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
//             _moveDirection.x = moveDir.x * _currentSpeed * inverseDirection;
//             _moveDirection.z = moveDir.z * _currentSpeed * inverseDirection;
//         }
//     }

//     /// <summary>
//     /// 根据当前状态获取目标速度
//     /// </summary>
//     private float GetTargetSpeed()
//     {
//         if (!IsGrounded)
//             return _currentSpeed; // 空中保持当前速度

//         if (_isCrouching)
//             return movementSettings.crouchSpeed;
        
//         return _isRunning ? movementSettings.runSpeed : movementSettings.walkSpeed;
//     }

//     /// <summary>
//     /// 应用移动并处理碰撞
//     /// </summary>
//     private void ApplyMovement()
//     {
//         CollisionFlags flags = _characterController.Move(_moveDirection * Time.fixedDeltaTime);
        
//         // 处理头顶碰撞
//         if ((flags & CollisionFlags.Above) != 0 && _moveDirection.y > 0)
//         {
//             _moveDirection.y = 0f;
//         }
//     }
//     #endregion

//     #region 跳跃系统
//     /// <summary>
//     /// 处理跳跃逻辑
//     /// </summary>
//     private void HandleJumping()
//     {
//         // 地面检测和土狼时间
//         if (IsGrounded)
//         {
//             _coyoteTimeActive = true;
//             _coyoteTimer = jumpSettings.coyoteTime;
//             _airJumpCount = 0;
//             _moveDirection.y = -jumpSettings.stickToGroundForce;
//         }
//         else
//         {
//             _coyoteTimer -= Time.fixedDeltaTime;
//             if (_coyoteTimer <= 0f)
//             {
//                 _coyoteTimeActive = false;
//             }
//         }

//         // 跳跃缓冲处理
//         if (_jumpInput)
//         {
//             _jumpBuffered = true;
//             _jumpBufferTimer = jumpSettings.jumpBufferTime;
//         }

//         // 执行跳跃
//         if (CanJump())
//         {
//             PerformJump();
//         }
//     }

//     /// <summary>
//     /// 检查是否可以跳跃
//     /// </summary>
//     private bool CanJump()
//     {
//         if (!_jumpBuffered && !_jumpInput) return false;

//         bool canJumpFromGround = (_coyoteTimeActive || IsGrounded) && !_isJumping;
//         bool canAirJump = !IsGrounded && _airJumpCount < jumpSettings.maxAirJumps;

//         return canJumpFromGround || canAirJump;
//     }

//     /// <summary>
//     /// 执行跳跃动作
//     /// </summary>
//     private void PerformJump()
//     {
//         _moveDirection.y = jumpSettings.jumpSpeed;
        
//         if (!IsGrounded)
//         {
//             _airJumpCount++;
//         }

//         _isJumping = true;
//         _coyoteTimeActive = false;
//         _jumpBuffered = false;
//         _jumpInput = false;

//         PlayJumpSound();
//         PlayJumpParticles();

//         OnJumpStateChanged(true);
//     }

//     /// <summary>
//     /// 应用重力
//     /// </summary>
//     private void ApplyGravity()
//     {
//         if (!IsGrounded)
//         {
//             // 上升和下落使用不同的重力乘数
//             float gravityMultiplier = _moveDirection.y > 0 ? jumpSettings.gravityMultiplier : jumpSettings.fallGravityMultiplier;
//             _moveDirection.y += Physics.gravity.y * gravityMultiplier * Time.fixedDeltaTime;
//         }
//         else if (_moveDirection.y < 0)
//         {
//             // 地面吸附力
//             _moveDirection.y = -jumpSettings.stickToGroundForce;
//             _isJumping = false;
//         }
//     }
//     #endregion

//     #region 状态管理系统
//     /// <summary>
//     /// 更新地面检测状态
//     /// </summary>
//     private void UpdateGroundDetection()
//     {
//         if (IsGrounded)
//         {
//             _groundFrameCount++;
//             if (_groundFrameCount >= 2 && _isJumping)
//             {
//                 OnLand();
//             }
//         }
//         else
//         {
//             _groundFrameCount = 0;
//         }
//     }

//     /// <summary>
//     /// 更新摔落伤害检测
//     /// </summary>
//     private void UpdateFallDamage()
//     {
//         if (IsGrounded)
//         {
//             // 检查是否应该受到摔落伤害
//             if (_airTime > healthSettings.fallDamageThreshold)
//             {
//                 int damage = Mathf.RoundToInt((_airTime - healthSettings.fallDamageThreshold) * healthSettings.fallDamageMultiplier);
//                 TakeFallDamage(damage);
//             }
//             _airTime = 0f;
//             OnAirTimeChanged?.Invoke(0f);
//         }
//         else
//         {
//             _airTime += Time.fixedDeltaTime;
//             OnAirTimeChanged?.Invoke(_airTime);
//         }
//     }

//     /// <summary>
//     /// 更新摄像机视野
//     /// </summary>
//     private void UpdateCameraFOV()
//     {
//         if (_mainCamera == null) return;

//         // 根据奔跑状态调整视野
//         float targetFOV = _isRunning ? viewSettings.runFOV : viewSettings.baseFOV;
//         _targetFOV = Mathf.Lerp(_mainCamera.fieldOfView, targetFOV, Time.deltaTime * viewSettings.fovTransitionSpeed);
//         _mainCamera.fieldOfView = _targetFOV;
//     }

//     /// <summary>
//     /// 更新动画状态
//     /// </summary>
//     private void UpdateAnimation()
//     {
//         if (_animator == null) return;

//         // 移动动画
//         float moveMagnitude = new Vector3(_moveDirection.x, 0, _moveDirection.z).magnitude;
//         float normalizedSpeed = moveMagnitude / MaxSpeed;
//         _animator.SetFloat("Speed", normalizedSpeed, 0.1f, Time.deltaTime);
//         _animator.SetFloat("walkSpeed", Mathf.Clamp01(normalizedSpeed), 0.2f, Time.deltaTime);

//         // 状态动画
//         _animator.SetBool("IsGrounded", IsGrounded);
//         _animator.SetBool("Aim", _isAiming);
//         _animator.SetBool("IsAiming", _isAiming);
//         _animator.SetBool("IsCrouching", _isCrouching);
//         _animator.SetBool("IsRunning", _isRunning);
//         _animator.SetBool("IsJumping", _isJumping);
//     }

//     /// <summary>
//     /// 受到伤害
//     /// </summary>
//     public void TakeDamage(int damage)
//     {
//         if (!_isAlive || _godMode) return;

//         int previousHealth = _currentHealth;
//         _currentHealth = Mathf.Clamp(_currentHealth - damage, 0, healthSettings.maxHealth);
        
//         OnHealthChanged?.Invoke(_currentHealth, damage);

//         if (_currentHealth <= 0)
//         {
//             Die();
//         }
//     }

//     /// <summary>
//     /// 受到摔落伤害
//     /// </summary>
//     public void TakeFallDamage(int damage)
//     {
//         // 只有在正常重力下才计算摔落伤害
//         if (Physics.gravity.y < -9f)
//         {
//             TakeDamage(damage);
//         }
//     }

//     /// <summary>
//     /// 恢复生命值
//     /// </summary>
//     public void RestoreHealth(int amount)
//     {
//         if (!_isAlive) return;

//         int previousHealth = _currentHealth;
//         _currentHealth = Mathf.Clamp(_currentHealth + amount, 0, healthSettings.maxHealth);
        
//         OnHealthChanged?.Invoke(_currentHealth, _currentHealth - previousHealth);
//     }

//     /// <summary>
//     /// 自动恢复生命值
//     /// </summary>
//     private void AutoHeal()
//     {
//         if (_isAlive && _currentHealth < healthSettings.maxHealth - healthSettings.healAmount + 1)
//         {
//             RestoreHealth(healthSettings.healAmount);
//         }
//     }

//     /// <summary>
//     /// 死亡处理
//     /// </summary>
//     private void Die()
//     {
//         _isAlive = false;
//         OnDeath?.Invoke();

//         // 禁用输入
//         _inputActions.Player.Disable();

//         // 播放死亡效果
//         PlayDeathEffects();

//         // 生成布娃娃
//         SpawnRagdoll();

//         // 启动游戏结束序列
//         StartCoroutine(GameOverSequence());

//         Debug.Log("CompletePlayerController: 玩家死亡");
//     }

//     /// <summary>
//     /// 播放死亡特效
//     /// </summary>
//     private void PlayDeathEffects()
//     {
//         if (deathParticles != null)
//         {
//             deathParticles.Play();
//         }

//         if (landParticles != null)
//         {
//             landParticles.Play();
//         }
//     }

//     /// <summary>
//     /// 游戏结束序列
//     /// </summary>
//     private IEnumerator GameOverSequence()
//     {
//         Debug.Log("GameOverSequence: 开始游戏结束序列");
        
//         // 慢动作效果（注释掉的代码）
//         // FxManager.Instance?.SLowMo(0.33f);
        
//         // 播放死亡音效
//         // AudioManager.Instance?.PlayGlobalAudio(AudioManager.Instance.wasted);
        
//         // 显示游戏结束UI
//         // UIManager.Instance?.GameOver();
        
//         yield return new WaitForSeconds(2f);
        
//         // 重新开始游戏
//         // ProgressManager.Instance?.Restart();
//     }

//     /// <summary>
//     /// 生成布娃娃系统
//     /// </summary>
//     private void SpawnRagdoll()
//     {
//         Transform ragdollToUse = playerRagdoll != null ? playerRagdoll : ragdollSettings.ragdollTransform;
//         if (ragdollToUse == null)
//         {
//             Debug.LogWarning("Ragdoll transform 未分配!");
//             return;
//         }

//         // 设置布娃娃位置
//         ragdollToUse.position = transform.position - Vector3.up * 0.5f;
        
//         // 设置布娃娃摄像机角度
//         Transform camToUse = ragdollCam != null ? ragdollCam : ragdollSettings.ragdollCamera;
//         if (camToUse != null)
//         {
//             camToUse.rotation = _mainCamera.transform.rotation;
//         }
        
//         // 禁用玩家对象，启用布娃娃对象
//         gameObject.SetActive(false);
//         ragdollToUse.gameObject.SetActive(true);

//         // 应用死亡时的力
//         Rigidbody rootToUse = playerRoot != null ? playerRoot : ragdollSettings.rootRigidbody;
//         if (rootToUse != null)
//         {
//             Vector3 forceToUse = ragdollSettings.deathForce;
//             Vector3 worldForce = transform.TransformDirection(forceToUse);
//             rootToUse.velocity = worldForce;
//         }
//     }
//     #endregion

//     #region 公共接口
//     /// <summary>
//     /// 切换瞄准状态
//     /// </summary>
//     public void ToggleAim()
//     {
//         if (!_isAlive) return;

//         _isAiming = !_isAiming;
//         OnAimStateChanged?.Invoke(_isAiming);

//         // 瞄准时调整鼠标灵敏度
//         if (_isAiming)
//         {
//             mouseLook.SetSensitivity(viewSettings.aimSensitivityMultiplier);
//         }
//         else
//         {
//             mouseLook.ResetSensitivity();
//         }
//     }

//     /// <summary>
//     /// 设置奔跑状态
//     /// </summary>
//     public void SetRunning(bool running)
//     {
//         if (_isRunning == running) return;

//         _isRunning = running;
//         OnRunStateChanged?.Invoke(_isRunning);

//         // 奔跑时触发视野变化
//         if (running)
//         {
//             StartCoroutine(fovKick.FOVKickUp());
//         }
//         else
//         {
//             StartCoroutine(fovKick.FOVKickDown());
//         }
//     }

//     /// <summary>
//     /// 设置行走速度
//     /// </summary>
//     public void SetWalkSpeed(float speed)
//     {
//         movementSettings.walkSpeed = speed;
//         inverseDirection = (speed == 5f) ? -1f : 1f; // 特殊逻辑：速度为5时反向移动
//     }

//     /// <summary>
//     /// 设置奔跑速度
//     /// </summary>
//     public void SetRunSpeed(float speed)
//     {
//         movementSettings.runSpeed = speed;
//     }

//     /// <summary>
//     /// 切换上帝模式
//     /// </summary>
//     public void ToggleGodMode()
//     {
//         _godMode = !_godMode;
//         Debug.Log($"上帝模式: {(_godMode ? "开启" : "关闭")}");
//     }

//     /// <summary>
//     /// 重置视野
//     /// </summary>
//     public void ResetFOV()
//     {
//         if (armRig != null)
//         {
//             armRig.localPosition = Vector3.zero;
//             armRig.localEulerAngles = Vector3.zero;
//         }
        
//         if (_mainCamera != null)
//         {
//             _mainCamera.fieldOfView = viewSettings.baseFOV;
//             _targetFOV = viewSettings.baseFOV;
//         }
//     }

//     /// <summary>
//     /// 模糊摄像机效果
//     /// </summary>
//     public void BlurCam(bool blur)
//     {
//         if (_animator != null)
//         {
//             _animator.SetBool("ShowFx", blur);
//         }
//     }

//     /// <summary>
//     /// 复活玩家
//     /// </summary>
//     public void Revive()
//     {
//         _isAlive = true;
//         _currentHealth = healthSettings.maxHealth;
        
//         // 重置动画状态
//         if (_animator != null)
//         {
//             _animator.SetBool("Aim", false);
//             _animator.SetBool("ShowFx", false);
//             _animator.SetBool("IsJumping", false);
//         }

//         // 重新启用输入
//         _inputActions.Player.Enable();

//         OnHealthChanged?.Invoke(_currentHealth, 0);
//     }

//     // /// <summary>
//     // /// 设置可驾驶车辆
//     // /// </summary>
//     // public void SetCarToDrive(MobileInputGet car)
//     // {
//     //     _carToDrive = car;
//     // }
//     #endregion

//     #region 音频系统
//     /// <summary>
//     /// 更新音频系统
//     /// </summary>
//     private void UpdateAudio()
//     {
//         ProgressStepCycle();
//     }

//     /// <summary>
//     /// 处理脚步声周期
//     /// </summary>
//     private void ProgressStepCycle()
//     {
//         if (_characterController.velocity.sqrMagnitude > 0 && (_moveInput.x != 0 || _moveInput.y != 0))
//         {
//             float speedFactor = _isRunning ? movementSettings.runstepLenghten : 1f;
//             _stepCycle += (_characterController.velocity.magnitude + (_currentSpeed * speedFactor)) * Time.fixedDeltaTime;
//         }

//         if (_stepCycle > _nextStep)
//         {
//             _nextStep = _stepCycle + audioSettings.stepInterval;
//             PlayFootStepAudio();
//         }
//     }

//     /// <summary>
//     /// 播放脚步声
//     /// </summary>
//     private void PlayFootStepAudio()
//     {
//         if (!IsGrounded || audioSettings.footstepSounds == null || audioSettings.footstepSounds.Length == 0)
//             return;

//         int index = Random.Range(0, audioSettings.footstepSounds.Length);
//         AudioClip clip = audioSettings.footstepSounds[index];
        
//         if (clip != null && _audioSource != null)
//         {
//             _audioSource.volume = audioSettings.footstepVolume;
//             _audioSource.PlayOneShot(clip);
//         }
//     }

//     /// <summary>
//     /// 播放跳跃音效
//     /// </summary>
//     private void PlayJumpSound()
//     {
//         if (audioSettings.jumpSound != null && _audioSource != null)
//         {
//             _audioSource.PlayOneShot(audioSettings.jumpSound);
//         }
//     }

//     /// <summary>
//     /// 播放落地音效
//     /// </summary>
//     private void PlayLandSound()
//     {
//         if (audioSettings.landSound != null && _audioSource != null)
//         {
//             _audioSource.PlayOneShot(audioSettings.landSound);
//         }
//     }

//     /// <summary>
//     /// 播放跳跃粒子效果
//     /// </summary>
//     private void PlayJumpParticles()
//     {
//         if (jumpParticles != null)
//         {
//             jumpParticles.Play();
//         }
//     }

//     /// <summary>
//     /// 播放落地粒子效果
//     /// </summary>
//     private void PlayLandParticles()
//     {
//         if (landParticles != null)
//         {
//             landParticles.Play();
//         }
//     }
//     #endregion

//     #region 事件处理
//     /// <summary>
//     /// 落地处理
//     /// </summary>
//     private void OnLand()
//     {
//         PlayLandSound();
//         PlayLandParticles();
//         OnJumpStateChanged(false);
//     }

//     /// <summary>
//     /// 跳跃状态变化
//     /// </summary>
//     private void OnJumpStateChanged(bool jumping)
//     {
//         _animator?.SetBool("IsJumping", jumping);
        
//         if (!jumping)
//         {
//             _isJumping = false;
//         }
//     }

//     /// <summary>
//     /// 控制器碰撞处理
//     /// </summary>
//     private void OnControllerColliderHit(ControllerColliderHit hit)
//     {
//         Rigidbody rb = hit.collider.attachedRigidbody;

//         // 对碰撞的刚体施加力
//         if (_characterController.collisionFlags != CollisionFlags.Below && rb != null && !rb.isKinematic)
//         {
//             rb.AddForceAtPosition(_characterController.velocity * 0.1f, hit.point, ForceMode.Impulse);
//         }
//     }
//     #endregion

//     #region 抓取系统
//     /// <summary>
//     /// 抓取物体
//     /// </summary>
//     public void GrabObject()
//     {
//         if (grabber == null) return;

//         GameObject objectInView = grabber.GetObjectInView();
//         if (objectInView == null) return;

//         _grabbedRigidbody = objectInView.GetComponent<Rigidbody>();
//         if (_grabbedRigidbody == null)
//         {
//             _grabbedRigidbody = objectInView.AddComponent<Rigidbody>();
//         }

//         _grabbedRigidbody.velocity = Vector3.zero;
        
//         // 使用grabBody设置位置
//         if (grabBody != null)
//         {
//             objectInView.transform.position = grabBody.position;
//         }

//         // 选择关节类型
//         if (objectInView.GetComponent<CharacterJoint>() != null)
//         {
//             _grabbedFixedJoint = objectInView.GetComponent<FixedJoint>();
//             if (_grabbedFixedJoint == null)
//             {
//                 _grabbedFixedJoint = objectInView.AddComponent<FixedJoint>();
//             }
//             if (grabBody != null)
//             {
//                 _grabbedFixedJoint.connectedBody = grabBody;
//             }
//         }
//         else
//         {
//             _grabbedSpring = objectInView.GetComponent<SpringJoint>();
//             if (_grabbedSpring == null)
//             {
//                 _grabbedSpring = objectInView.AddComponent<SpringJoint>();
//             }
//             if (grabBody != null)
//             {
//                 _grabbedSpring.connectedBody = grabBody;
//             }
//             _grabbedSpring.spring = 5000f;
//             _grabbedSpring.damper = 1f;
//             _grabbedSpring.maxDistance = 0.01f;
//             _grabbedSpring.autoConfigureConnectedAnchor = false;
//             _grabbedSpring.connectedAnchor = Vector3.zero;
//         }

//         grabber.IsGrabbing = true;
//     }

//     /// <summary>
//     /// 释放抓取的物体
//     /// </summary>
//     public void DropObject()
//     {
//         if (_grabbedSpring != null)
//         {
//             Destroy(_grabbedSpring);
//             _grabbedSpring = null;
//         }
//         else if (_grabbedFixedJoint != null)
//         {
//             Destroy(_grabbedFixedJoint);
//             _grabbedFixedJoint = null;
//         }

//         if (grabber != null)
//         {
//             grabber.IsGrabbing = false;
//         }

//         _grabbedRigidbody = null;
//     }
//     #endregion

//     #region 游戏交互系统
//     /// <summary>
//     /// 触发器进入处理
//     /// </summary>
//     // private void OnTriggerEnter(Collider other)
//     // {
//     //     switch (other.tag)
//     //     {
//     //         case "CDoor":
//     //             HandleCarDoorEnter(other);
//     //             break;
//     //         case "Save":
//     //             HandleSavePoint();
//     //             break;
//     //         case "Inter":
//     //             HandleInteractionZone();
//     //             break;
//     //         case "Finish":
//     //             HandleFinishZone();
//     //             break;
//     //     }
//     // }

//     // /// <summary>
//     // /// 触发器退出处理
//     // /// </summary>
//     // private void OnTriggerExit(Collider other)
//     // {
//     //     switch (other.tag)
//     //     {
//     //         case "CDoor":
//     //             HandleCarDoorExit();
//     //             break;
//     //         case "Inter":
//     //             HandleInteractionZoneExit();
//     //             break;
//     //     }
//     // }

//     // /// <summary>
//     // /// 处理车辆门进入
//     // /// </summary>
//     // private void HandleCarDoorEnter(Collider carDoor)
//     // {
//     //     MobileInputGet car = carDoor.transform.parent.GetComponent<MobileInputGet>();
//     //     if (car != null)
//     //     {
//     //         _carToDrive = car;
//     //         // UIManager.Instance?.driveButton.SetActive(true);
//     //     }
//     // }

//     // /// <summary>
//     // /// 处理车辆门退出
//     // /// </summary>
//     // private void HandleCarDoorExit()
//     // {
//     //     _carToDrive = null;
//     //     // UIManager.Instance?.driveButton.SetActive(false);
//     // }

//     /// <summary>
//     /// 处理保存点
//     /// </summary>
//     private void HandleSavePoint()
//     {
//         // Inventory.Instance?.SaveGameAll();
//         // UIManager.Instance?.ShowMessage();
//     }

//     /// <summary>
//     /// 处理交互区域
//     /// </summary>
//     private void HandleInteractionZone()
//     {
//         // AIManager.Instance?.MinimizeDist();
//     }

//     /// <summary>
//     /// 处理交互区域退出
//     /// </summary>
//     private void HandleInteractionZoneExit()
//     {
//         // AIManager.Instance?.ResetDist();
//     }

//     /// <summary>
//     /// 处理完成区域
//     /// </summary>
//     private void HandleFinishZone()
//     {
//         // GameManager.Instance?.ActivateMarker(false);
//     }
//     #endregion

//     #region 清理方法
//     /// <summary>
//     /// 清理输入系统
//     /// </summary>
//     private void CleanupInputSystem()
//     {
//         if (_inputActions != null)
//         {
//             _inputActions.Player.Disable();
//             _inputActions.Dispose();
//         }
//     }

//     /// <summary>
//     /// 清理事件订阅
//     /// </summary>
//     private void CleanupEvents()
//     {
//         OnHealthChanged = null;
//         OnDeath = null;
//         OnAimStateChanged = null;
//         OnRunStateChanged = null;
//         OnCrouchStateChanged = null;
//         OnAirTimeChanged = null;
//     }
//     #endregion

//     #region 调试方法
//     /// <summary>
//     /// 获取调试信息
//     /// </summary>
//     // public string GetDebugInfo()
//     // {
//     //     return $"生命: {_currentHealth}/{healthSettings.maxHealth} | " +
//     //            $"速度: {_currentSpeed:F1} | " +
//     //            $"地面: {IsGrounded} | " +
//     //            $"跳跃: {_isJumping} | " +
//     //            $"瞄准: {_isAiming} | " +
//     //            $"上帝模式: {_godMode} | " +
//     //            $"空中时间: {_airTime:F1}s | " +
//     //            $"车辆: {(_carToDrive != null ? "可驾驶" : "无")}";
//     // }

//     /// <summary>
//     /// 绘制调试Gizmos
//     /// </summary>
//     private void OnDrawGizmosSelected()
//     {
//         if (!Application.isPlaying) return;

//         // 绘制移动方向
//         Gizmos.color = Color.blue;
//         Gizmos.DrawRay(transform.position, new Vector3(_moveDirection.x, 0, _moveDirection.z).normalized * 2f);

//         // 绘制地面检测
//         Gizmos.color = IsGrounded ? Color.green : Color.red;
//         Gizmos.DrawWireSphere(transform.position, 0.1f);
//     }
//     #endregion
// }


// using System.Collections;
// using UnityEngine;
// using UnityEngine.InputSystem;
// using InputSystem;
// using UnityStandardAssets.Utility;
// using UnityStandardAssets.Characters.FirstPerson;

// [RequireComponent(typeof(CharacterController))]
// [RequireComponent(typeof(AudioSource))]
// [RequireComponent(typeof(Animator))]
// public class CompletePlayerController : MonoBehaviour
// {
//     //玩家控制器，涵盖了移动、跳跃、视角、音频、健康、布娃娃、抓取、交互等多个系统。
//     #region 配置数据类
//     /// <summary>
//     /// 移动相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class MovementSettings
//     {
//         [Header("移动参数")]
//         public float walkSpeed = 5.0f;           // 行走速度
//         public float runSpeed = 10.0f;           // 奔跑速度
//         public float crouchSpeed = 2.5f;         // 下蹲速度
//         public float airControl = 0.3f;          // 空中控制系数
//         [Range(0f, 1f)] public float runstepLenghten = 0.7f;  // 奔跑时步长延长系数
//         public float speedSmoothTime = 0.1f;     // 速度平滑过渡时间
        
//     }

//     /// <summary>
//     /// 跳跃相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class JumpSettings
//     {
//         [Header("跳跃参数")]
//         public float jumpSpeed = 8.0f;           // 跳跃速度
//         public float stickToGroundForce = 10.0f; // 地面吸附力
//         public float gravityMultiplier = 2.0f;   // 重力乘数
//         public float fallGravityMultiplier = 3.0f; // 下落重力乘数
//         public int maxAirJumps = 0;              // 最大空中跳跃次数
//         public float coyoteTime = 0.1f;          // 土狼时间（离开地面后仍可跳跃的时间）
//         public float jumpBufferTime = 0.1f;      // 跳跃缓冲时间（提前按跳跃的有效时间）
//     }

//     /// <summary>
//     /// 视角相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class ViewSettings
//     {
//         [Header("视角参数")]
//         public float turnSmoothTime = 0.1f;      // 转向平滑时间
//         public float baseFOV = 60f;              // 基础视野
//         public float runFOV = 65f;               // 奔跑时视野
//         public float fovTransitionSpeed = 2f;    // 视野过渡速度
//         public float aimSensitivityMultiplier = 0.5f; // 瞄准时鼠标灵敏度乘数
//     }

//     /// <summary>
//     /// 音频相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class AudioSettings
//     {
//         [Header("音效参数")]
//         public float footstepVolume = 1f;        // 脚步声音量
//         public float stepInterval = 0.5f;        // 脚步间隔时间
//         public AudioClip[] footstepSounds;       // 脚步声数组
//         public AudioClip jumpSound;              // 跳跃音效
//         public AudioClip landSound;              // 落地音效
//     }

//     /// <summary>
//     /// 生命值相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class HealthSettings
//     {
//         [Header("健康参数")]
//         public int maxHealth = 100;              // 最大生命值
//         public float fallDamageThreshold = 3f;   // 摔落伤害阈值
//         public float fallDamageMultiplier = 8f;  // 摔落伤害乘数
//         public float healInterval = 8f;          // 自动恢复间隔
//         public int healAmount = 3;               // 每次恢复量
//     }

//     /// <summary>
//     /// 布娃娃系统参数配置
//     /// </summary>
//     [System.Serializable]
//     public class RagdollSettings
//     {
//         [Header("布娃娃设置")]
//         public Transform ragdollTransform;       // 布娃娃变换组件
//         public Transform ragdollCamera;          // 布娃娃摄像机
//         public Rigidbody rootRigidbody;          // 根刚体组件
//         public Vector3 deathForce = new Vector3(0, 5f, 5f); // 死亡时施加的力
//     }

//     /// <summary>
//     /// 游戏相关参数配置
//     /// </summary>
//     [System.Serializable]
//     public class GameSettings
//     {
//         [Header("游戏设置")]
//         public float normalWalkSpeed = 9f;       // 正常行走速度
//     }
//     #endregion

//     #region 序列化字段
//     [Header("配置引用")]
//     [SerializeField] private MovementSettings movementSettings = new MovementSettings();
//     [SerializeField] private JumpSettings jumpSettings = new JumpSettings();
//     [SerializeField] private ViewSettings viewSettings = new ViewSettings();
//     [SerializeField] private AudioSettings audioSettings = new AudioSettings();
//     [SerializeField] private HealthSettings healthSettings = new HealthSettings();
//     [SerializeField] private RagdollSettings ragdollSettings = new RagdollSettings();
//     [SerializeField] private GameSettings gameSettings = new GameSettings();

//     [Header("组件引用")]
//     [SerializeField] private MouseLook mouseLook = new MouseLook();          // 鼠标视角控制
//     [SerializeField] private FOVKick fovKick = new FOVKick();                // 视野冲击效果
//     [SerializeField] private CurveControlledBob headBob = new CurveControlledBob(); // 头部摆动效果
//     [SerializeField] private LerpControlledBob jumpBob = new LerpControlledBob();   // 跳跃摆动效果

//     [Header("引用对象")]
//     [SerializeField] private Transform playerRagdoll;    // 玩家布娃娃对象
//     [SerializeField] private Transform ragdollCam;       // 布娃娃摄像机
//     [SerializeField] private Rigidbody playerRoot;       // 玩家根刚体
//     [SerializeField] private Rigidbody grabBody;         // 抓取物体的刚体参考点
//     [SerializeField] private Transform armRig;           // 手臂装备
//     [SerializeField] private Grabber grabber;            // 抓取组件

//     [Header("特效引用")]
//     [SerializeField] private ParticleSystem landParticles;   // 落地粒子效果
//     [SerializeField] private ParticleSystem jumpParticles;   // 跳跃粒子效果
//     [SerializeField] private ParticleSystem deathParticles;  // 死亡粒子效果
//     #endregion

//     #region 私有变量
//     // 组件引用
//     private Camera _mainCamera;                   // 主摄像机
//     private CharacterController _characterController; // 角色控制器
//     private AudioSource _audioSource;             // 音频源
//     private Animator _animator;                   // 动画控制器

//     // 输入系统
//     private PlayerInputActions _inputActions;     // 输入动作资源
//     private Vector2 _moveInput;                   // 移动输入
//     private Vector2 _lookInput;                   // 视角输入
//     private bool _jumpInput;                      // 跳跃输入
//     private bool _runInput;                       // 奔跑输入
//     private bool _aimInput;                       // 瞄准输入
//     private bool _grabInput;                      // 抓取输入
//     private bool _selfieInput;                    // 自拍模式输入（保留未使用）

//     // 移动状态
//     private Vector3 _moveDirection = Vector3.zero; // 移动方向向量
//     private float _currentSpeed;                  // 当前速度
//     private float _speedSmoothVelocity;           // 速度平滑速度

//     // 跳跃状态
//     private bool _jumpBuffered;                   // 跳跃缓冲标志
//     private float _jumpBufferTimer;               // 跳跃缓冲计时器
//     private bool _coyoteTimeActive;               // 土狼时间激活标志
//     private float _coyoteTimer;                   // 土狼时间计时器
//     private int _airJumpCount;                    // 空中跳跃计数
//     private bool _isJumping;                      // 跳跃状态标志

//     // 视角状态
//     private Vector3 _originalCameraPosition;      // 摄像机原始位置
//     private float _targetFOV;                     // 目标视野值

//     // 音频状态
//     private float _stepCycle;                     // 脚步周期
//     private float _nextStep;                      // 下一步时间

//     // 角色状态
//     private int _currentHealth;                   // 当前生命值
//     private bool _isAlive = true;                 // 生存状态
//     private bool _isAiming = false;               // 瞄准状态
//     private bool _isRunning = false;              // 奔跑状态
//     private bool _isCrouching = false;            // 下蹲状态
//     private bool _inSelfieMode = false;           // 自拍模式状态（保留未使用）
//     private bool _godMode = false;                // 上帝模式
//     private float _airTime;                       // 空中时间（用于摔落伤害计算）
//     private int _groundFrameCount;                // 地面帧计数（用于落地检测）

//     // 抓取系统
//     private SpringJoint _grabbedSpring;           // 抓取的弹簧关节
//     private FixedJoint _grabbedFixedJoint;        // 抓取的固定关节
//     private Rigidbody _grabbedRigidbody;          // 抓取的刚体

//     // 游戏状态
//     //private MobileInputGet _carToDrive;           // 可驾驶的车辆

//     // 事件系统
//     public event System.Action<int, int> OnHealthChanged;    // 生命值变化事件
//     public event System.Action OnDeath;                      // 死亡事件
//     public event System.Action<bool> OnAimStateChanged;      // 瞄准状态变化事件
//     public event System.Action<bool> OnRunStateChanged;      // 奔跑状态变化事件
//     public event System.Action<bool> OnCrouchStateChanged;   // 下蹲状态变化事件
//     public event System.Action<float> OnAirTimeChanged;      // 空中时间变化事件

//     [HideInInspector] public float inverseDirection = 1f;    // 反向移动方向（用于特殊移动）
//     #endregion

//     #region 属性
//     public bool IsAlive => _isAlive;                          // 生存状态
//     public bool IsAiming => _isAiming;                        // 瞄准状态
//     public int Health => _currentHealth;                      // 当前生命值
//     public int MaxHealth => healthSettings.maxHealth;         // 最大生命值
//     public bool IsGrounded => _characterController.isGrounded; // 地面检测
//     public bool GodMode => _godMode;                          // 上帝模式状态
//     public float CurrentSpeed => _currentSpeed;               // 当前速度
//     public float MaxSpeed => _isRunning ? movementSettings.runSpeed : movementSettings.walkSpeed; // 最大速度
//     public Vector3 Velocity => _characterController.velocity; // 角色速度
//     public CharacterController Controller => _characterController; // 角色控制器引用
//     //public MobileInputGet CarToDrive => _carToDrive;          // 可驾驶车辆
//     #endregion

//     #region 生命周期方法
//     /// <summary>
//     /// 初始化组件和系统
//     /// </summary>
//     private void Awake()
//     {
//         InitializeComponents();
//         InitializeInputSystem();
//         InitializeSettings();
//     }

//     /// <summary>
//     /// 初始化所有必要的组件引用
//     /// </summary>
//     private void InitializeComponents()
//     {
//         _characterController = GetComponent<CharacterController>();
//         _mainCamera = Camera.main;
//         _audioSource = GetComponent<AudioSource>();
//         _animator = GetComponent<Animator>();

//         if (_mainCamera == null)
//         {
//             Debug.LogError("CompletePlayerController: 未找到主摄像机!");
//         }

//         if (_audioSource == null)
//         {
//             Debug.LogWarning("CompletePlayerController: 未找到AudioSource组件!");
//         }

//         // 自动查找Grabber组件
//         if (grabber == null)
//             grabber = GetComponentInChildren<Grabber>();
//     }

//     /// <summary>
//     /// 初始化输入系统
//     /// </summary>
//     private void InitializeInputSystem()
//     {
//         _inputActions = new PlayerInputActions();
//         _inputActions.Player.Enable();
//     }

//     /// <summary>
//     /// 初始化游戏设置和状态
//     /// </summary>
//     private void InitializeSettings()
//     {
//         _currentHealth = healthSettings.maxHealth;
//         _originalCameraPosition = _mainCamera.transform.localPosition;
//         _targetFOV = viewSettings.baseFOV;

//         // 初始化组件
//         fovKick.Setup(_mainCamera);
//         headBob.Setup(_mainCamera, audioSettings.stepInterval);
//         //mouseLook.Init(transform, _mainCamera.transform);

//         // 设置光标
//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;

//         // 启动自动恢复生命值
//         if (healthSettings.healAmount > 0)
//         {
//             InvokeRepeating(nameof(AutoHeal), healthSettings.healInterval, healthSettings.healInterval);
//         }
//     }

//     /// <summary>
//     /// 游戏开始时的初始化
//     /// </summary>
//     private void Start()
//     {
//         Debug.Log("CompletePlayerController: 初始化完成");
//     }

//     /// <summary>
//     /// 每帧更新输入、视角和动画
//     /// </summary>
//     private void Update()
//     {
//         if (!_isAlive) return;

//         ReadInput();
//         UpdateTimers();
//         UpdateCameraFOV();
//         UpdateAnimation();
//         UpdateViewRotation();
//     }

//     /// <summary>
//     /// 固定时间步长更新物理相关逻辑
//     /// </summary>
//     private void FixedUpdate()
//     {
//         if (!_isAlive) return;

//         HandleMovement();
//         HandleJumping();
//         ApplyGravity();
//         UpdateGroundDetection();
//         UpdateFallDamage();
//         ApplyMovement();
//         UpdateAudio();
//     }

//     /// <summary>
//     /// 启用时激活输入系统
//     /// </summary>
//     private void OnEnable()
//     {
//         _inputActions?.Player.Enable();
//     }

//     /// <summary>
//     /// 禁用时停用输入系统
//     /// </summary>
//     private void OnDisable()
//     {
//         _inputActions?.Player.Disable();
//     }

//     /// <summary>
//     /// 销毁时清理资源
//     /// </summary>
//     private void OnDestroy()
//     {
//         CleanupInputSystem();
//         CleanupEvents();
//     }
//     #endregion

//     #region 输入处理
//     /// <summary>
//     /// 读取玩家输入
//     /// </summary>
//     private void ReadInput()
//     {
//         // 使用手动移动输入处理
//         _moveInput = GetManualMoveInput();
        
//         // 其他输入正常使用Input System
//         _lookInput = _inputActions.Player.Look.ReadValue<Vector2>();
//         _jumpInput = _inputActions.Player.Jump.triggered;
//         _runInput = _inputActions.Player.Run.IsPressed();
//         _aimInput = _inputActions.Player.Aim.triggered;
//         _grabInput = _inputActions.Player.Grab.triggered;
//     }

//     private Vector2 GetManualMoveInput()
//     {
//         Vector2 input = Vector2.zero;
        
//         if (Keyboard.current != null)
//         {
//             // 前进/后退 (W/S)
//             if (Keyboard.current.wKey.isPressed) input.y += 1;
//             if (Keyboard.current.sKey.isPressed) input.y -= 1;
            
//             // 左右移动 (A/D)
//             if (Keyboard.current.aKey.isPressed) input.x -= 1;
//             if (Keyboard.current.dKey.isPressed) input.x += 1;
//         }
        
//         // 归一化对角线移动
//         if (input.magnitude > 1f)
//         {
//             input.Normalize();
//         }
        
//         return input;
//     }

//     /// <summary>
//     /// 更新各种计时器
//     /// </summary>
//     private void UpdateTimers()
//     {
//         if (_jumpBufferTimer > 0) _jumpBufferTimer -= Time.deltaTime;
//         if (_coyoteTimer > 0) _coyoteTimer -= Time.deltaTime;
//     }

//     private void UpdateViewRotation()
//     {
//         if (!_isAlive) return;
        
//         // 使用MouseLook处理视角旋转
//         mouseLook.LookRotation(transform, _mainCamera.transform, _lookInput);
//     }
//     #endregion

//     #region 移动系统 (修改部分)
// /// <summary>
// /// 处理角色移动逻辑
// /// </summary>
// private void HandleMovement()
// {
//     // 处理奔跑输入
//     if (_runInput && !_isRunning)
//     {
//         SetRunning(true);
//     }
//     else if (!_runInput && _isRunning)
//     {
//         SetRunning(false);
//     }

//     // 处理瞄准输入
//     if (_aimInput && !_isAiming)
//     {
//         ToggleAim();
//     }

//     // 处理抓取输入
//     if (_grabInput)
//     {
//         if (grabber != null && !grabber.IsGrabbing)
//             GrabObject();
//         else
//             DropObject();
//     }

//     // FPS风格移动：基于摄像机方向计算移动，不改变角色朝向
//     Vector3 inputDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
    
//     // 计算目标速度
//     float targetSpeed = GetTargetSpeed();
    
//     // 根据是否在地面采用不同的速度控制
//     if (IsGrounded)
//     {
//         // 地面移动：无输入时立即停止
//         if (inputDirection.magnitude < 0.1f)
//         {
//             _currentSpeed = 0f;
//         }
//         else
//         {
//             // 地面有输入时，快速加速到目标速度
//             _currentSpeed = Mathf.SmoothDamp(_currentSpeed, targetSpeed, ref _speedSmoothVelocity, movementSettings.speedSmoothTime);
//         }
//     }
//     else
//     {
//         // 空中移动：保持惯性，可以轻微调整方向
//         if (inputDirection.magnitude > 0.1f)
//         {
//             // 空中轻微控制
//             _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, movementSettings.airControl * Time.fixedDeltaTime);
//         }
//         // 空中无输入时，保持当前速度（惯性）
//     }

//     // 计算移动方向
//     if (inputDirection.magnitude >= 0.1f || !IsGrounded)
//     {
//         // 获取摄像机的前向和右向向量（忽略Y轴）
//         Vector3 cameraForward = _mainCamera.transform.forward;
//         Vector3 cameraRight = _mainCamera.transform.right;
//         cameraForward.y = 0f;
//         cameraRight.y = 0f;
//         cameraForward.Normalize();
//         cameraRight.Normalize();

//         // 计算相对于摄像机的移动方向
//         Vector3 moveDir = (cameraForward * inputDirection.z + cameraRight * inputDirection.x).normalized;
        
//         // 在地面时，完全按照输入方向移动
//         // 在空中时，如果无输入，保持原方向；如果有输入，轻微调整方向
//         if (IsGrounded || inputDirection.magnitude >= 0.1f)
//         {
//             _moveDirection.x = moveDir.x * _currentSpeed * inverseDirection;
//             _moveDirection.z = moveDir.z * _currentSpeed * inverseDirection;
//         }
//         // 空中无输入时，不改变移动方向（保持惯性）
//     }
//     else if (IsGrounded)
//     {
//         // 地面无输入时，停止移动
//         _moveDirection.x = 0f;
//         _moveDirection.z = 0f;
//     }
// }

// /// <summary>
// /// 根据当前状态获取目标速度
// /// </summary>
// private float GetTargetSpeed()
// {
//     if (!IsGrounded)
//         return _currentSpeed; // 空中保持当前速度（惯性）

//     if (_isCrouching)
//         return movementSettings.crouchSpeed;
    
//     return _isRunning ? movementSettings.runSpeed : movementSettings.walkSpeed;
// }

// /// <summary>
// /// 应用移动并处理碰撞
// /// </summary>
// private void ApplyMovement()
// {
//     CollisionFlags flags = _characterController.Move(_moveDirection * Time.fixedDeltaTime);
    
//     // 处理头顶碰撞
//     if ((flags & CollisionFlags.Above) != 0 && _moveDirection.y > 0)
//     {
//         _moveDirection.y = 0f;
//     }
// }
// #endregion

//     #region 跳跃系统
//     /// <summary>
//     /// 处理跳跃逻辑
//     /// </summary>
//     private void HandleJumping()
//     {
//         // 地面检测和土狼时间
//         if (IsGrounded)
//         {
//             _coyoteTimeActive = true;
//             _coyoteTimer = jumpSettings.coyoteTime;
//             _airJumpCount = 0;
//             _moveDirection.y = -jumpSettings.stickToGroundForce;
//         }
//         else
//         {
//             _coyoteTimer -= Time.fixedDeltaTime;
//             if (_coyoteTimer <= 0f)
//             {
//                 _coyoteTimeActive = false;
//             }
//         }

//         // 跳跃缓冲处理
//         if (_jumpInput)
//         {
//             _jumpBuffered = true;
//             _jumpBufferTimer = jumpSettings.jumpBufferTime;
//         }

//         // 执行跳跃
//         if (CanJump())
//         {
//             PerformJump();
//         }
//     }

//     /// <summary>
//     /// 检查是否可以跳跃
//     /// </summary>
//     private bool CanJump()
//     {
//         if (!_jumpBuffered && !_jumpInput) return false;

//         bool canJumpFromGround = (_coyoteTimeActive || IsGrounded) && !_isJumping;
//         bool canAirJump = !IsGrounded && _airJumpCount < jumpSettings.maxAirJumps;

//         return canJumpFromGround || canAirJump;
//     }

//     /// <summary>
//     /// 执行跳跃动作
//     /// </summary>
//     private void PerformJump()
//     {
//         _moveDirection.y = jumpSettings.jumpSpeed;
        
//         if (!IsGrounded)
//         {
//             _airJumpCount++;
//         }

//         _isJumping = true;
//         _coyoteTimeActive = false;
//         _jumpBuffered = false;
//         _jumpInput = false;

//         PlayJumpSound();
//         PlayJumpParticles();

//         OnJumpStateChanged(true);
//     }

//     /// <summary>
//     /// 应用重力
//     /// </summary>
//     private void ApplyGravity()
//     {
//         if (!IsGrounded)
//         {
//             // 上升和下落使用不同的重力乘数
//             float gravityMultiplier = _moveDirection.y > 0 ? jumpSettings.gravityMultiplier : jumpSettings.fallGravityMultiplier;
//             _moveDirection.y += Physics.gravity.y * gravityMultiplier * Time.fixedDeltaTime;
//         }
//         else if (_moveDirection.y < 0)
//         {
//             // 地面吸附力
//             _moveDirection.y = -jumpSettings.stickToGroundForce;
//             _isJumping = false;
//         }
//     }
//     #endregion

//     #region 状态管理系统
//     /// <summary>
//     /// 更新地面检测状态
//     /// </summary>
//     private void UpdateGroundDetection()
//     {
//         if (IsGrounded)
//         {
//             _groundFrameCount++;
//             if (_groundFrameCount >= 2 && _isJumping)
//             {
//                 OnLand();
//             }
//         }
//         else
//         {
//             _groundFrameCount = 0;
//         }
//     }

//     /// <summary>
//     /// 更新摔落伤害检测
//     /// </summary>
//     private void UpdateFallDamage()
//     {
//         if (IsGrounded)
//         {
//             // 检查是否应该受到摔落伤害
//             if (_airTime > healthSettings.fallDamageThreshold)
//             {
//                 int damage = Mathf.RoundToInt((_airTime - healthSettings.fallDamageThreshold) * healthSettings.fallDamageMultiplier);
//                 TakeFallDamage(damage);
//             }
//             _airTime = 0f;
//             OnAirTimeChanged?.Invoke(0f);
//         }
//         else
//         {
//             _airTime += Time.fixedDeltaTime;
//             OnAirTimeChanged?.Invoke(_airTime);
//         }
//     }

//     /// <summary>
//     /// 更新摄像机视野
//     /// </summary>
//     private void UpdateCameraFOV()
//     {
//         if (_mainCamera == null) return;

//         // 根据奔跑状态调整视野
//         float targetFOV = _isRunning ? viewSettings.runFOV : viewSettings.baseFOV;
//         _targetFOV = Mathf.Lerp(_mainCamera.fieldOfView, targetFOV, Time.deltaTime * viewSettings.fovTransitionSpeed);
//         _mainCamera.fieldOfView = _targetFOV;
//     }

//     /// <summary>
//     /// 更新动画状态
//     /// </summary>
//     private void UpdateAnimation()
//     {
//         if (_animator == null) return;

//         // 移动动画
//         float moveMagnitude = new Vector3(_moveDirection.x, 0, _moveDirection.z).magnitude;
//         float normalizedSpeed = moveMagnitude / MaxSpeed;
//         _animator.SetFloat("Speed", normalizedSpeed, 0.1f, Time.deltaTime);
//         _animator.SetFloat("walkSpeed", Mathf.Clamp01(normalizedSpeed), 0.2f, Time.deltaTime);

//         // 状态动画
//         _animator.SetBool("IsGrounded", IsGrounded);
//         _animator.SetBool("Aim", _isAiming);
//         _animator.SetBool("IsAiming", _isAiming);
//         _animator.SetBool("IsCrouching", _isCrouching);
//         _animator.SetBool("IsRunning", _isRunning);
//         _animator.SetBool("IsJumping", _isJumping);
//     }

//     /// <summary>
//     /// 受到伤害
//     /// </summary>
//     public void TakeDamage(int damage)
//     {
//         if (!_isAlive || _godMode) return;

//         int previousHealth = _currentHealth;
//         _currentHealth = Mathf.Clamp(_currentHealth - damage, 0, healthSettings.maxHealth);
        
//         OnHealthChanged?.Invoke(_currentHealth, damage);

//         if (_currentHealth <= 0)
//         {
//             Die();
//         }
//     }

//     /// <summary>
//     /// 受到摔落伤害
//     /// </summary>
//     public void TakeFallDamage(int damage)
//     {
//         // 只有在正常重力下才计算摔落伤害
//         if (Physics.gravity.y < -9f)
//         {
//             TakeDamage(damage);
//         }
//     }

//     /// <summary>
//     /// 恢复生命值
//     /// </summary>
//     public void RestoreHealth(int amount)
//     {
//         if (!_isAlive) return;

//         int previousHealth = _currentHealth;
//         _currentHealth = Mathf.Clamp(_currentHealth + amount, 0, healthSettings.maxHealth);
        
//         OnHealthChanged?.Invoke(_currentHealth, _currentHealth - previousHealth);
//     }

//     /// <summary>
//     /// 自动恢复生命值
//     /// </summary>
//     private void AutoHeal()
//     {
//         if (_isAlive && _currentHealth < healthSettings.maxHealth - healthSettings.healAmount + 1)
//         {
//             RestoreHealth(healthSettings.healAmount);
//         }
//     }

//     /// <summary>
//     /// 死亡处理
//     /// </summary>
//     private void Die()
//     {
//         _isAlive = false;
//         OnDeath?.Invoke();

//         // 禁用输入
//         _inputActions.Player.Disable();

//         // 播放死亡效果
//         PlayDeathEffects();

//         // 生成布娃娃
//         SpawnRagdoll();

//         // 启动游戏结束序列
//         StartCoroutine(GameOverSequence());

//         Debug.Log("CompletePlayerController: 玩家死亡");
//     }

//     /// <summary>
//     /// 播放死亡特效
//     /// </summary>
//     private void PlayDeathEffects()
//     {
//         if (deathParticles != null)
//         {
//             deathParticles.Play();
//         }

//         if (landParticles != null)
//         {
//             landParticles.Play();
//         }
//     }

//     /// <summary>
//     /// 游戏结束序列
//     /// </summary>
//     private IEnumerator GameOverSequence()
//     {
//         Debug.Log("GameOverSequence: 开始游戏结束序列");
        
//         // 慢动作效果（注释掉的代码）
//         // FxManager.Instance?.SLowMo(0.33f);
        
//         // 播放死亡音效
//         // AudioManager.Instance?.PlayGlobalAudio(AudioManager.Instance.wasted);
        
//         // 显示游戏结束UI
//         // UIManager.Instance?.GameOver();
        
//         yield return new WaitForSeconds(2f);
        
//         // 重新开始游戏
//         // ProgressManager.Instance?.Restart();
//     }

//     /// <summary>
//     /// 生成布娃娃系统
//     /// </summary>
//     private void SpawnRagdoll()
//     {
//         Transform ragdollToUse = playerRagdoll != null ? playerRagdoll : ragdollSettings.ragdollTransform;
//         if (ragdollToUse == null)
//         {
//             Debug.LogWarning("Ragdoll transform 未分配!");
//             return;
//         }

//         // 设置布娃娃位置
//         ragdollToUse.position = transform.position - Vector3.up * 0.5f;
        
//         // 设置布娃娃摄像机角度
//         Transform camToUse = ragdollCam != null ? ragdollCam : ragdollSettings.ragdollCamera;
//         if (camToUse != null)
//         {
//             camToUse.rotation = _mainCamera.transform.rotation;
//         }
        
//         // 禁用玩家对象，启用布娃娃对象
//         gameObject.SetActive(false);
//         ragdollToUse.gameObject.SetActive(true);

//         // 应用死亡时的力
//         Rigidbody rootToUse = playerRoot != null ? playerRoot : ragdollSettings.rootRigidbody;
//         if (rootToUse != null)
//         {
//             Vector3 forceToUse = ragdollSettings.deathForce;
//             Vector3 worldForce = transform.TransformDirection(forceToUse);
//             rootToUse.velocity = worldForce;
//         }
//     }
//     #endregion

//     #region 公共接口
//     /// <summary>
//     /// 切换瞄准状态
//     /// </summary>
//     public void ToggleAim()
//     {
//         if (!_isAlive) return;

//         _isAiming = !_isAiming;
//         OnAimStateChanged?.Invoke(_isAiming);

//         // 瞄准时调整鼠标灵敏度
//         if (_isAiming)
//         {
//             mouseLook.SetSensitivity(viewSettings.aimSensitivityMultiplier);
//         }
//         else
//         {
//             mouseLook.ResetSensitivity();
//         }
//     }

//     /// <summary>
//     /// 设置奔跑状态
//     /// </summary>
//     public void SetRunning(bool running)
//     {
//         if (_isRunning == running) return;

//         _isRunning = running;
//         OnRunStateChanged?.Invoke(_isRunning);

//         // 奔跑时触发视野变化
//         if (running)
//         {
//             StartCoroutine(fovKick.FOVKickUp());
//         }
//         else
//         {
//             StartCoroutine(fovKick.FOVKickDown());
//         }
//     }

//     /// <summary>
//     /// 设置行走速度
//     /// </summary>
//     public void SetWalkSpeed(float speed)
//     {
//         movementSettings.walkSpeed = speed;
//         inverseDirection = (speed == 5f) ? -1f : 1f; // 特殊逻辑：速度为5时反向移动
//     }

//     /// <summary>
//     /// 设置奔跑速度
//     /// </summary>
//     public void SetRunSpeed(float speed)
//     {
//         movementSettings.runSpeed = speed;
//     }

//     /// <summary>
//     /// 切换上帝模式
//     /// </summary>
//     public void ToggleGodMode()
//     {
//         _godMode = !_godMode;
//         Debug.Log($"上帝模式: {(_godMode ? "开启" : "关闭")}");
//     }

//     /// <summary>
//     /// 重置视野
//     /// </summary>
//     public void ResetFOV()
//     {
//         if (armRig != null)
//         {
//             armRig.localPosition = Vector3.zero;
//             armRig.localEulerAngles = Vector3.zero;
//         }
        
//         if (_mainCamera != null)
//         {
//             _mainCamera.fieldOfView = viewSettings.baseFOV;
//             _targetFOV = viewSettings.baseFOV;
//         }
//     }

//     /// <summary>
//     /// 模糊摄像机效果
//     /// </summary>
//     public void BlurCam(bool blur)
//     {
//         if (_animator != null)
//         {
//             _animator.SetBool("ShowFx", blur);
//         }
//     }

//     /// <summary>
//     /// 复活玩家
//     /// </summary>
//     public void Revive()
//     {
//         _isAlive = true;
//         _currentHealth = healthSettings.maxHealth;
        
//         // 重置动画状态
//         if (_animator != null)
//         {
//             _animator.SetBool("Aim", false);
//             _animator.SetBool("ShowFx", false);
//             _animator.SetBool("IsJumping", false);
//         }

//         // 重新启用输入
//         _inputActions.Player.Enable();

//         OnHealthChanged?.Invoke(_currentHealth, 0);
//     }

//     // /// <summary>
//     // /// 设置可驾驶车辆
//     // /// </summary>
//     // public void SetCarToDrive(MobileInputGet car)
//     // {
//     //     _carToDrive = car;
//     // }
//     #endregion

//     #region 音频系统
//     /// <summary>
//     /// 更新音频系统
//     /// </summary>
//     private void UpdateAudio()
//     {
//         ProgressStepCycle();
//     }

//     /// <summary>
//     /// 处理脚步声周期
//     /// </summary>
//     private void ProgressStepCycle()
//     {
//         if (_characterController.velocity.sqrMagnitude > 0 && (_moveInput.x != 0 || _moveInput.y != 0))
//         {
//             float speedFactor = _isRunning ? movementSettings.runstepLenghten : 1f;
//             _stepCycle += (_characterController.velocity.magnitude + (_currentSpeed * speedFactor)) * Time.fixedDeltaTime;
//         }

//         if (_stepCycle > _nextStep)
//         {
//             _nextStep = _stepCycle + audioSettings.stepInterval;
//             PlayFootStepAudio();
//         }
//     }

//     /// <summary>
//     /// 播放脚步声
//     /// </summary>
//     private void PlayFootStepAudio()
//     {
//         if (!IsGrounded || audioSettings.footstepSounds == null || audioSettings.footstepSounds.Length == 0)
//             return;

//         int index = Random.Range(0, audioSettings.footstepSounds.Length);
//         AudioClip clip = audioSettings.footstepSounds[index];
        
//         if (clip != null && _audioSource != null)
//         {
//             _audioSource.volume = audioSettings.footstepVolume;
//             _audioSource.PlayOneShot(clip);
//         }
//     }

//     /// <summary>
//     /// 播放跳跃音效
//     /// </summary>
//     private void PlayJumpSound()
//     {
//         if (audioSettings.jumpSound != null && _audioSource != null)
//         {
//             _audioSource.PlayOneShot(audioSettings.jumpSound);
//         }
//     }

//     /// <summary>
//     /// 播放落地音效
//     /// </summary>
//     private void PlayLandSound()
//     {
//         if (audioSettings.landSound != null && _audioSource != null)
//         {
//             _audioSource.PlayOneShot(audioSettings.landSound);
//         }
//     }

//     /// <summary>
//     /// 播放跳跃粒子效果
//     /// </summary>
//     private void PlayJumpParticles()
//     {
//         if (jumpParticles != null)
//         {
//             jumpParticles.Play();
//         }
//     }

//     /// <summary>
//     /// 播放落地粒子效果
//     /// </summary>
//     private void PlayLandParticles()
//     {
//         if (landParticles != null)
//         {
//             landParticles.Play();
//         }
//     }
//     #endregion

//     #region 事件处理
//     /// <summary>
//     /// 落地处理
//     /// </summary>
//     private void OnLand()
//     {
//         PlayLandSound();
//         PlayLandParticles();
//         OnJumpStateChanged(false);
//     }

//     /// <summary>
//     /// 跳跃状态变化
//     /// </summary>
//     private void OnJumpStateChanged(bool jumping)
//     {
//         _animator?.SetBool("IsJumping", jumping);
        
//         if (!jumping)
//         {
//             _isJumping = false;
//         }
//     }

//     /// <summary>
//     /// 控制器碰撞处理
//     /// </summary>
//     private void OnControllerColliderHit(ControllerColliderHit hit)
//     {
//         Rigidbody rb = hit.collider.attachedRigidbody;

//         // 对碰撞的刚体施加力
//         if (_characterController.collisionFlags != CollisionFlags.Below && rb != null && !rb.isKinematic)
//         {
//             rb.AddForceAtPosition(_characterController.velocity * 0.1f, hit.point, ForceMode.Impulse);
//         }
//     }
//     #endregion

//     #region 抓取系统
//     /// <summary>
//     /// 抓取物体
//     /// </summary>
//     public void GrabObject()
//     {
//         if (grabber == null) return;

//         GameObject objectInView = grabber.GetObjectInView();
//         if (objectInView == null) return;

//         _grabbedRigidbody = objectInView.GetComponent<Rigidbody>();
//         if (_grabbedRigidbody == null)
//         {
//             _grabbedRigidbody = objectInView.AddComponent<Rigidbody>();
//         }

//         _grabbedRigidbody.velocity = Vector3.zero;
        
//         // 使用grabBody设置位置
//         if (grabBody != null)
//         {
//             objectInView.transform.position = grabBody.position;
//         }

//         // 选择关节类型
//         if (objectInView.GetComponent<CharacterJoint>() != null)
//         {
//             _grabbedFixedJoint = objectInView.GetComponent<FixedJoint>();
//             if (_grabbedFixedJoint == null)
//             {
//                 _grabbedFixedJoint = objectInView.AddComponent<FixedJoint>();
//             }
//             if (grabBody != null)
//             {
//                 _grabbedFixedJoint.connectedBody = grabBody;
//             }
//         }
//         else
//         {
//             _grabbedSpring = objectInView.GetComponent<SpringJoint>();
//             if (_grabbedSpring == null)
//             {
//                 _grabbedSpring = objectInView.AddComponent<SpringJoint>();
//             }
//             if (grabBody != null)
//             {
//                 _grabbedSpring.connectedBody = grabBody;
//             }
//             _grabbedSpring.spring = 5000f;
//             _grabbedSpring.damper = 1f;
//             _grabbedSpring.maxDistance = 0.01f;
//             _grabbedSpring.autoConfigureConnectedAnchor = false;
//             _grabbedSpring.connectedAnchor = Vector3.zero;
//         }

//         grabber.IsGrabbing = true;
//     }

//     /// <summary>
//     /// 释放抓取的物体
//     /// </summary>
//     public void DropObject()
//     {
//         if (_grabbedSpring != null)
//         {
//             Destroy(_grabbedSpring);
//             _grabbedSpring = null;
//         }
//         else if (_grabbedFixedJoint != null)
//         {
//             Destroy(_grabbedFixedJoint);
//             _grabbedFixedJoint = null;
//         }

//         if (grabber != null)
//         {
//             grabber.IsGrabbing = false;
//         }

//         _grabbedRigidbody = null;
//     }
//     #endregion

//     #region 清理方法
//     /// <summary>
//     /// 清理输入系统
//     /// </summary>
//     private void CleanupInputSystem()
//     {
//         if (_inputActions != null)
//         {
//             _inputActions.Player.Disable();
//             _inputActions.Dispose();
//         }
//     }

//     /// <summary>
//     /// 清理事件订阅
//     /// </summary>
//     private void CleanupEvents()
//     {
//         OnHealthChanged = null;
//         OnDeath = null;
//         OnAimStateChanged = null;
//         OnRunStateChanged = null;
//         OnCrouchStateChanged = null;
//         OnAirTimeChanged = null;
//     }
//     #endregion

//     #region 碰撞检测
//     private void OnDrawGizmos()
//     {
//         if (!Application.isPlaying) return;

//         // 绘制Character Controller边界
//         Gizmos.color = Color.blue;
//         Vector3 bottom = transform.position + _characterController.center - Vector3.up * (_characterController.height / 2 - _characterController.radius);
//         Vector3 top = transform.position + _characterController.center + Vector3.up * (_characterController.height / 2 - _characterController.radius);
//         Gizmos.DrawWireSphere(bottom, _characterController.radius);
//         Gizmos.DrawWireSphere(top, _characterController.radius);

//         // 绘制移动方向
//         Gizmos.color = Color.red;
//         Gizmos.DrawRay(transform.position, new Vector3(_moveDirection.x, 0, _moveDirection.z).normalized * 2f);
//     }
//     #endregion
// }