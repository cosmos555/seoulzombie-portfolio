using UnityEngine;

[System.Serializable]
public class ActiveIC : MonoBehaviour
{
    [HideInInspector] public int no;
    public string name;
    public int grade;
    public int level;
    public GameObject activeObject;
    public bool sticky = true;
    public Sprite icon;
    public ActiveSpec value;
    public ActiveSpec lValue;
    public ActiveSpec mValue;
    public bool motion = true;
    public string animation;
    public int animationNo;
    public bool animationLoop = false;
    public bool atStart = false;
    public bool possibleAttack = false;
    public bool isTarget = false;
    public string[] stickType;
    public RuntimeAnimatorController[] img;
    [TextArea] public string explain;
    public bool open=true;
}