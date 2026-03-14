using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Scripts.Weapon.Missile;
using System;

namespace Scripts.Weapon
{
    public class SniperRifle: Firearms
    {
        private FPMouseLook mouseLook;//鼠标视角控制组件 - 用于实现开镜时的视角震动和灵敏度调整
        private FirearmsMultipleReloadAudioData firearmsMultipleReloadAudioData;//多重装弹音频数据
        [Header("瞄准镜镜内渲染")]
        public Material scopeMaterial;//瞄准镜渲染材质球
        public Color defaultColor;//瞄准镜默认颜色
        public Color fadeColor;//瞄准镜渐变颜色
        [Header("开镜后的鼠标灵敏度")]
        public float mouseSensitivityOnAim = 0.5f;//开镜后的鼠标灵敏度
        private FPMouseLook fPMouseLook;//第一人称视角控制脚本

        private int currentInsertBull;//当前插入的子弹数

        private IEnumerator currentCoroutine;//当前正在执行的协程(静态属性确保同一时间只有一个协程在执行)

        protected override void Awake()
        {
            base.Awake();
            fPMouseLook = GameObject.FindWithTag("Player").GetComponentInChildren<FPMouseLook>();
            mouseLook = FindObjectOfType<FPMouseLook>();
            scopeMaterial.color = fadeColor;
            firearmsMultipleReloadAudioData = (FirearmsMultipleReloadAudioData)FirearmsAudioData;

        }
        public override void Aiming(bool isAiming)
        {
            base.Aiming(isAiming);
            if (isAiming)
            {

                scopeMaterial.color = defaultColor;
                fPMouseLook.ChangeMouseSensitivity(mouseSensitivityOnAim);//改变鼠标灵敏度
            }
            else
            {
                scopeMaterial.color = fadeColor;
                fPMouseLook.RestoreMouseSensitivity();//恢复鼠标灵敏度
            }
        }
        /// <summary>
        /// 开火方法
        /// </summary>
        protected override void Shooting()
        {
            AnimatorStateInfo animatorInfo = GunAnimator.GetCurrentAnimatorStateInfo(2);//获取当前动画状态信息
            if (animatorInfo.IsTag("MultiReload")) return;//多重装弹时不可开火
            if (CurrentAmmo <= 0) return;//没有子弹不可开火
            if (!IsAllowShooting()) return;//不允许开火时不可开火
            CurrentAmmo--;//当前弹匣子弹数-1
            MuzzleParticle.Play(); // 枪焰动画
            StartCoroutine(MuzzleFlashLightShine()); // 枪口火光
            GunAnimator.Play("Fire", IsAiming ? 1 : 0, 0); // 枪械开火后坐力动画

            CreateBulletFromPool(); // 从对象池创建子弹
            mouseLook.VibratingPerspective(); // 震动视角
            CasingParticle.Play(); // 子弹上膛，抛壳动画
            LastFireTime = Time.time;// 上一次开火时间 

            FirearmsReloadAudioSource.clip = firearmsMultipleReloadAudioData.ReloadOpen;// 设置拉栓声音
            FirearmsReloadAudioSource.PlayDelayed(0.3f); //延迟播放拉栓声音

        }
        /// <summary>
        /// 换弹方法
        /// </summary>
        protected override void Reload()
        {
            AnimatorStateInfo baseLayerAniSta = GunAnimator.GetCurrentAnimatorStateInfo(0);//获取base层动画状态信息
            AnimatorStateInfo aimLayerAniSta = GunAnimator.GetCurrentAnimatorStateInfo(1);//获取Aim层动画状态信息
            if (baseLayerAniSta.IsName("Base Layer.Fire") || aimLayerAniSta.IsName("Aim Layer.Fire"))
                return;//开火动画时不可换弹

            if (CurrentAmmo == AmmoEachMag || CurrentMaxAmmoCarried == 0)
                return;//弹匣满时、没有备用弹药时不进行换弹
            GunAnimator.SetTrigger("Reload");//播放换弹动画   

            if (currentCoroutine != null)
            {
                StopCoroutine(currentCoroutine);//停止当前协程
                currentCoroutine = null;
                currentCoroutine = ChackSniperReloadAmmo();
                StartCoroutine(currentCoroutine);//开始新的换弹协程
            }
            else
            {
                currentCoroutine = ChackSniperReloadAmmo();
                StartCoroutine(currentCoroutine);//开始换弹协程
            }
        }
        protected IEnumerator ChackSniperReloadAmmo()
        {
            bool shouldContinue = true;
            while(shouldContinue)
            {
                yield return null;

                int needInsertBull = AmmoEachMag - CurrentAmmo;//需要插入的子弹数
                AnimatorStateInfo reloadLayerAnista = GunAnimator.GetCurrentAnimatorStateInfo(2);//获取Reload层当前动画状态信息
                double PlayNum = reloadLayerAnista.normalizedTime;//获取当前动画播放进度
                double PlayedPartNum = Math.Truncate(PlayNum);//获取当前动画已播放的整数部分
                double decimalPartNum = PlayNum - PlayedPartNum;//获取当前动画已播放的小数部分
                //拉开枪栓逻辑
                if ((reloadLayerAnista.IsName("Reload Layer.Reload_Open") && decimalPartNum > 0.9f))
                {
                    FirearmsReloadAudioSource.clip = firearmsMultipleReloadAudioData.ReloadOpen;// 设置插入子弹声音
                    FirearmsReloadAudioSource.Play(); // 播放拉开枪栓声音
                }
                //插入子弹声音逻辑
                if (reloadLayerAnista.IsName("Reload Layer.Reload_Insert") && decimalPartNum < 0.1f)
                {
                    FirearmsReloadAudioSource.clip = firearmsMultipleReloadAudioData.ReloadInsert;
                    FirearmsReloadAudioSource.Play();
                }
                //插入子弹逻辑
                if (reloadLayerAnista.IsName("Reload Layer.Reload_Insert") && needInsertBull > 0)
                {
                    if (decimalPartNum >= 0.4 && currentInsertBull <= PlayedPartNum)
                    {
                        currentInsertBull++;//当前插入的子弹数增加
                        CurrentAmmo++;//当前弹匣子弹数增加
                        CurrentMaxAmmoCarried--;//备用弹药减少
                        if (CurrentMaxAmmoCarried == 0)
                        {
                            GunAnimator.SetInteger("NeedInsertAmmoNum", 0);//直接播放关闭枪栓动画
                        }
                        else
                        {
                            GunAnimator.SetInteger("NeedInsertAmmoNum", --needInsertBull);//更新还需要插入的子弹数
                        }
                    }
                }
                if(needInsertBull==0)
                {
                    currentInsertBull = 0;
                }
                
            }
        }
        /// <summary>
        /// 从对象池创建子弹
        /// </summary>
        private void CreateBulletFromPool()
        {
            GameObject tempBullet = GetPooledBullet();
            if (tempBullet == null)
            {
                Debug.LogWarning("子弹对象池中没有可用的子弹对象！");
                return;
            }
            //设置子弹标签
            tempBullet.tag = "Bullet";

            var bulletScript = tempBullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.Initialize(this);
            }
            else
            {
                Debug.LogError("子弹对象缺少Bullet脚本组件！");
                ReturnPooledBullet(tempBullet);//将子弹对象返回对象池
                return;
            }
        }
    }
}

