using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 触发对话脚本
/// </summary>
public class DialogueTrigger : MonoBehaviour
{
    [Tooltip("对话资源")]
    public DialogueData dialogueData;
    private void OnTriggerEnter(Collider other)
    {
        
        if(other.CompareTag("Player"))
        {
            Debug.Log("检查到玩家");
            DialogueManager.Instance.StartDialogue(dialogueData);
        }        
    }
}
