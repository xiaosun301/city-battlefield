using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class WeaponPrice : MonoBehaviour
{
    public static WeaponPrice Instance;
    public List<GameObject> gunPrice;
    
    public List<String> gunNames;
    public float showTime;
    private Coroutine currentCoroutine;
    private void Awake()
    {
        if(Instance==null)
        {
            Instance=this;
        }
    }
    public void ShowPrice(string gunName)
    {
        for(int i=0;i<gunNames.Count;i++)
        {
            if(gunNames[i].Equals(gunName))
            {
                if(currentCoroutine!=null)
                {
                    StopCoroutine(currentCoroutine);
                }
                    currentCoroutine=StartCoroutine(ShowpricePenal(i));
                
            }
        }
    }
    IEnumerator ShowpricePenal(int i)
    {
        gunPrice[i].SetActive(true);
        UIManage.Instance.BuyGunUI.SetActive(true);
        yield return new WaitForSeconds(showTime);
        gunPrice[i].SetActive(false);
        UIManage.Instance.BuyGunUI.SetActive(false);
    }

}
