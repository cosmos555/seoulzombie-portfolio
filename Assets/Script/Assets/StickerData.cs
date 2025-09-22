using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "StickerData", menuName = "Scriptable Object/StickerData", order = int.MaxValue), System.Serializable]
public class StickerData : ScriptableObject
{
    public StickerRow[] stickerRow;
}
[System.Serializable]
public class StickerRow{
    public Sticker[] sticker;
}