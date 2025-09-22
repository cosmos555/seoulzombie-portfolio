using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Idle1", menuName = "Scriptable Object/Idle1", order = int.MaxValue), System.Serializable]
public class Idle1 : ScriptableObject
{
    public string[] stickType;
    public Sprite[] img;
}