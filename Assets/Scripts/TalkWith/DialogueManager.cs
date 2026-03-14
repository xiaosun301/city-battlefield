using System.Collections;
using System.Collections.Generic;
using Boo.Lang.Compiler.Ast;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance {get;private set;}
    [Header("UI 模块")]
    [Tooltip("对话面板")]
    public GameObject dialoguePanel;//对话面板
    [Tooltip("对话者名字")]
    public TextMeshProUGUI characterNameText;//角色名字、
    [Tooltip("对话内容")]
    public TextMeshProUGUI dialogueContentText;//对话内容
    [Tooltip("对话者头像")]
    public Image characterProtraitImage;//头像

    [Header("TexT")]
    [Tooltip("打字时间间隔")]
    
    public float typingSpeed=0.05f;//打字显示下一个字的时间间隔
    [Tooltip("打字音效")]
    public AudioClip typing;
    private  AudioSource audioSource;//播放音效组件
    private DialogueData currentDialogueData;//当前正在进行的对话数据
    private DialogueNode currentNode;//当前显示对话的节点
    private Dictionary<string,DialogueNode>nodeDictionary=new Dictionary<string, DialogueNode>();//通过节点ID查找节点
    private Coroutine typingCoroutine;//存储打字机效果的协程引用，用于停止协程
    private bool isTyping=false;//当前是否使用打字效果

    private void Awake()
    {
        if(Instance==null)
        {
            Instance=this;
        }
        else
        {
            Destroy(gameObject);
        }
        // if(UIManage.Instance.weaponUI)
        // UIManage.Instance.weaponUI.SetActive(false);
    }
    private void Start()
    {
        audioSource=GetComponent<AudioSource>();
        audioSource.clip=typing;
    }
    private void Update()
    {
        HandleInput();
    }
    /// <summary>
    /// 开始对话
    /// 
    /// </summary>
    /// <param name="dialogueData"></param>
    public void StartDialogue(DialogueData dialogueData)
    {
        UIManage.Instance.weaponManager.enabled=false;
        
        if(dialogueData==null)return;
        currentDialogueData=dialogueData;
        //清空节点
        nodeDictionary.Clear();
        foreach(var node in dialogueData.nodes)
        {
            //建立节点ID与节点的映射
            if(!string.IsNullOrEmpty(node.noidID))
            {
                nodeDictionary[node.noidID]=node;
            }
        }
        dialoguePanel.SetActive(true);
        //若该节点不存在，默认从第一个节点开始
        if(!string.IsNullOrEmpty(dialogueData.startNodeID)&&nodeDictionary.ContainsKey(dialogueData.startNodeID))
        {
            JumpToNode(dialogueData.startNodeID);
        }
        else if(dialogueData.nodes.Length>0)
        {
            JumpToNode(dialogueData.nodes[0].noidID);
        }
    }
    /// <summary>
    /// 根据节点ID找到指定对话
    /// </summary>
    /// <param name="targetNodeID"></param>
    public void JumpToNode(string targetNodeID)
    {
        //检查该节点是否存在
        if(nodeDictionary.ContainsKey(targetNodeID))
        {
            currentNode=nodeDictionary[targetNodeID];//设置当前节点
            DisplayNode(currentNode);
        }
        else
        {
            Debug.LogWarning($"对话节点不存在：{targetNodeID}");
            EndDialogue();//停止对话
        }
    }
    /// <summary>
    /// 显示对话文本
    /// </summary>
    /// <param name="node"></param>
    private void DisplayNode(DialogueNode node)
    {
        //更新UI
        characterNameText.text=node.characterName;
        characterProtraitImage.sprite=node.characterPortrait;
        //停止之前的打字效果，防止运行多个协程
        if(typingCoroutine!=null)
        {
            StopCoroutine(typingCoroutine);
            audioSource.Stop();
        }
        typingCoroutine=StartCoroutine(TypeSentence(node.dialogueText));
        // 触发节点到达事件，允许执行自定义逻辑（如播放音效、触发动画等）
        node.onNodeReached?.Invoke();
    }
    /// <summary>
    /// 使用打字机效果
    /// </summary>
    /// <param name="sentence"></param>
    /// <returns></returns>
    IEnumerator TypeSentence(string sentence)
    {
        audioSource.Play();
        isTyping=true;//标记正在输入文字中
        dialogueContentText.text="";//清空文本内容
        //将string类型文本逐字转化为char类型，添加到输出文本框中
        foreach(char letter in sentence.ToCharArray())
        {
            dialogueContentText.text+=letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        audioSource.Stop();
    }
    /// <summary>
    /// 停止对话
    /// </summary>
    public void EndDialogue()
    {
        if(typingCoroutine!=null)
        {
            StopCoroutine(typingCoroutine);
        }
        dialoguePanel.SetActive(false);//隐藏对话面板
        //重置状态
        currentDialogueData=null;
        currentNode=null;
        nodeDictionary.Clear();
        isTyping=false;
        UIManage.Instance.weaponManager.enabled=true;
        //UIManage.Instance.weaponUI.SetActive(true);
        UIManage.Instance.BankCountUI.SetActive(true);
    }
    /// <summary>
    /// 停止打字效果，直接显示完整文本
    /// </summary>
    public void CompleteTyping()
    {
        if(isTyping&&typingCoroutine!=null)
        {
            StopCoroutine(typingCoroutine);
            dialogueContentText.text=currentNode.dialogueText;//直接显示完整文本
            audioSource.Stop();//停止播放打字音效
            isTyping=false;
            
        }
    }
    /// <summary>
    /// 显示下一句对话
    /// </summary>
    public void DisplayNextSentence()
    {
        //完成当前完整文本显示
        if(isTyping)
        {
            CompleteTyping();
            return;
        }
        //检查当前节点是否有后续节点
        if(currentDialogueData!=null&&currentNode.nextNodeIDs!=null&&currentNode.nextNodeIDs.Length>0)
        {
            
            JumpToNode(currentNode.nextNodeIDs[0]);
        }
        else
        {
            EndDialogue();
        }
    }
    public void HandleInput()
    {
        Debug.Log("检测到加快文本显示按键按下");
        //检索输入，加快文本显示
        if(Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))
        {
            DisplayNextSentence();//显示下一句话
        }
    }
    
}
