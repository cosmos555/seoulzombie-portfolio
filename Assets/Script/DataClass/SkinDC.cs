using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SkinDC
{
    public int no;
    public string type;
    public int level;
    public int count;
    public List<StatPair> stat = new List<StatPair>();
    public int s;
}