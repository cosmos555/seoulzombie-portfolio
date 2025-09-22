using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Object/Weapon", order = int.MaxValue), System.Serializable]
public class WeaponInfo : ScriptableObject
{
    public int attackType;
    public int range;
    public int attackTerm;
    public int cooltime;
    public int rapid;
    public int count;
    public int ammo;
    public int reloadTime;
    public string reloadSound;
    public string projectile;
}