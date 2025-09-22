using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "ItemIconData", menuName = "Scriptable Object/ItemIconData", order = int.MaxValue), System.Serializable]
public class ItemIconData : ScriptableObject
{
    public SpriteRow[] row;
}
[System.Serializable]
public class SpriteRow{
    public Sprite[] img;
}