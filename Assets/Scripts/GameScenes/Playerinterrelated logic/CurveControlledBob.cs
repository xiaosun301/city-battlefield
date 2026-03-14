using System.Collections;
using System;
using UnityEngine;

namespace UnityStandardAssets.Utility
{
    [Serializable]
    public class CurveControlledBob
    {
        public float HorizontalBobRange = 0.33f;//水平摆动幅度系数
        public float VerticalBobRange = 0.33f;//竖直摆动幅度系数

        public float VerticalHorizontalRatio = 1f;//水平竖直比例系数

        //视野晃动周期
        public AnimationCurve Bobcurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.5f, 1f),
            new Keyframe(1f, 0f),
            new Keyframe(1.5f, -1f),
            new Keyframe(2f, 0f)
        );

        private float m_CyclePositionX;//x轴摆动周期位置
        private float m_CyclePositionY;//y轴摆动周期位置

        private float m_BobBaseInterval;//摆动间隔
        private Vector3 m_OriginalCameraPosition;//相机初始位置
        private float m_Time;//动画曲线总时长

        public void Setup(Camera camera, float bobBaseInterval)
        {
            m_BobBaseInterval = bobBaseInterval;//脚步声间隔

            m_OriginalCameraPosition = camera.transform.position;//获取相机初始位置
            //获取动画曲线总时长(最后一个关键帧的时间)
            m_Time = Bobcurve[Bobcurve.length - 1].time;
        }
        
        public Vector3 DoHeadBob(float speed)
        {
            //根据动画曲线计算水平和垂直方向
            float x = m_OriginalCameraPosition.x + Bobcurve.Evaluate(m_CyclePositionX) * HorizontalBobRange;
            float y = m_OriginalCameraPosition.y + Bobcurve.Evaluate(m_CyclePositionY) * VerticalBobRange;
            //更新周期位置
            m_CyclePositionX += speed * Time.deltaTime / m_BobBaseInterval;
            m_CyclePositionY += speed * Time.deltaTime / m_BobBaseInterval * VerticalHorizontalRatio;
            //周期位置超过曲线时长回到起点
            if (m_CyclePositionX > m_Time)
            {
                m_CyclePositionX -= m_Time;
            }
            if (m_CyclePositionY > m_Time)
            {
                m_CyclePositionY -= m_Time;
            }

            return new Vector3(x, y, 0f);
        }


    }
}
