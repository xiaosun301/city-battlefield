using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "FPS/Weapon Data")]

public class WeaponData : ScriptableObject
{
    public List<GunData> GunDataList;
}

[Serializable]
public class GunData
{
    public string name;
    public Sprite GunSprite;
}
