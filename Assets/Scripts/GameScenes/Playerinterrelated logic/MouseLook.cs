using UnityEngine;
using System;
using UnityEngine.InputSystem;

namespace UnityStandardAssets.Characters.FirstPerson
{
    [Serializable]
    public class MouseLook
    {
        public float PixelScale = 10.0f;//鼠标像素缩放
        public float XSensitivity = 15f;//鼠标X轴灵敏度
        public float YSensitivity = 15f;//鼠标Y轴灵敏度
        public bool clampVerticalRotation = true;//是否锁定垂直旋转,避免玩家将相机旋转过度导致画面倒置
        public float MinimumX = -90F;//垂直旋转最小值（向下）
        public float MaximumX = 90F;//垂直旋转最大值（向上）
        public bool smooth;//是否平滑旋转
        public float smoothTime = 5f;//平滑旋转时间

        private Quaternion m_CharacterTargetRot;//角色目标旋转状态
        private Quaternion m_CameraTargetRot;//摄像机目标旋转状态

        private Mouse _mouse;//鼠标设备实例
        private float _xMouseDelta;//鼠标X轴增量
        private float _yMouseDelta;//鼠标Y轴增量

        // 添加：存储原始灵敏度值
        private float _originalXSensitivity;
        private float _originalYSensitivity;
        private bool _isInitialized = false;

        /// <summary>
        /// 初始化角色和摄像机的旋转状态
        /// 游戏开始时调用
        /// </summary>
        /// <param name="character">角色Transform组件（通常是玩家胶囊体）</param>
        /// <param name="camera">相机Transform组件（第一人称视角相机）</param>
        public void Init(Transform character, Transform camera)
        {
            //初始化目标旋转状态为当前旋转状态，避免偏差
            m_CharacterTargetRot = character.localRotation;
            m_CameraTargetRot = camera.localRotation;

            // 保存原始灵敏度
            _originalXSensitivity = XSensitivity;
            _originalYSensitivity = YSensitivity;
            _isInitialized = true;

            _mouse = Mouse.current;//获取当前鼠标设备
            if (_mouse != null && !_mouse.enabled)
            {
                UnityEngine.InputSystem.InputSystem.EnableDevice(_mouse);
            }

            LockCursor();//锁定光标
        }

         /// <summary>
        /// 只读属性：获取原始X灵敏度
        /// </summary>
        public float OriginalXSensitivity
        {
            get { return _isInitialized ? _originalXSensitivity : XSensitivity; }
        }

        /// <summary>
        /// 只读属性：获取原始Y灵敏度
        /// </summary>
        public float OriginalYSensitivity
        {
            get { return _isInitialized ? _originalYSensitivity : YSensitivity; }
        }

        public void SetSensitivity(float coefficient)
        {
            if (!_isInitialized) return;
            
            XSensitivity = _originalXSensitivity * coefficient;
            YSensitivity = _originalYSensitivity * coefficient;
        }

        /// <summary>
        /// 设置具体的灵敏度值
        /// </summary>
        public void SetSensitivity(float xSensitivity, float ySensitivity)
        {
            XSensitivity = xSensitivity;
            YSensitivity = ySensitivity;
        }

        /// <summary>
        /// 重置灵敏度到原始值
        /// </summary>
        public void ResetSensitivity()
        {
            if (!_isInitialized) return;
            
            XSensitivity = _originalXSensitivity;
            YSensitivity = _originalYSensitivity;
        }


        public void LookRotation(Transform character, Transform camera, Vector2 lookInput)
        {
            // 【关键修改】用外部传入的lookInput（已包含鼠标/手柄视角输入），不再自己读鼠标
            // 计算旋转增量：乘以PixelScale和Time.deltaTime，保持原灵敏度逻辑
            float yRot = lookInput.x * PixelScale * Time.deltaTime * XSensitivity;
            float xRot = -lookInput.y * PixelScale * Time.deltaTime * YSensitivity;

            // 更新目标旋转状态（角色绕Y轴转，相机绕X轴转）
            m_CharacterTargetRot *= Quaternion.Euler(0f, yRot, 0f);
            m_CameraTargetRot *= Quaternion.Euler(xRot, 0f, 0f);

            // 限制垂直旋转角度（避免画面倒置）
            if (clampVerticalRotation)
            {
                m_CameraTargetRot = ClampRotationAroundXAxis(m_CameraTargetRot);
            }

            // 平滑旋转或直接应用旋转
            if (smooth)
            {
                character.localRotation = Quaternion.Slerp(character.localRotation, m_CharacterTargetRot, smoothTime * Time.deltaTime);
                camera.localRotation = Quaternion.Slerp(camera.localRotation, m_CameraTargetRot, smoothTime * Time.deltaTime);
            }
            else
            {
                character.localRotation = m_CharacterTargetRot;
                camera.localRotation = m_CameraTargetRot;
            }
        }
        private void GetMouseInput()
        {
            if (_mouse != null)
            {
                //_mouse.delta.x.ReadValue()获取鼠标X轴移动增量
                //乘以PixelScale进行缩放
                _xMouseDelta = _mouse.delta.x.ReadValue() * PixelScale * Time.deltaTime;
                _yMouseDelta = _mouse.delta.y.ReadValue() * PixelScale * Time.deltaTime;
            }
            else
            {
                _xMouseDelta = 0;
                _yMouseDelta = 0;
            }
            //再次获取鼠标设备，防止丢失
            _mouse = Mouse.current;
        }
        /// <summary>
        /// 限制相机X轴旋转角度
        /// </summary>
        /// <param name="q"></param>
        /// <returns></returns>
        private Quaternion ClampRotationAroundXAxis(Quaternion q)
        {
            q.x /= q.w;
            q.y /= q.w;
            q.z /= q.w;
            q.w = 1.0f;

            float angleX = 114.59156f * Mathf.Atan(q.x);//114.59156=360/(2*PI)转换系数
            angleX = Mathf.Clamp(angleX, MinimumX, MaximumX);
            q.x = Mathf.Tan(angleX * (float)Math.PI / 360f);//转换回四元数值

            return q;
        }

        /// <summary>
        /// 释放光标（显示并解锁）
        /// </summary>
        public void ReleaseCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        /// <summary>
        /// 锁定光标（隐藏并锁定到中心）
        /// </summary>
        public void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    
}
