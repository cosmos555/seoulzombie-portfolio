using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class Serialization<T>
{
    [SerializeField]
    List<T> list;
    public List<T> ToList() { return list; }
    public Serialization(List<T> target) { this.list = target; }
}