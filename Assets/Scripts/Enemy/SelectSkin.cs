using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectSkin : MonoBehaviour
{
    public List<GameObject>selectSkin=new List<GameObject>();
    void Start()
    {
        selectSkin.RemoveAll(it=>it==null);//清除空值
        if(selectSkin==null||selectSkin.Count==0)
        {
            Debug.LogError("皮肤列表为空");
            return;
        }
        foreach(GameObject it in selectSkin)
        {
            if(it!=null)
            it.SetActive(false);
        }

        int index=Random.Range(0,selectSkin.Count);
        if(selectSkin[index]!=null)
        selectSkin[index].SetActive(true);
    }
}
