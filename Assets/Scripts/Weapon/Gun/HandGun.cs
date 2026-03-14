using System.Collections;
using Scripts.Weapon.Missile;
using UnityEngine;

namespace Scripts.Weapon
{
    public class HandGun : Firearms
    {
        private FPMouseLook mouseLook;// 第一人称视角脚本引用
        private FirearmsMagReloadAudioData firearmsMagReloadAudioData;// 换弹声音数据

        protected override void Awake()
        {
            base.Awake();
            mouseLook = FindObjectOfType<FPMouseLook>();
            firearmsMagReloadAudioData = (FirearmsMagReloadAudioData)FirearmsAudioData;
        }

        protected override void Shooting()
        {
            if (CurrentAmmo <= 0) return;
            if (!IsAllowShooting()) return;
            CurrentAmmo--;

            MuzzleParticle.Play(); // 枪焰动画
            StartCoroutine(MuzzleFlashLightShine()); // 枪口火光
            GunAnimator.Play("Fire", IsAiming ? 1 : 0, 0); // 枪械开火后坐力动画

            CreateBulletFromPool(); // 从对象池创建子弹
            
            FirearmsShootingAudioSource.clip = firearmsMagReloadAudioData.ShootingAudio;// 设置开火声音
            FirearmsShootingAudioSource.Play(); // 播放开火声音
            mouseLook.VibratingPerspective(); // 震动视角

            CasingParticle.Play(); // 抛壳动画
            LastFireTime = Time.time;// 上一次开火时间
        }

        protected override void Reload()
        {
            // 弹匣满时、没有备用弹药时不进行换弹
            if (CurrentAmmo == AmmoEachMag || CurrentMaxAmmoCarried == 0) return;
            // 避免换弹时可以开枪，先把子弹退回备用弹药
            var tmpCurrentAmmo = CurrentAmmo;
            CurrentAmmo = 0;
            CurrentMaxAmmoCarried += tmpCurrentAmmo;
            // 设置换弹动画触发器和声音
            if (tmpCurrentAmmo > 0)
            {
                GunAnimator.SetTrigger("ReloadLeft");
                FirearmsReloadAudioSource.clip = firearmsMagReloadAudioData.ReloadLeft;
            }
            else
            {
                GunAnimator.SetTrigger("ReloadOutOf");
                FirearmsReloadAudioSource.clip = firearmsMagReloadAudioData.ReloadOutOf;
            }

            // 播放换弹声音
            FirearmsReloadAudioSource.Play();
        }
        
        private void CreateBulletFromPool()
        {
            GameObject tempBullet = GetPooledBullet();
            if (tempBullet == null)
            {
                Debug.LogError("无法从对象池获取子弹！");
                return;
            }
            // 设置标签
            tempBullet.tag = "Bullet";
            
            // 初始化子弹
            var bulletScript = tempBullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.Initialize(this);
            }
            else
            {
                Debug.LogError("子弹对象缺少 Bullet 组件！");
                ReturnPooledBullet(tempBullet);
                return;
            }
        }
       

    }
}