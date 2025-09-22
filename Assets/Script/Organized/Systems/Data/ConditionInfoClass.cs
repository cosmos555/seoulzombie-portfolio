using UnityEngine;

[System.Serializable]
public class ConditionInfoClass : MonoBehaviour
{
    [HideInInspector] public int no;
    public string name;
    public bool hostile;
    public int level;
    public string type;
    public Stat stat;
    public GameObject projectile;
    public Sprite icon;
    public bool open=true;
}