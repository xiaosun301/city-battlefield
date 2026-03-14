using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunTypes : MonoBehaviour
{
    public enum GunType
    {
        AK47,
        HandGun,
        SMG,
        RGP,
        Sniper,
    }
    public GunType currentGunType;
    public string gunName;
}
