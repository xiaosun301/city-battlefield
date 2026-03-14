using UnityEngine;

/// <summary>
/// 抓取与交互系统
/// 处理玩家与环境中各种可交互物体的检测和交互逻辑
/// </summary>
public class Grabber : MonoBehaviour
{
    [Header("抓取设置")]
    [Tooltip("抓取检测的最大距离")]
    public int grabDistance = 20;
    
    [Tooltip("可抓取物体的层级掩码")]
    public LayerMask grabLayer;
    
    [Header("状态")]
    [Tooltip("当前是否正在抓取物体")]
    public bool IsGrabbing;

    /// <summary>
    /// 初始化方法，启动定期检测
    /// </summary>
    private void Start()
    {
        // 每0.1秒执行一次CheckPickup方法，延迟0.1秒开始
        InvokeRepeating("CheckPickup", 0.1f, 0.1f);
    }

    /// <summary>
    /// 检测玩家前方可交互物体并更新UI提示
    /// </summary>
    private void CheckPickup()
    {
        // 如果当前没有正在抓取物体
        if (!IsGrabbing)
        {
            // 初始化所有交互类型的显示状态
            bool show = false;        // 金钱显示
            bool show2 = false;       // 武器购买显示
            bool show3 = false;       // 弹药购买显示
            //bool flag = false;        // 未使用的标志位
            bool show4 = false;       // 抓取显示
            bool show5 = false;       // 门交互显示
            
            // 射线起点：当前位置加上前方偏移，避免从角色内部开始检测
            Vector3 origin = base.transform.position + base.transform.forward;
            RaycastHit hitInfo;
            
            // 从偏移位置向前方发射射线检测可交互物体
            if (Physics.Raycast(origin, base.transform.forward, out hitInfo, grabDistance))
            {
                // 根据碰撞物体的标签类型设置相应的交互提示
                 if (hitInfo.collider.tag == "WPN")
                {
                    show2 = true; // 显示武器购买按钮
                }
                 else if (hitInfo.collider.tag == "Ammo")
                 {
            //         // 只有当当前武器不是手榴弹或徒手时才显示弹药购买
            //         if (GameManager.Instance.shooter.CurrentGun.type != WeaponType.Grenade && 
            //             GameManager.Instance.shooter.CurrentGun.type != WeaponType.Hand)
            //         {
            //             show3 = true;
            //         }
                 }
                 else if (hitInfo.collider.tag == "Nade")
                 {
            //         // 只有当当前武器是手榴弹时才显示手榴弹拾取
            //         if (GameManager.Instance.shooter.CurrentGun.type == WeaponType.Grenade)
            //         {
            //             show3 = true;
            //         }
                 }
            //     else if (hitInfo.collider.tag == "Phzx" || hitInfo.collider.tag == "NPC")
            //     {
            //         // 只有当装备了拍打装备时才显示抓取按钮
            //         if (GameManager.Instance.shooter.CurrentGun.name == "Slap_Rig")
            //         {
            //             show4 = true;
            //         }
            //     }
                 else if (hitInfo.collider.tag == "HDoor")
                 {
                     show5 = true; // 显示门交互按钮
                 }
            //     else if (hitInfo.collider.tag == "Propt")
            //     {
            //         show6 = true; // 显示车库交互按钮
            //     }
            }
            
            // 更新UI管理器中的各个交互按钮显示状态
            // UIManage.Instance.ShowMoneyButton(show);
            // UIManage.Instance.ShowWeaponBuyButton(show2);
            // UIManage.Instance.ShowAmmoBuyButton(show3);
            // UIManage.Instance.ShowGrabButton(show4);
            // UIManage.Instance.ShowDoorButton(show5);
        }
         else
         {
             // 如果正在抓取物体，始终显示抓取按钮
             //UIManage.Instance.ShowGrabButton(true);
         }
    }

    /// <summary>
    /// 获取玩家视野中的可抓取物体
    /// </summary>
    /// <returns>检测到的游戏物体，如果没有则返回null</returns>
    public GameObject GetObjectInView()
    {
        Vector3 position = base.transform.position;
        RaycastHit hitInfo;
        
        // 从玩家位置向前发射射线，使用指定的层级掩码进行过滤
        if (Physics.Raycast(position, base.transform.forward, out hitInfo, grabDistance, grabLayer))
        {
            return hitInfo.collider.gameObject;
        }
        return null;
    }
}