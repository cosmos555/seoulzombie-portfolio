using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "ActiveSpec", menuName = "Scriptable Object/ActiveSpec", order = int.MaxValue), System.Serializable]
public class ActiveSpec : ScriptableObject
{
    public float usingTime;
    public float coolTime;
    public float coolTimeRange;
    public long attDamage;
    public float attRate;
    public long satDamage;
    public float satRate;
    public float hp;
    public float mhp;
    public float lhp;
    public float count;
    public float rate;
    public float sp;
    public float minRange;
    public float maxRange;
    public ConditionData[] condition;
}