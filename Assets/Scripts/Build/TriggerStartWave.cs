using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WaveSystem;

public class TriggerStartWave : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("¼ì²âµ½Íæ¼Ò");
            if(GameManager.Instance==null)
            {
                Debug.Log("GameManaage.InstanceÎª¿Õ");
                return;
            }GameManager.Instance.StartWave();
            
        }
    }
}
