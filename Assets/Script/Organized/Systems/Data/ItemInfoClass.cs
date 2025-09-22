using UnityEngine;

[System.Serializable]
public class ItemInfoClass
{
    public int no;
    public string type;
    public string subType;
    public string name;
    public int grade;
    public int level;
    public Weapon[] weapon;
    public Stat stat;
    public Stat lStat;
    public string[] stickType;
    public RuntimeAnimatorController[] img;
    public Sprite icon;
    public bool open=true;
}