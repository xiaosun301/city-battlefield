using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wind : MonoBehaviour
{
    public Transform windFanTF;
    public float rotateSpeed=90f;
    public Vector3 rotateAxis = Vector3.right;
    void Start()
    {

    }

    // void Update()
    // {

    // }
    void FixedUpdate()
    {
        windFanTF.Rotate(rotateAxis * rotateSpeed * Time.deltaTime);
    }
}
