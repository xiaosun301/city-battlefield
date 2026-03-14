using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityStandardAssets.Utility
{
    [Serializable]
    public class FOVKick
    {
        [Header("摄像机设置")]
        public Camera Camera;//第一人称视角相机
        [HideInInspector]
        public float originalFov;//相机原始视野
        [Header("视野变化参数")]
        [Tooltip("FOV增加的幅度大小(单位:度)\n建议范围:5-20,过大会导致画面变形")]
        public float FOVIncrease = 10f;//视野增加幅度
        [Tooltip("FOV放大到最大值所需的时间(秒)")]
        public float TimeToIncrease = 1f;           // 视野放大动画持续时间

        [Tooltip("FOV恢复到原始值所需的时间(秒)")]
        public float TimeToDecrease = 1f;
        [Header("动画曲线")]
        [Tooltip("控制FOV变化过程的动画曲线,X轴为时间(0-1),Y轴为强度(0-1)")]
        public AnimationCurve IncreaseCurve;        // 定义FOV变化速率曲线的动画曲线

        public void Setup(Camera camera)
        {
            Camera = camera;//设置相机引用
            originalFov = camera.fieldOfView;//记录相机初始视野
        }

        private void CheckStatus(Camera camera)
        {
            // 检查摄像机引用是否为空
            if (camera == null)
            {
                throw new Exception("FOVKick camera is null, please supply the camera to the constructor");
            }
            // 检查动画曲线是否已设置
            if (IncreaseCurve == null)
            {
                throw new Exception("FOVKick Increase curve is null, please define the curve for the field of view kicks");
            }
        }

        /// <summary>
        /// 动态更换目标摄像机
        /// 功能：在运行时切换FOV效果应用的摄像机目标
        /// 使用场景：多摄像机系统、摄像机切换等情况
        /// </summary>
        /// <param name="camera">新的目标摄像机</param>
        public void ChangeCamera(Camera camera)
        {
            Camera = camera;
        }
        /// <summary>
        /// 放大视野
        /// </summary>
        /// <returns></returns>
        public IEnumerator FOVKickUp()
        {
            //当前进度=(当前FOV-原始FOV)/总增加量
            float t = Mathf.Abs((Camera.fieldOfView - originalFov) / FOVIncrease);

            //指定时间放大视野
            while (t < TimeToIncrease)
            {
                //IncreaseCurve进度先慢后快
                Camera.fieldOfView = originalFov + IncreaseCurve.Evaluate(t / TimeToIncrease);//IncreaseCurve.Evaluate(t/TimeToIncrease)将线性时间转化为非线性
                t += Time.deltaTime;
                //等待下一帧继续执行
                yield return new WaitForEndOfFrame();
            }
            //确保时间结束后，视野达到最大
            Camera.fieldOfView = originalFov + IncreaseCurve.Evaluate(1f) * FOVIncrease;
        }
        /// <summary>
        /// 恢复视野
        /// </summary>
        /// <returns></returns>
        public IEnumerator FOVKickDown()
        {
            float t = Mathf.Abs((Camera.fieldOfView - originalFov) / FOVIncrease);
            while (t > 0)
            {
                Camera.fieldOfView = originalFov + IncreaseCurve.Evaluate(t / TimeToIncrease);
                t -= Time.deltaTime;

                yield return new WaitForEndOfFrame();
            }

            Camera.fieldOfView = originalFov;
        }
    }
}

