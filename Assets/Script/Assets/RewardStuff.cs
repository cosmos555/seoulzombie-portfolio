using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "RewardStuff", menuName = "Scriptable Object/RewardStuff", order = int.MaxValue), System.Serializable]
public class RewardStuff : ScriptableObject
{
    public Stuff[] list;
}