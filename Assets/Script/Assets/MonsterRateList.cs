using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "MonsterRateList", menuName = "Scriptable Object/MonsterRateList", order = int.MaxValue), System.Serializable]
public class MonsterRateList : ScriptableObject
{
    public MonsterRate[] monster;
    public MonsterRate[] boss;
}