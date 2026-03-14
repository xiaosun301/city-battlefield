using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;

    [System.Serializable]
    public class DialogueNode
    {
        [Tooltip("该节点标识")]
        public string noidID;
        [Tooltip("讲话的人")]
        public string characterName;
        [Tooltip("多行文本输入")]
        [TextArea(3,5)]public string dialogueText;
        
        [Tooltip("角色头像")]
        public Sprite characterPortrait;
        [Tooltip("该节点触发的事件")]
        public UnityEvent onNodeReached;
        [Tooltip("后续节点ID")]
        public string[] nextNodeIDs;
    }

    [CreateAssetMenu(fileName ="New Dialogue",menuName ="DialogueData System/DialogueData Data")]
    public class DialogueData : ScriptableObject
    {
        public string dialogueName; // 对话名称
        public DialogueNode[] nodes; // 对话节点数组
        public string startNodeID; // 起始节点ID
    }
    


