using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Sticker", menuName = "Scriptable Object/Sticker", order = int.MaxValue), System.Serializable]
public class Sticker : ScriptableObject
{
    public string[] stickType;
    public RuntimeAnimatorController[] img;
}