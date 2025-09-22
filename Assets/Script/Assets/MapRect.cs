using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "MapRect", menuName = "Scriptable Object/MapRect", order = int.MaxValue), System.Serializable]
public class MapRect : ScriptableObject
{
    public int mapMinX = 0, mapMaxX = 0, mapMinY = 0, mapMaxY = 0;
}