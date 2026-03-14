using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerFootstepListener : MonoBehaviour
{
    public AudioSource FootstepAudioSource; // 指定用于播放脚步声的AudioSource组件
    public AudioClip FootstepAudioClip; // 指定播放的音频剪辑
    public CharacterController characterController; // 角色控制器组件引用

    private void Start()
    {
        // 确保在开始时获取了CharacterController组件的引用
        characterController = GetComponent<CharacterController>();
    }

    private void FixedUpdate()
    {
        // 检查角色是否在地面上并且有移动速度
        if (characterController.isGrounded && characterController.velocity.magnitude > 0.1f)
        {
            PlayFootstepAudio();
        }
    }

    // 播放脚步声
    private void PlayFootstepAudio()
    {
        // 如果音频源当前没有播放音频，播放指定的脚步声音频
        if (!FootstepAudioSource.isPlaying)
        {
            FootstepAudioSource.clip = FootstepAudioClip;
            FootstepAudioSource.Play();
        }
    }
}
