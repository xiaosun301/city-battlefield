using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Boo.Lang.Compiler.Services;
using UnityEngine;

public class CarTrigger : MonoBehaviour
{
    private bool isPlayerInRange = false; // 玩家是否在触发器范围内
    private bool playerInCan = false; // 玩家是否进入车辆
    public GameObject Player; // 玩家对象引用
    public CarControl car; // 车辆控制脚本引用
    public Camera carCamera; // 车摄像机引用
    public Transform exitCarPoint; // 下车点参考
    
    // 下车偏移量配置
    public float exitDistance = 3f; // 下车距离
    public float exitHeightOffset = 0.5f; // 高度偏移
    
    void Awake()
    {
        car = GetComponent<CarControl>();
    }
    
    void Start()
    {
        car.enabled = false; // 初始禁用车辆控制脚本
        carCamera.enabled = false; // 初始禁用车摄像机
    }
    
    void Update()
    {
        InputHandle(); // 处理输入
        // 在 Update 中实时更新下车点（如果有玩家在车内）

        // if (playerInCan && exitCarPoint != null)
        // {
        //     UpdateExitPointPosition();
        // }
        
    }
    
    void FixedUpdate()
    {
        // // 如果玩家在车内，实时更新下车点位置
        // if (playerInCan && exitCarPoint != null)
        // {
        //     // 确保下车点跟随车辆移动
        //     UpdateExitPointPosition();
        // }
    }
    
    /// <summary>
    /// 更新下车点位置
    /// </summary>
    private void UpdateExitPointPosition()
    {
        // 计算车辆右侧的下车位置
        Vector3 exitPosition = transform.position + transform.right * exitDistance;
        exitPosition.y = transform.position.y + exitHeightOffset;
        exitCarPoint.position = exitPosition;        
        // 让下车点面向车辆外侧
        exitCarPoint.rotation = Quaternion.LookRotation(transform.right, Vector3.up);
    }
    
    /// <summary>
    /// 进入触发器
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !playerInCan)
        {
            Debug.Log("玩家进入车辆触发器范围");
            if (UIManage.Instance.EnterCarHintUI == null)
            {
                Debug.Log("EnterCarHintUI 为空");
            }
            else
            {
                Debug.Log("显示进入车辆提示UI");
                UIManage.Instance.EnterCarHintUI.SetActive(true);
            }
            isPlayerInRange = true;
        }
    }
    
    /// <summary>
    /// 离开触发器
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (UIManage.Instance.EnterCarHintUI != null)
            {
                UIManage.Instance.EnterCarHintUI.SetActive(false);
            }
            isPlayerInRange = false;
        }
    }
    
    /// <summary>
    /// 处理输入
    /// </summary>
    private void InputHandle()
    {
        bool enterCar = Input.GetKeyDown(KeyCode.F);
        
        if (isPlayerInRange && enterCar && !playerInCan)
        {
            // 进入车辆逻辑
            EnterCar();
        }
        else if (playerInCan && enterCar)
        {
            // 离开车辆逻辑
            ExitCar();
        }
    }
    
    /// <summary>
    /// 进入车辆
    /// </summary>
    private void EnterCar()
    {
        
        Debug.Log("执行进入车辆逻辑");
        
        
        // 启用车辆控制
        car.enabled = true;
        
        // 隐藏玩家
        Player.SetActive(false);
        
        // 启用车载摄像机
        carCamera.enabled = true;
        
        // 禁用提示UI和武器面板
        if (UIManage.Instance.EnterCarHintUI != null)
        {
            UIManage.Instance.EnterCarHintUI.SetActive(false);
        }
        if (UIManage.Instance.weaponUI != null)
        {
            UIManage.Instance.weaponUI.SetActive(false);
        }
        if(UIManage.Instance.AimUI!=null)
        {
            UIManage.Instance.AimUI.SetActive(false);
        }
        
        playerInCan = true;
        
        // 初始化下车点位置
        UpdateExitPointPosition();
    }
    
    /// <summary>
    /// 离开车辆
    /// </summary>
    private void ExitCar()
    {
        Debug.Log("执行离开车辆逻辑");
        // 确保下车点位置是最新的
        ////UpdateExitPointPosition();
        
        // 禁用车辆控制
        car.enabled = false;
        
        // 计算安全的下车位置
        //Vector3 safeExitPosition = CalculateSafeExitPosition();
        Vector3 pianyi=new Vector3(-5f,5f,0);
        // 显示玩家并设置位置
        Player.transform.position = transform.position+pianyi;
        Player.SetActive(true);
        
        // 可选：让玩家面向车辆前方
        Player.transform.rotation = Quaternion.LookRotation(transform.forward, Vector3.up);
        
        // 禁用车载摄像机
        carCamera.enabled = false;
        
        // 重新启用武器UI
        if (UIManage.Instance.weaponUI != null)
        {
            UIManage.Instance.weaponUI.SetActive(true);
        }
        if(UIManage.Instance.AimUI!=null)
        {
            UIManage.Instance.AimUI.SetActive(true);
        }

        
        playerInCan = false;
    }
    
    /// <summary>
    /// 计算安全的下车位置
    /// </summary>
    /// <returns>安全的下车位置</returns>
    private Vector3 CalculateSafeExitPosition()
    {
        // 优先使用实时计算的下车点
        if (exitCarPoint != null)
        {
            Vector3 exitPosition = exitCarPoint.position;   
            // 使用射线检测确保下车点在地面上
            if (Physics.Raycast(exitPosition + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f))
            {
                exitPosition.y = hit.point.y + 2f; // 稍微高于地面
            }           
            return exitPosition;
        }
        else
        {
            // 备用方案：直接在车辆右侧下车
            Vector3 exitPosition = transform.position + transform.right * exitDistance;
            exitPosition.y = transform.position.y;
            return exitPosition;
        }
    } 
    // 可选：在编辑器中可视化下车点
    void OnDrawGizmosSelected()
    {
        if (exitCarPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(exitCarPoint.position, 0.5f);
            Gizmos.DrawLine(transform.position, exitCarPoint.position);
        }
    }
}