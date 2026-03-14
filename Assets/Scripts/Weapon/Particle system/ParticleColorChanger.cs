using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleColorChanger : MonoBehaviour
{
    [Serializable]
    public class colorChanger
    {
        public string colorName;
        public ParticleSystem[] particleSystems;
        public Gradient gradient;
    }

    public List<colorChanger> colorChangers;

    [SerializeField] private bool autoApply = false;

    void Update()
    {
        if (autoApply)
        {
            ApplyColors();
            autoApply = false;
        }
    }
    public void ApplyColors()
    {
        foreach (var changer in colorChangers)
        {
            foreach (var ps in changer.particleSystems)
            {
                if(ps!=null)
                {
                    var colorOverLifetime = ps.colorOverLifetime;
                    colorOverLifetime.color = changer.gradient;
                }
            }
        }
    }
    
}
