using UnityEngine;

[System.Serializable]
public class UserOption
{
    public int diaCount;
    public int pvpweek;
    public int pvpQuick;

    public double this[int index]{
        get{
            switch(index){
                case 0: return diaCount;
                case 1: return pvpweek;
                case 2: return pvpQuick;
                default: return 0;
            }
        }
        set{
            switch(index){
                case 0: diaCount = (int)value; break;
                case 1: pvpweek = (int)value; break;
                case 2: pvpQuick = (int)value; break;
            }
        }
    }
    public int Count{
        get{
            return 3;
        }
    }
}