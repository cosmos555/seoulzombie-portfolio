using UnityEngine;

[System.Serializable]
public class Deal
{
    public long att;
    public long sat;
    public float hp;
    public float mhp;
    public float lhp;
    
    public long cat; //치명타 추가 피해
    public float criticalRate; //치명타 확률
    public float defIgnore; //방어력 무시

    public double this[int index]{
        get{
            switch(index){
                case 0: return att;
                case 1: return sat;
                case 2: return hp;
                case 3: return mhp;
                case 4: return lhp;
                case 5: return cat;
                case 6: return criticalRate;
                case 7: return defIgnore;
                default: return 0;
            }
        }
        set{
            switch(index){
                case 0: att = (long)value; break;
                case 1: sat = (long)value; break;
                case 2: hp = (float)value; break;
                case 3: mhp = (float)value; break;
                case 4: lhp = (float)value; break;
                case 5: cat = (long)value; break;
                case 6: criticalRate = (float)value; break;
                case 7: defIgnore = (float)value; break;
            }
        }
    }
    public int Count{
        get{
            return 8;
        }
    }
}