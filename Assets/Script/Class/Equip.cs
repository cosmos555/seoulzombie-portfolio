using UnityEngine;

[System.Serializable]
public class Equip
{
    public int weapon;
    public int hat;
    public int top;
    public int bottom;
    public int shoes;
    public int hair;
    public int face;
    public int gender;

    public int this[int index]{
        get{
            switch(index){
                case 0: return weapon;
                case 1: return hat;
                case 2: return top;
                case 3: return bottom;
                case 4: return shoes;
                case 5: return hair;
                case 6: return face;
                default: return 0;
            }
        }
        set{
            switch(index){
                case 0: weapon = value; break;  //1
                case 1: hat = value; break;    //2
                case 2: top = value; break;   //3
                case 3: bottom = value; break;    //4
                case 4: shoes = value; break;     //5
                case 5: hair = value; break;  //6
                case 6: face = value; break;  //7
            }
        }
    }
    public int Count{
        get{
            return 7;
        }
    }
}