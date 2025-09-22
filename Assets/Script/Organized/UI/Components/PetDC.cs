using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PetDC
{
    public int no;
    public int level;
    public bool purchase = false;
    public bool equip = false;
    public List<StatPair> stat = new List<StatPair>();
}