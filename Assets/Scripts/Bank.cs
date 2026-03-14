using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class  Bank : MonoBehaviour
{
    public static Bank Instance{get;private set;}
    private float currentMoney;
    private float initialMoney=1500f;
    private const String Save_Key="Bank";
    public float GetCurrentMoney()=>currentMoney;
    void Awake()
    {
        if(Instance==null)
        {
            Instance=this;
            DontDestroyOnLoad(gameObject);

            currentMoney=initialMoney;
            SaveBankData();
            //LoadBankData();

        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        SaveBankData();
    }
    private void LoadBankData()
    {
        if(PlayerPrefs.HasKey(Save_Key))
        {
            currentMoney=PlayerPrefs.GetFloat(Save_Key);
        }else
        {
            currentMoney=initialMoney;
            SaveBankData();
        }
        UIManage.Instance.UpdateMoneyText();
    }
    private void SaveBankData()
    {
        PlayerPrefs.SetFloat(Save_Key,currentMoney);
        PlayerPrefs.Save();
    }
    public void AddMoney(float money)
    {
        Debug.Log("Bank:AddMoney: "+money);
        currentMoney+=money;
        UIManage.Instance.UpdateMoneyText();
        SaveBankData();
    }
    public bool ReduceMoney(float money)
    {
        if(currentMoney>=money)
        {
            currentMoney-=money;
            UIManage.Instance.UpdateMoneyText();
            SaveBankData();
            return true;
        }
        else
        {
            return false;
        }
    }
}
