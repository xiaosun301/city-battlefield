using System.Collections;
using System.Collections.Generic;
//using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    private Transform tr;//摄像机自身的Transform
    private Camera cam;

    public Transform followCar;
    private Rigidbody followCarRb;//目标车辆刚体组件

    [Header("=======摄像机参数=======")]
    public float height=2f;
    public float distance=5f;
    public float initialHeight=2f;//初始高度
    public float initialDiatance=5f;//初始距离
    
    private float xInput;//水平输入
    private float yInput;//竖直输入
    //视角方向
    private float smoothYRot;//平滑处理Y轴旋转值
    private Vector3 lookDir;//摄像机观察视角;
    private Transform lookObject;//计算视角的辅助对象
    //方向向量
    private Vector3 forwardLook;//正前方观察方向
    private Vector3 upLook;//正上方方向
    private Vector3 carForward;//车的正前方
    private Vector3 carUp;//车的正上方
    [Tooltip("保持摄像机Y轴始终朝上")]
    public bool yIsUp=true;
    [Tooltip("检测车和摄像机之间的障碍物")]
    public LayerMask castMask;
    //摄像机效果
    public Transform camAnchor;//摄像机锚点,
    private float carZRotation;//车Z轴旋转(用于颠簸效果)
    private Vector3 carPosition;//车的位置(用于颠簸效果)
    [Tooltip("摄像机平滑参数")]
    public float positionSmoothTime=0.1f;//位移平滑时间
    public float rotationSmoothTime=0.1f;//旋转平滑时间
    public float heightSpeed=2f;//高度调整速度
    public float distanceSpeed=2f;//距离调整速度

    void Start()
    {
        tr=base.transform;
        cam=GetComponent<Camera>();
        Initialize();
        //定期调用颠簸
        //InvokeRepeating("SetBumpRotation",1f,0.05f);
    }
    void FixedUpdate()
    {
        if(followCar!=null&&followCarRb!=null)
        {
            //车正前方方向
            carForward=yIsUp?
            new Vector3(followCar.forward.x,0f,followCar.forward.z).normalized:
            followCar.forward;
            //车正上方方向
            carUp=yIsUp?Vector3.up:followCar.up;
            //平滑处理玩家观察方向,考虑玩家输入
            Vector3 desiredLookDir=(xInput!=0f||yInput!=0f)?
            new Vector3(xInput,0f,yInput).normalized:Vector3.forward;
            lookDir=Vector3.Slerp(lookDir,desiredLookDir,0.1f*Time.fixedDeltaTime);
            //基于车速度,处理Y轴旋转
            smoothYRot=Mathf.Lerp(smoothYRot,followCarRb.angularVelocity.y,0.02f*Time.fixedDeltaTime);
            //更新观察方向
            forwardLook=Vector3.Lerp(forwardLook,carForward,0.05f*Time.fixedDeltaTime);
            //辅助位置和旋转
            lookObject.rotation=Quaternion.LookRotation(forwardLook,carUp);
            lookObject.position=followCar.position;
            //计算最终观察方向
            Vector3 normalizeLookDir=(lookDir-new Vector3(
                Mathf.Sin(smoothYRot),0f,Mathf.Cos(smoothYRot))*
                Mathf.Abs(smoothYRot)*0.2f).normalized;
            
            Vector3 forward=lookObject.TransformDirection(normalizeLookDir);

            float speedBasedDistanceAdjust = Mathf.Min(followCarRb.velocity.magnitude * 0.05f, 2f);
            Vector3 targetCameraPosition=lookObject.TransformPoint(
                -normalizeLookDir*(distance+speedBasedDistanceAdjust)
                +new Vector3(0f,height,0f));
            // 障碍物检测
        RaycastHit hitInfo;
        if (Physics.Linecast(followCar.position, targetCameraPosition, out hitInfo, castMask))
        {
            // 如果有障碍物，将摄像机放置在障碍物前
            tr.position = hitInfo.point + (followCar.position - targetCameraPosition).normalized * 
                (cam.nearClipPlane + 0.3f);
        }
        else
        {
            // 无障碍物，使用计算的目标位置
            tr.position = targetCameraPosition;
        }
            tr.rotation=Quaternion.LookRotation(forward,lookObject.up);

        }
    }
    void LateUpdate()
    {
        ApplyCameraEffects(); 
    }
    /// <summary>
    /// 应用摄像机特效
    /// </summary>
    private void ApplyCameraEffects()
    {
        if (camAnchor != null)
        {
            // 根据车辆速度应用轻微的摄像机倾斜效果
            if (followCarRb != null)
            {
                float speedFactor = Mathf.Clamp01(followCarRb.velocity.magnitude / 30f);
                float targetTilt = followCarRb.angularVelocity.y * -0.5f * speedFactor;
                
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetTilt);
                camAnchor.localRotation = Quaternion.Lerp(
                    camAnchor.localRotation, 
                    targetRotation, 
                    Time.deltaTime * 2f);
            }
        }
        
        // 应用颠簸效果
        if (cam != null)
        {
            cam.transform.localPosition = Vector3.Lerp(
                cam.transform.localPosition, 
                carPosition, 
                Time.deltaTime * 10f);
            
            cam.transform.localRotation = Quaternion.Lerp(
                cam.transform.localRotation, 
                Quaternion.Euler(0f, 0f, carZRotation), 
                Time.deltaTime * 15f);
        }
    }
    /// <summary>
    /// 初始化摄像机
    /// </summary>
    public void Initialize()
    {
        height=initialHeight;
        distance=initialDiatance;
        //计算视角的辅助对象
        if(!lookObject)
        {
            GameObject gameObject=new GameObject("Camera Looker");
            lookObject=gameObject.transform;
            if(followCar!=null)
            {
                followCarRb=followCar.GetComponent<Rigidbody>();
                forwardLook=followCar.forward;
                upLook=followCar.up;            }
        }
    }
    /// <summary>
    ///设置颠簸旋转和位置,模拟车辆行驶中的震动
    /// </summary>
    private void SetBumpRotation()
    {
        // 根据车辆速度调整颠簸强度
        float speedFactor = 0f;
        if (followCarRb != null)
        {
            speedFactor = Mathf.Clamp01(followCarRb.velocity.magnitude / 30f)*0.1f;
        }
        carZRotation=Random.Range(-0.1f,0.1f)*speedFactor;
        Vector2 randomOffset=Random.insideUnitCircle/100f*speedFactor;
        carPosition=new Vector3(randomOffset.x,randomOffset.y,0f);
    }
    /// <summary>
    /// 摄像机输入
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public void SetInput(float x,float y)
    {
        xInput=x;
        yInput=y;
    }
    /// <summary>
    /// 调整摄像机高度
    /// </summary>
    /// <param name="newHeight"></param>
    public void SetHeight(float newHeight)
    {
        height=Mathf.Lerp(height,newHeight,heightSpeed*Time.deltaTime);
    }
    /// <summary>
    /// 调整摄像机距离
    /// </summary>
    /// <param name="newDistance"></param>
    public void SetDistance(float newDistance)
    {
        distance=Mathf.Lerp(distance,newDistance,distanceSpeed*Time.deltaTime);
    }
    public void ResetCamera()
    {
        height=initialHeight;
        distance=initialDiatance;

    }
    private void OnDestroy()
    {
        if(lookObject!=null)
        Destroy(lookObject.gameObject);
    }
}
