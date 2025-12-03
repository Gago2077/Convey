using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[Serializable]
public struct ItemData
{
    public int _id;
    public GameObject _obj;
    [FormerlySerializedAs("_buttonSprite")] public Sprite sprite;
}