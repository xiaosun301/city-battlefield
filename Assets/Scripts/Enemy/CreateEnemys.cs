using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random=UnityEngine.Random;
public class CreateEnemys : MonoBehaviour
{
    [Tooltip("敌人预制体")]
    public GameObject[] enemyPrefabs;
    [Tooltip("生成敌人时间间隔")]
    public float createTime;
    [Tooltip("生成范围")]
    public Vector3 createArea=new Vector3(10f,10f,10f);
    private float time;//计时器

    private int index;
    void Start()
    {
        time=createTime;
    }
    void Update()
    {
        time-=Time.deltaTime;
        if(time<=0f)
        {
            CreateEnemy();
            time=createTime;
        }
    }
    private void CreateEnemy()
    {
        Vector3 createposition=new Vector3(
            Random.Range(-createArea.x/2,createArea.x/2),
            createArea.y,
            Random.Range(-createArea.z/2,createArea.z/2)
        );
        createposition+=transform.position;
        index=Random.Range(0,enemyPrefabs.Length);
        Instantiate(enemyPrefabs[index],createposition,Quaternion.identity);
        
    }

}
