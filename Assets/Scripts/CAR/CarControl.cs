using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarControl : MonoBehaviour
{
    /// <summary>
    /// 驱动类型
    /// </summary>
    public enum DriveType
    {
        FrontWheelDrive,//前驱
        RearWheelDrive,//后驱
        AllWheelDrive//四驱
    }
    [Header("驱动设置")]
    [Tooltip("驱动类型,前轮驱动,后轮驱动,四轮驱动")]
    public DriveType driveType = DriveType.RearWheelDrive;
    [Tooltip("最大发动机扭矩")]
    public float MaxMotorTorque = 1500f;
    [Tooltip("最大倒车扭矩")]
    public float MaxReverseTorque=800f;
    [Header("转向设置")]
    [Tooltip("最大转向角度")]
    public float maxSteeringAngle = 30f;
    [Tooltip("转向灵敏度")]
    public float steeringSensitivity = 1.5f;
    [Tooltip("基于速度的转向灵敏度曲线：X轴为速度，Y轴为灵敏度系数")]
    public AnimationCurve steeringSensitivityCurve = AnimationCurve.Linear(0, 1, 30, 0.3f);
    [Header("刹车设置")]
    [Tooltip("常规刹车")]
    public float breakForce=2500f;
    [Tooltip("手刹")]
    public float handBreakForce=3000f;
    [Header("稳定性控制")]
    [Tooltip("防侧翻系数")]
    public float antiRollForce = 5000f;
    [Tooltip("下压力强度，随速度增加提高车辆抓地力")]
    public float downForce=100f;
    [Tooltip("牵引力控制系数，防止车轮过度打滑")]
    public float tractionControl=0.5f;
    public ParticleSystem[] carFaireParticles;//车轮尾焰粒子系统
    private WheelCollider[] wheels;//所有车轮碰撞体
    private Rigidbody rb;//车辆刚体
    private float currentSteerAngle;//当前转向角度
    
    
    // 添加摄像机输入相关变量
    private float cameraXInput;
    private float cameraYInput;
    void Start()
    {
        rb=GetComponent<Rigidbody>();
        wheels = GetComponentsInChildren<WheelCollider>();
        Debug.Log("车轮数量:"+wheels.Length);
        SetupWheels();//设置车轮摩擦力
    }
    void FixedUpdate()
    {
        HandleInput();//处理玩家输入
        ApplyStabilityControl();//车辆稳定性控制系统
    }
    
    /// <summary>
    /// 设置车轮摩擦力
    /// </summary>
    private void SetupWheels()
    {
        foreach(var wheel in wheels)
        {
            //设置前向摩擦力
            WheelFrictionCurve friction = wheel.forwardFriction;// 获取当前车轮的前向摩擦力曲线
            friction.stiffness = 1.3f; // 设置摩擦力的刚度
            wheel.forwardFriction = friction; // 应用修改后的摩擦力曲线
            //设置侧向摩擦力
            WheelFrictionCurve sideFriction = wheel.sidewaysFriction;// 获取当前车轮的侧向摩擦力曲线
            sideFriction.stiffness = 1.1f; // 设置侧向摩擦力的刚度
            wheel.sidewaysFriction = sideFriction; // 应用修改后的侧向摩
        }
    }
    /// <summary>
    /// 处理玩家输入
    /// </summary>
    private void HandleInput()
    {
        float vertical=Input.GetAxis("Vertical");
        float horizontal=Input.GetAxis("Horizontal");
        bool brake=Input.GetKey(KeyCode.Space);//刹车
        bool boost=Input.GetKey(KeyCode.LeftShift);//加速
        if(vertical!=0||horizontal!=0)
        {
            Debug.Log("检测到输入");
        }

        HandleSteering(horizontal);//处理转向
        HandleMotor(vertical,boost);//处理驱动
        HandleBreaking(brake,vertical);//处理刹车
        ApplyParticleSystem(boost);//应用粒子系统
    }
    /// <summary>
    /// 车辆稳定性控制系统
    /// 防止车辆失控
    /// </summary>
    private void ApplyStabilityControl()
    {
        ApplyAntiRoll();//防侧翻系统
        ApplyTractionControl();//牵引力控制系统
        ApplyDownForce();//下压力系统
    }
    /// <summary>
    /// 防侧翻系统
    /// 检测左右车轮的悬挂压缩情况
    /// 并施加相应的反侧翻力防止过度倾斜
    /// </summary>
    private void ApplyAntiRoll()
    {
        for(int i=0;i<2;i++)
        {
            WheelHit hitLeft,hitRight;//WheelCollider与地面的碰撞信息
            bool groundedLeft=wheels[i].GetGroundHit(out hitLeft);
            bool groundedRight=wheels[i+2].GetGroundHit(out hitRight);
            //计算悬挂压缩比例
            //悬挂伸展比例 = （本地原点到地面的沿Y轴距离 - 车轮半径） / 悬挂最大伸展距离;
            //1 表示悬挂完全伸展，0表示悬挂完全压缩
            float travelLeft=groundedLeft?( -wheels[i].transform.InverseTransformPoint(hitLeft.point).y - wheels[i].radius) / wheels[i].suspensionDistance:1.0f;
            float travelRight=groundedRight?( -wheels[i+2].transform.InverseTransformPoint(hitRight.point).y - wheels[i+2].radius) / wheels[i+2].suspensionDistance:1.0f;
            //计算反侧翻力
            float antiRollForce= (travelLeft - travelRight) * this.antiRollForce;
            //施加反侧翻力
            if (groundedLeft)
                rb.AddForceAtPosition(wheels[i].transform.up * -antiRollForce, wheels[i].transform.position);//(力的方向,力的作用点)
            if (groundedRight)
                rb.AddForceAtPosition(wheels[i+2].transform.up * antiRollForce, wheels[i+2].transform.position);
            
        }
    }
    /// <summary>
    /// 牵引力控制系统
    /// 防止车轮打滑
    /// </summary>
    private void ApplyTractionControl()
    {
        foreach(var wheel in wheels)
        {
            WheelHit hit;
            if(wheel.GetGroundHit(out hit))
            {
                //车轮向前打滑，减少车轮扭矩
                if(hit.forwardSlip>tractionControl)
                {
                    wheel.motorTorque*=0.5f;//车轮电机扭矩
                }
            }
        }
    }

    /// <summary>
    /// 下压力系统
    /// </summary>
    private void ApplyDownForce()
    {
        //根据车辆速度施加下压力，增加抓地力
        rb.AddForce(-transform.up * downForce * rb.velocity.magnitude);//车辆竖直反方向*下压力*当前移动速度
    }
    /// <summary>
    /// 处理转向
    /// </summary>
    /// <param name="input"></param>
    private void HandleSteering(float input)
    {
        //根据速度调整转向灵敏度系数
        float speedFactor=steeringSensitivityCurve.Evaluate(rb.velocity.magnitude);
        //计算目标转向角度
        float targetSteerAngle=input*maxSteeringAngle*speedFactor;
        //平滑插值当前转向角度
        currentSteerAngle=Mathf.Lerp(
            currentSteerAngle,
            targetSteerAngle,
            steeringSensitivity * Time.fixedDeltaTime
        );
        //应用转向角度到前轮
        wheels[0].steerAngle=currentSteerAngle;
        wheels[1].steerAngle=currentSteerAngle;
    }
    /// <summary>
    /// 处理驱动
    /// </summary>
    /// <param name="input">垂直输入值</param>
    /// <param name="boost">是否加速</param>
    private void HandleMotor(float input,bool boost)
    {
        float motorTorque=0f;
        if(input>0)//前进档
        {
            motorTorque=input*MaxMotorTorque*2f;
            if(boost)
                motorTorque*=1.5f;//加速时增加扭矩
        }
        else if(input<0)//倒车档
        {
            motorTorque=input*MaxReverseTorque*2;
        }
        ApplyDriveTorque(motorTorque);
    }
    /// <summary>
    /// 应用驱动扭矩
    /// </summary>
    /// <param name="motorTorque"></param>
    private void ApplyDriveTorque(float motorTorque)
    {
        switch(driveType)
        {
            case DriveType.FrontWheelDrive:
                wheels[0].motorTorque=motorTorque;
                wheels[1].motorTorque=motorTorque;
                break;
            case DriveType.RearWheelDrive:
                wheels[2].motorTorque=motorTorque;
                wheels[3].motorTorque=motorTorque;
                break;
            case DriveType.AllWheelDrive:
                foreach(var wheel in wheels)
                {
                    wheel.motorTorque=motorTorque*0.5f;//四轮分担扭矩
                }
                break;
        }
    }
    private void HandleBreaking(bool brake,float verticalInput)
    {
        float breakTorque=brake?breakForce:0f;
        //倒车时施加轻刹车，车辆前进但玩家输入倒车
        if(verticalInput<0&&rb.velocity.z>1f)
        {
            breakTorque=Mathf.Max(breakTorque,breakForce*0.3f);//倒车时施加手刹力
        }
        foreach(var wheel in wheels)
        {
            wheel.brakeTorque=breakTorque;
        }
    }
    /// <summary>
    /// 应用粒子系统
    /// </summary>
    /// <param name="istrue"></param>
    private void ApplyParticleSystem(bool istrue)
    {
        var emissionL=carFaireParticles[0].emission;
        emissionL.enabled=istrue;
        var emissionR=carFaireParticles[1].emission;
        emissionR.enabled=istrue;
    }
    
}
