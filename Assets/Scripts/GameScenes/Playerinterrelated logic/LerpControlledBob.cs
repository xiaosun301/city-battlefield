using System;
using System.Collections;
using UnityEngine;

namespace UnityStandardAssets.Utility
{
    /// <summary>
    /// 线性插值控制的上下摆动效果
    /// 通常用于模拟相机在角色行走、奔跑时的上下浮动效果
    /// </summary>
    [Serializable]
    public class LerpControlledBob
    {
        [Tooltip("摆动周期的持续时间（秒）")]
        public float BobDuration;
        
        [Tooltip("摆动的幅度")]
        public float BobAmount;

        // 当前摆动偏移量
        private float m_Offset;

        /// <summary>
        /// 获取当前摆动偏移量
        /// </summary>
        /// <returns>当前偏移值</returns>
        public float Offset()
        {
            return m_Offset;
        }

        /// <summary>
        /// 执行完整的摆动周期协程
        /// </summary>
        /// <returns>IEnumerator 用于协程执行</returns>
        public IEnumerator DoBobCycle()
        {
            // 第一阶段：从0摆动到最大幅度
            float t2 = 0f;
            while (t2 < BobDuration)
            {
                // 使用线性插值从0渐变到BobAmount
                // t2/BobDuration 计算当前进度比例（0到1）
                m_Offset = Mathf.Lerp(0f, BobAmount, t2 / BobDuration);
                t2 += Time.deltaTime; // 累计时间
                yield return new WaitForFixedUpdate(); // 等待固定物理更新帧
            }

            // 第二阶段：从最大幅度摆动回0
            t2 = 0f;
            while (t2 < BobDuration)
            {
                // 使用线性插值从BobAmount渐变回0
                m_Offset = Mathf.Lerp(BobAmount, 0f, t2 / BobDuration);
                t2 += Time.deltaTime;
                yield return new WaitForFixedUpdate();
            }

            // 重置偏移量为0，确保回到精确的初始位置
            m_Offset = 0f;
        }
    }
}