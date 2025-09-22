using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Idle1Data", menuName = "Scriptable Object/Idle1Data", order = int.MaxValue), System.Serializable]
public class Idle1Data : ScriptableObject
{
    public Idle1Row[] idle1Row;
}
[System.Serializable]
public class Idle1Row{
    public Idle1[] idle1;
}