using UnityEngine;
using System.Collections;

namespace Scripts.Weapon.Missile
{
    public class Bullet : MonoBehaviour
    {
        public float BulletSpeed=130; // 子弹速度
        public GameObject ImpactPrefab; // 子弹击中物体效果
        public GameObject BleedingEffectPrefab;  // 子弹击中血肉效果
        public ImpactAudioData ImpactAudioData; // 子弹击中声
        private Transform bulletTransform;
        private Vector3 prePosition; // 子弹上一帧位置

        private Firearms parentFirearm; // 父武器引用，用于返回对象池
        private bool isActive; // 子弹激活状态
        private Coroutine destroyCoroutine; // 销毁协程引用

        public void Initialize(Firearms firearm)
        {
            if(firearm==null)
            {
                Debug.LogError("Bullet:Initialize(firearm==null)");
            }
            parentFirearm = firearm;
            ResetState();
        }
        /// <summary>
        /// 重置子弹状态
        /// </summary>
        public void ResetState()
        {
            bulletTransform = transform;
            prePosition = bulletTransform.position;
            isActive = true;
            gameObject.SetActive(true);
            // 启动销毁计时器
            if(destroyCoroutine != null)
            {
                StopCoroutine(destroyCoroutine);// 停止之前的协程（从池中取得子弹保留之前的计时器）
                destroyCoroutine = null;
            }
                
            destroyCoroutine = StartCoroutine(DestroyTimer());
        }
        private void Update()
        {
            if(!isActive) return;
            // 更新上一帧的位置
            prePosition = bulletTransform.position;

            // 子弹位移 = 速度 × 时间
            bulletTransform.Translate(0, 0, BulletSpeed * Time.deltaTime);
                // 计算移动向量和距离
            Vector3 moveVector = bulletTransform.position - prePosition;
            float moveDistance = moveVector.magnitude;

            // 安全检查
            if (moveDistance <= 0.001f) return;
            // 判断两帧之间是否发生碰撞
            // if (!Physics.Raycast(prePosition, (bulletTransform.position - prePosition).normalized,
            //         out RaycastHit hitInfo, (bulletTransform.position - prePosition).magnitude)) return;
            // // 如果有碰撞
            // IsCollision(hitInfo);
            // 判断两帧之间是否发生碰撞
            if (Physics.Raycast(prePosition, moveVector.normalized, out RaycastHit hitInfo, moveDistance))
            {
                // 确保碰撞信息有效
                if (hitInfo.collider != null)
                {
                    IsCollision(hitInfo);
                }
                else
                {
                    Debug.LogWarning("Bullet: Invalid hitInfo with null collider");
                    ReturnToPool();
                }
            }
        }
        private void IsCollision(RaycastHit hitInfo)
        {
            // 检查 hitInfo 和 collider 是否有效
            if (hitInfo.collider == null)
            {
                Debug.LogWarning("Bullet: Collider is null in hitInfo");
                ReturnToPool();
                return;
            }

            // 检查是否击中敌人
            if (hitInfo.collider.CompareTag("Enemy"))
            {
                Debug.Log("Bullet:子弹击中敌人");
                var enemy = hitInfo.collider.gameObject.GetComponent<EnemyLifeState>();
                
                // 检查 EnemyLifeState 组件是否存在
                if (enemy == null)
                {
                    Debug.LogWarning($"Bullet: EnemyLifeState component not found on {hitInfo.collider.gameObject.name}");
                    CreateBleedingEffect(hitInfo);
                    ReturnToPool();
                    return;
                }

                // 查找玩家并获取武器伤害
                var player = GameObject.FindWithTag("Player");
                 if (player == null)
                 {
                     Debug.LogWarning("Bullet: Player is null");
                 }
                 var weaponManager = player?.GetComponent<WeaponManager>();
                 if (weaponManager == null)
                 {
                     Debug.LogWarning("Bullet: WeaponManager is null");
                 }
                 var carriedWeapon = weaponManager?.GetCarriedWeapon();//获取当前手持武器
                 Debug.Log($"Bullet: carriedWeapon Damage={carriedWeapon.Damage}");
                 if (carriedWeapon != null)
                 {
                    Debug.Log("Bullet: 使用武器伤害值造成伤害");
                     enemy.TakeDamage(carriedWeapon.Damage);
                 }
                 else
                 {
                     Debug.LogWarning("Bullet: carriedWeapon 为空");
                     enemy.TakeDamage(10); // 使用默认伤害值
                 }
                if (player == null)
                {
                    Debug.LogWarning("Bullet: Player not found with tag 'Player'");
                    enemy.TakeDamage(10); // 使用默认伤害值
                }

                CreateBleedingEffect(hitInfo);
            }
            else
            {
                CreateImpactEffect(hitInfo);
            }

            // 播放撞击声音
            PlayImpactSound(hitInfo);
            
            // 碰撞后返回对象池
            ReturnToPool();
}
        /// <summary>
        /// 创建流血特效
        /// </summary>
        /// <param name="hitInfo"></param>
        private void CreateBleedingEffect(RaycastHit hitInfo)
        {
            if (BleedingEffectPrefab == null) return;
            // 创建流血特效
            var bleedingEffect =
                Instantiate(BleedingEffectPrefab,
                    hitInfo.point,
                    Quaternion.LookRotation(hitInfo.normal, Vector3.up));
            // 3s后特效自动消失
            Destroy(bleedingEffect, 3);
        }
        /// <summary>
        /// 创建子弹撞击效果
        /// </summary>
        /// <param name="hitInfo"></param>
        private void CreateImpactEffect(RaycastHit hitInfo)
        {
            if (ImpactPrefab == null) return;
            // 创建子弹撞击效果
            var impactEffect =
                Instantiate(ImpactPrefab,
                    hitInfo.point,
                    Quaternion.LookRotation(hitInfo.normal, Vector3.up));
            // 2s后特效自动消失
            Destroy(impactEffect, 2);
        }
        /// <summary>
        /// 播放撞击声音
        /// </summary>
        /// <param name="hitInfo"></param>
        private void PlayImpactSound(RaycastHit hitInfo)
        {
            var audioWithTags =
                ImpactAudioData.ImpactAudioWithTags.Find(audioData => audioData.Tag.Equals(hitInfo.collider.tag));
            if (audioWithTags == null) return; // 受击物体如果没带tag就不播放声音
            int audioWithTagLength = audioWithTags.ImpactAudioClips.Count;
            AudioClip audioClip = audioWithTags.ImpactAudioClips[Random.Range(0, audioWithTagLength)];
            AudioSource.PlayClipAtPoint(audioClip, hitInfo.point);
        }
        private IEnumerator DestroyTimer()
        {
            yield return new WaitForSeconds(5f); // 5秒后销毁子弹
            ReturnToPool();
        }
        /// <summary>
        /// 将子弹返回对象池
        /// </summary>
        private void ReturnToPool()
        {
            if (!isActive) return;
            isActive = false;
            // 停止销毁协程
            if (destroyCoroutine != null)
            {
                StopCoroutine(destroyCoroutine);
                destroyCoroutine = null;
            }
            // 将子弹返回对象池
            //parentFirearm?.ReturnPooledBullet(gameObject);
            // 安全检查 parentFirearm
            if (parentFirearm != null)
            {
                parentFirearm.ReturnPooledBullet(gameObject);
            }
            else
            {
                Debug.LogWarning("Bullet: parentFirearm is null, destroying GameObject normally");
                Destroy(gameObject);
            }
        }
        /// <summary>
        /// 当对象被禁用时调用（确保状态正确重置）
        /// </summary>
        private void OnDisable()
        {
            // 确保子弹被禁用时停止所有协程
            if (destroyCoroutine != null)
            {
                StopCoroutine(destroyCoroutine);
                destroyCoroutine = null;
            }
            isActive = false;
        }

        /// <summary>
        /// 当对象被销毁时调用（安全措施）
        /// </summary>
        private void OnDestroy()
        {
            // 确保子弹被销毁时停止所有协程
            if (destroyCoroutine != null)
            {
                StopCoroutine(destroyCoroutine);
                destroyCoroutine = null;
            }
        }
            
    }
}