using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

/*
 * 火器
 */
namespace Scripts.Weapon
{
    public abstract class Firearms : MonoBehaviour, IWeapon
    {
        [Header("武器名称")] 
        public string WeaponName;
        
        [Header("相机")] 
        public Camera EyeCamera;
        public Camera GunCamera;

        [Header("准心")] 
        private GameObject crosshair; // 准心UI
        private CrosshairUI crosshairUI; // 准心UI的脚本控制对象

        [Header("枪焰与抛壳特效")] 
        public ParticleSystem MuzzleParticle; // 枪口粒子特效
        public ParticleSystem CasingParticle; // 抛壳粒子特效
        public Transform BulletSpawnPoint; // 子弹出射口

        [Header("枪口火光光源")] 
        public Light MuzzleFlashLight;
        public float LightDuration = 0.02f;

        [Header("枪械音效")] 
        public AudioSource FirearmsShootingAudioSource; // 开枪声播放源
        public AudioSource FirearmsReloadAudioSource; // 换弹声播放源
        public FirearmsAudioData FirearmsAudioData; // 枪械声音音源
        public ImpactAudioData ImpactAudioData; // 子弹撞击物体的声音

        [Header("子弹")]
        public float FireRate; // 射速 (1s发射的子弹数)
        public float BulletSpeed = 100; // 子弹速度
        public int Damage; // 子弹的伤害
        public int AmmoEachMag = 30; // 一个弹匣子弹数量
        public int MaxAmmoCarried = 120; // 最大子弹携带数量
        public GameObject BulletPrefab; // 子弹预制体
        public GameObject BulletImpactPrefab; // 子弹撞击效果预制体
        public GameObject BleedingEffectPrefab; // 出血效果预制体
        public float SpreadAngle = 0.05f; // 散射角度

        [Header("瞄具")] 
        public List<ScopeInfo> ScopeInfos; // 可用瞄具列表
        public ScopeInfo BaseIronSight; // 基础瞄具
        protected ScopeInfo rigoutScopeInfo; // 当前装备的瞄具

        [Header("手雷")]
        public Transform GrenadeSpawnPoint; // 手雷投掷点

        [Header("对象池配置")]
        public int BulletPoolSize = 20;
        public int BulletPoolMaxSize = 100;
        protected ObjectPool<GameObject> bulletPool; // 子弹对象池
        private bool collectionCheck = true;
        public int GetCurrentAmmo() => CurrentAmmo;
        public int GetCurrentMaxAmmoCarried() => CurrentMaxAmmoCarried;

        protected int CurrentAmmo; // 当前弹匣里的子弹数量
        protected int CurrentMaxAmmoCarried; // 当前携带最大子弹数

        protected float LastFireTime; // 上一次开火时间

        internal Animator GunAnimator; // 动画
        protected AnimatorStateInfo GunStateInfo; // 动画播放状态

        protected float EyeOriginFOV;
        protected float GunOriginFov;
        public bool IsAiming; // 是否处于瞄准状态
        protected bool IsHoldingTrigger; // 是否孔扣动扳机状态

        private Vector3 originalEyePosition;
        protected Transform gunCameraTransform;

        private static IEnumerator reloadAmmoCheckerCoroutine; // 处理子弹数量的协程
        private static IEnumerator doAimCoroutine; // 处理瞄准动作的协程

        protected virtual void Awake()
        {
            // 初始化子弹数量
            CurrentAmmo = AmmoEachMag;
            CurrentMaxAmmoCarried = MaxAmmoCarried;
            // 初始化动作控制器
            GunAnimator = GetComponent<Animator>();
            // 初始化音源
            FirearmsShootingAudioSource.clip = FirearmsAudioData.ShootingAudio;
            // FOV
            EyeOriginFOV = EyeCamera.fieldOfView;
            GunOriginFov = GunCamera.fieldOfView;
            // 初始化GunCamera
            gunCameraTransform = GunCamera.transform;
            originalEyePosition = gunCameraTransform.localPosition;
            // 默认瞄具赋值
            rigoutScopeInfo = BaseIronSight;
            // 准心控制脚本对象
            crosshair = GameObject.Find("Crosshair");
            crosshairUI = crosshair.GetComponent<CrosshairUI>();
            // 初始化火光光源
            MuzzleFlashLight.enabled = false;
            //初始化对象池  
            InitializeBulletPool();
        }
        #region 对象池相关
        private void InitializeBulletPool()
        {
            if (BulletPrefab == null)
            {
                Debug.LogError("BulletPrefab is not assigned in Firearms script.");
                return;
            }
            Debug.Log($"初始化子弹对象池，大小: {BulletPoolSize}, 最大: {BulletPoolMaxSize}");
            bulletPool = new ObjectPool<GameObject>(
                createFunc: CreatePooledBullet,
                actionOnGet: OnTakeFromPool,
                actionOnRelease: OnReturnedToPool,
                actionOnDestroy: OnDestroyPoolObject,
                collectionCheck: collectionCheck,
                defaultCapacity: BulletPoolSize,
                maxSize: BulletPoolMaxSize
            );

            // 预热对象池
            PrewarmBulletPool();
            Debug.Log("子弹对象池初始化完成");

        }
        /// <summary>
        /// 创建池中子弹时调用
        /// </summary>
        /// <returns></returns>
        private GameObject CreatePooledBullet()
        {
            if (BulletPrefab == null)
            {
                Debug.LogError("BulletPrefab is not assigned in Firearms script.");
                return null;
            }
            GameObject bullet = Instantiate(BulletPrefab);
            bullet.SetActive(false);
            //确保子弹脚本存在
            var bulletScript = bullet.GetComponent<Missile.Bullet>();
            if (bulletScript != null)
            {
                //bulletScript.GetComponent<Missile.Bullet>();
                bulletScript.ImpactPrefab = BulletImpactPrefab;// 设置子弹撞击效果预制体
                bulletScript.ImpactAudioData = ImpactAudioData; // 设置子弹撞击音效数据
                bulletScript.BleedingEffectPrefab = BleedingEffectPrefab; // 设置出血效果预制体
                bulletScript.BulletSpeed = BulletSpeed; // 设置子弹速度
            }
            else
            {
                Debug.LogError("子弹对象缺少 Bullet 组件！");
                Destroy(bullet);
                return null;
            }
            
            return bullet;
        }
        /// <summary>
        /// 获取子弹时调用 (内部回调)
        /// </summary>
        /// <param name="bullet"></param>
        private void OnTakeFromPool(GameObject bullet)
        {
            bullet.SetActive(true);

            // 重置子弹位置和旋转
            bullet.transform.position = BulletSpawnPoint.position;
            bullet.transform.rotation = transform.rotation;

            // 应用散射偏移
            bullet.transform.eulerAngles += CalculateSpreadOffset();
             // 获取子弹脚本并重置状态
            var bulletScript = bullet.GetComponent<Missile.Bullet>();
            if (bulletScript != null)
            {
                bulletScript.ResetState();
            }
        }
        /// <summary>
        /// 回收子弹时调用 (内部回调)
        /// </summary>
        /// <param name="bullet"></param>
        private void OnReturnedToPool(GameObject bullet)
        {
            bullet.SetActive(false);
        }
        /// <summary>
        /// 销毁池中子弹时调用 (内部回调)
        /// </summary>
        /// <param name="bullet"></param>
        private void OnDestroyPoolObject(GameObject bullet)
        {
            Destroy(bullet);
        }
        /// <summary>
        /// 从对象池获取子弹（外部使用）
        /// </summary>
        /// <returns></returns>
        protected GameObject GetPooledBullet()
        {
            if (bulletPool == null)
            {
                Debug.LogError("Bullet pool is not initialized.");
                return null;
            }
            return bulletPool.Get();
        }
        /// <summary>
        /// 将子弹返回对象池（外部使用）
        /// </summary>
        /// <param name="bullet"></param>
        public void ReturnPooledBullet(GameObject bullet)
        {
            if (bulletPool == null)
            {
                Debug.LogError("Bullet pool is not initialized.");
                return;
            }
            bulletPool.Release(bullet);
        }
        /// <summary>
        /// 预热子弹对象池
        /// </summary>
        private void PrewarmBulletPool()
        {
            Debug.Log("开始预热子弹对象池");
            List<GameObject> tempBullets = new List<GameObject>();
            if (bulletPool == null)
            {
                Debug.LogError("Bullet pool is not initialized.");
                return;
            }
            //.Get()先取出池中对象,不足会自动创建新对象
            for (int i = 0; i < BulletPoolSize; i++)
            {
                tempBullets.Add(bulletPool.Get());
            }
            //再全部放回池中，保证最少有BulletPoolSize个对象在池中待用
            foreach (var bullet in tempBullets)
            {
                bulletPool.Release(bullet);
            }
            Debug.Log($"子弹对象池预热完成，创建了 {tempBullets.Count} 个子弹");
        }
        #endregion
        /// <summary>
        /// 腰射攻击
        /// </summary>
        public void DoAttack()
        {
            // 腰射时准心扩散
            if (!IsAiming && CurrentAmmo > 0)
            {
                crosshairUI.SetShootingState(true);
            }

            Shooting();
        }

        protected abstract void Shooting();
        protected abstract void Reload();

        

        // 是否可开枪
        /// <summary>
        /// 是否允许开枪
        /// </summary>
        /// <returns></returns>
        protected bool IsAllowShooting()
        {
            return Time.time - LastFireTime > 1 / FireRate;
        }

        // 计算散射偏移
        protected Vector3 CalculateSpreadOffset()
        {
            // 瞄准时，FOV变小，子弹散射程度变小
            float tmp_SpreadPercent = SpreadAngle * EyeCamera.fieldOfView;
            // insideUnitCircle 返回一个单位圆范围内的随机点
            return tmp_SpreadPercent * UnityEngine.Random.insideUnitCircle;
        }

        // 检查一个换弹动画是否播放完毕
        protected IEnumerator CheckReloadAmmoAnimationEndHandler()
        {
            while (true)
            {
                yield return null;
                GunStateInfo = GunAnimator.GetCurrentAnimatorStateInfo(2);
                if (GunStateInfo.IsTag("ReloadAmmo"))
                {
                    if (GunStateInfo.normalizedTime >= 0.9f)
                    {
                        // 装弹成功
                        // 补满一个弹匣所需的弹药数
                        var suppleAmmo = AmmoEachMag - CurrentAmmo;
                        // 需要判断备用弹药是否充足
                        if (CurrentMaxAmmoCarried >= suppleAmmo)
                        {
                            CurrentAmmo = AmmoEachMag;
                            CurrentMaxAmmoCarried -= suppleAmmo;
                        }
                        else
                        {
                            CurrentAmmo += CurrentMaxAmmoCarried;
                            CurrentMaxAmmoCarried = 0;
                        }
                    }
                }
            }
        }

        // 瞄准时放大视角
        protected IEnumerator DoAimHandler()
        {
            while (true)
            {
                yield return null;
                float tmpEyeCurrentFOV = 0;
                //调整视野大小
                EyeCamera.fieldOfView =
                    Mathf.SmoothDamp(EyeCamera.fieldOfView,
                        IsAiming ? rigoutScopeInfo.EyeFov : EyeOriginFOV,
                        ref tmpEyeCurrentFOV,
                        Time.deltaTime * 2);
                float tmpGunCurrentFOV = 0;
                GunCamera.fieldOfView =
                    Mathf.SmoothDamp(GunCamera.fieldOfView,
                        IsAiming ? rigoutScopeInfo.GunFov : GunOriginFov,
                        ref tmpGunCurrentFOV,
                        Time.deltaTime * 2);

                // GunCamera 平滑过渡到对应瞄具的机瞄视野的位置
                Vector3 tmpRefPosition = Vector3.zero;
                gunCameraTransform.localPosition = Vector3.SmoothDamp(gunCameraTransform.localPosition,
                    IsAiming ? rigoutScopeInfo.GunCameraPosition : originalEyePosition,
                    ref tmpRefPosition,
                    Time.deltaTime * 2);
            }
        }
        /// <summary>
        /// 瞄准
        /// </summary>
        /// <param name="_isAiming"></param>
        public virtual void Aiming(bool _isAiming)
        {
            IsAiming = _isAiming;
            GunAnimator.SetBool("Aim", IsAiming);
            
            // 瞄准时隐藏十字准心
            crosshair.SetActive(!IsAiming);

            // 保证协程运行
            if (doAimCoroutine == null)
            {
                doAimCoroutine = DoAimHandler();
                StartCoroutine(doAimCoroutine);
            }
            else
            {
                StopCoroutine(doAimCoroutine);
                doAimCoroutine = null;
                doAimCoroutine = DoAimHandler();
                StartCoroutine(doAimCoroutine);
            }
        }
      
        /// <summary>
        /// 设置当前携带的瞄具
        /// </summary>
        /// <param name="_scopeInfo"></param>
        internal void SetCarriedScope(ScopeInfo _scopeInfo)
        {
            rigoutScopeInfo = _scopeInfo;
        }
        /// <summary>
        /// 扣动扳机
        /// </summary>
        internal void HoldTrigger()
        {
            DoAttack();
            IsHoldingTrigger = true;
        }
        /// <summary>
        /// 释放扳机
        /// </summary>
        internal void ReleaseTrigger()
        {
            IsHoldingTrigger = false;
        }
        /// <summary>
        /// 换弹
        /// </summary>
        internal void ReloadAmmo()
        {
            // 保证协程运行
            if (reloadAmmoCheckerCoroutine == null)
            {
                reloadAmmoCheckerCoroutine = CheckReloadAmmoAnimationEndHandler();
                StartCoroutine(reloadAmmoCheckerCoroutine);
            }
            else
            {
                StopCoroutine(reloadAmmoCheckerCoroutine);
                reloadAmmoCheckerCoroutine = null;
                reloadAmmoCheckerCoroutine = CheckReloadAmmoAnimationEndHandler();
                StartCoroutine(reloadAmmoCheckerCoroutine);
            }

            Reload();
        }
        /// <summary>
        /// 枪口火光闪烁
        /// </summary>
        /// <returns></returns>
        protected IEnumerator MuzzleFlashLightShine()
        {
            MuzzleFlashLight.enabled = true;
            yield return new WaitForSeconds(LightDuration);
            MuzzleFlashLight.enabled = false;
        }

        // 倍镜信息
        [System.Serializable]
        public class ScopeInfo
        {
            public string ScopeName; // 倍镜名称
            public GameObject ScopeGameObject; // 倍镜游戏对象
            public float EyeFov; // 眼部视野
            public float GunFov; // 举枪视野
            public Vector3 GunCameraPosition; // 相机的位置
        }

        /// <summary>
        /// 购买子弹
        /// </summary>
        /// <param name="num"></param>
        public void BuyBulled(int num)
        {
            CurrentMaxAmmoCarried+=num;
        }
    }
}