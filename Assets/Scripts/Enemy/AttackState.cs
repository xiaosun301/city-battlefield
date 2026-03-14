using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : IState
{
    private EnemyFSM stateManager;
    
    private EnemyParameter enemyParameter;
    private AnimatorStateInfo animatorStateInfo;
    private Transform enemyTransform;//敌人
    private Transform playerTransform;//玩家
    private int attackNum;//攻击次数
    private Vector3 attackDirection;//攻击方向
    private float fanshapedDis=10;//扇形攻击距离
    private float fanshapedAngle=150;//扇形角度
    // [Tooltip("调试用，绘制扇形攻击范围")]
    // // 扇形显示相关变量
    // private GameObject sectorGo;
    // private MeshFilter sectorMeshFilter;
    // private MeshRenderer sectorMeshRenderer;
    // private bool shouldShowSector = false;

    public  AttackState(EnemyFSM manager)
    {
        stateManager=manager;
        enemyParameter=manager.enemyParameter;
        enemyTransform=stateManager.GetEnemyTransform();
        playerTransform=stateManager.GetPlayerTransform();
    }
    public void OnEnter()
    {
        enemyParameter.animator.SetBool("Attack",true);
        stateManager.TurnToPlayer();
        attackDirection=Vector3.forward;//锁定当前朝向
        attackNum=0;//重置攻击次数

        // // 绘制扇形区域
        //  // 进入攻击状态时开始显示扇形区域
        // shouldShowSector = true;
        // if (sectorGo != null)
        // {
        //     sectorGo.SetActive(true);
        // }
    }
    public void OnUpdate()
    {
        if(Time.frameCount%3==0)
        {
            if(enemyParameter.diastanceFromPlayer>enemyParameter.AttackDistance)
            {
                //超过攻击距离转变为追踪状态
                stateManager.TransitionState(StateType.Chase);
                return;
            }
        }
        
        // // 持续更新扇形区域位置和方向
        // if (shouldShowSector && sectorGo != null)
        // {
        //     UpdateSectorPositionAndRotation();
        // }

        animatorStateInfo=enemyParameter.animator.GetCurrentAnimatorStateInfo(0);
        //获取播放进度
        double playingProgressNum=animatorStateInfo.normalizedTime;
        //获取整数部分
        double playingIntPart=Math.Truncate(playingProgressNum);
        //获取小数部分
        double playingDecimalPart=playingProgressNum-playingIntPart;
        if(playingDecimalPart<=0.05f)
        {
            //重新获取当前朝向
            stateManager.TurnToPlayer();
            attackDirection=enemyTransform.forward;
        }
        if(animatorStateInfo.IsName("Base.Attack")&&playingDecimalPart>=0.4f&&attackNum<=playingIntPart)
        {
            attackNum++;
            Attack();
        }

    }
    public void OnExit()
    {
        enemyParameter.animator.SetBool("Attack",false);
        attackNum=0;

        // // 退出攻击状态时隐藏扇形区域
        // shouldShowSector = false;
        // if (sectorGo != null)
        // {
        //     sectorGo.SetActive(false);
        // }
    }
    private void Attack()
    {
        Debug.Log("AttackState调用Attack方法");
        //获取敌人攻击半径内的碰撞体
        Collider[]hitColliders=Physics.OverlapSphere(enemyTransform.position,fanshapedDis);

        int hurtValue=UnityEngine.Random.Range(15,25);//随机伤害值
        
        foreach(var hit in hitColliders)
        {
            //根据标签查找玩家
            if(hit.CompareTag("Player"))
            {
                Debug.Log("找到玩家，进行攻击判定");
                //获取方向距离
                Vector3 enemyToplayer=hit.transform.position-enemyTransform.position;
                float sqrDistance=enemyToplayer.sqrMagnitude;
                if(sqrDistance<fanshapedDis*fanshapedDis)
                {
                    //获取攻击方向和enemyToplayer的余弦值
                    float dot=Vector3.Dot(enemyToplayer.normalized,attackDirection.normalized);
                    //余弦值转为度数
                    float cosdot=Mathf.Acos(dot)*Mathf.Rad2Deg;
                     //绘制扇形区域
                     //ToDrawSectorSolid(enemyTransform.position, fanshapedAngle, fanshapedDis);
                    if(cosdot<=fanshapedAngle*0.5f)
                    {
                        //攻击逻辑
                            if( playerTransform.GetComponent<PlayerHP>()==null)
                        {
                            Debug.LogError("玩家PlayerHP脚本未找到，无法造成伤害");
                            return;
                        }
                        
                        playerTransform.GetComponent<PlayerHP>().TakeDamage(hurtValue);
                        break;
                    }
                }
            }
        }
    }

    // /// <summary>
    // /// 创建扇形网格对象
    // /// </summary>
    // private void CreateSectorObject()
    // {
    //     if (sectorGo != null) return;

    //     sectorGo = new GameObject("AttackSector");
    //     sectorMeshFilter = sectorGo.AddComponent<MeshFilter>();
    //     sectorMeshRenderer = sectorGo.AddComponent<MeshRenderer>();

    //     // 使用半透明材质
    //     Material material = new Material(Shader.Find("Standard"));
    //     material.color = new Color(1, 0, 0, 0.3f); // 红色半透明
    //     material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
    //     material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
    //     material.SetInt("_ZWrite", 0);
    //     material.DisableKeyword("_ALPHATEST_ON");
    //     material.EnableKeyword("_ALPHABLEND_ON");
    //     material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
    //     material.renderQueue = 3000;

    //     sectorMeshRenderer.material = material;
    //     sectorGo.SetActive(false);
        
    //     // 初始创建网格
    //     UpdateSectorMesh();
    // }

    // /// <summary>
    // /// 更新扇形网格位置和旋转
    // /// </summary>
    // private void UpdateSectorPositionAndRotation()
    // {
    //     if (sectorGo == null) return;

    //     // 设置位置（稍微抬高避免与地面重叠）
    //     sectorGo.transform.position = enemyTransform.position + Vector3.up * 0.1f;
        
    //     // 设置旋转方向与攻击方向一致
    //     if (attackDirection != Vector3.zero)
    //     {
    //         sectorGo.transform.rotation = Quaternion.LookRotation(attackDirection);
    //     }
        
    //     // 更新网格形状
    //     UpdateSectorMesh();
    // }

    // /// <summary>
    // /// 更新扇形网格形状
    // /// </summary>
    // private void UpdateSectorMesh()
    // {
    //     if (sectorMeshFilter == null) return;

    //     int pointAmount = 36; // 减少点数提高性能
    //     float eachAngle = fanshapedAngle / pointAmount;

    //     Vector3 center = Vector3.zero;
    //     List<Vector3> vertices = new List<Vector3>();
    //     List<int> triangles = new List<int>();

    //     vertices.Add(center);

    //     // 生成扇形顶点
    //     for (int i = 0; i <= pointAmount; i++)
    //     {
    //         float angle = -fanshapedAngle / 2 + eachAngle * i;
    //         Vector3 pos = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * fanshapedDis;
    //         vertices.Add(pos);
    //     }

    //     // 生成三角形
    //     for (int i = 0; i < pointAmount; i++)
    //     {
    //         triangles.Add(0);
    //         triangles.Add(i + 1);
    //         triangles.Add(i + 2);
    //     }

    //     Mesh mesh = new Mesh();
    //     mesh.vertices = vertices.ToArray();
    //     mesh.triangles = triangles.ToArray();
    //     mesh.RecalculateNormals();

    //     sectorMeshFilter.mesh = mesh;
    // }


    // GameObject go;
    // MeshFilter mf;
    // MeshRenderer mr;
    // Shader shader;

    // // 绘制实心扇形
    // private void ToDrawSectorSolid(Vector3 center, float angle, float radius)
    // {
    //     int pointAmount = 100;
    //     float eachAngle = angle / pointAmount;

    //     Vector3 forward = attackDirection;
    //     List<Vector3> vertices = new List<Vector3>();

    //     vertices.Add(center);
    //     for (int i = 0; i < pointAmount; i++)
    //     {
    //         Vector3 pos = Quaternion.Euler(0f, -angle / 2 + eachAngle * (i - 1), 0f) * forward * radius + center;
    //         vertices.Add(pos);
    //     }
    //     CreateMesh(vertices);
    // }
    // /// <summary>
    // /// 绘制攻击图形区域
    // /// </summary>
    // /// <param name="vertices"></param>
    // /// <returns></returns>
    // // 创建网格
    // private GameObject CreateMesh(List<Vector3> vertices)
    // {
    //     int[] triangles;
    //     Mesh mesh = new Mesh();

    //     int triangleAmount = vertices.Count - 2;
    //     triangles = new int[3 * triangleAmount];

    //     // 根据三角形的个数，来计算绘制三角形的顶点顺序
    //     for (int i = 0; i < triangleAmount; i++)
    //     {
    //         triangles[3 * i] = 0;
    //         triangles[3 * i + 1] = i + 1;
    //         triangles[3 * i + 2] = i + 2;
    //     }

    //     if (go == null)
    //     {
    //         go = new GameObject("mesh");
    //         go.transform.position = new Vector3(0f, 0.1f, 0.5f);

    //         mf = go.AddComponent<MeshFilter>();
    //         mr = go.AddComponent<MeshRenderer>();

    //         shader = Shader.Find("Unlit/Color");
    //     }

    //     mesh.vertices = vertices.ToArray();
    //     mesh.triangles = triangles;

    //     mf.mesh = mesh;
    //     mr.material.shader = shader;
    //     mr.material.color = Color.red;

    //     return go;
    // }
}
