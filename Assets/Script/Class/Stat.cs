using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class Stat
{
    //기본 능력치
    public long att; //공격력
    public long mhp; //HP
    public int msp; //SP
    public long rhp; //HP 재생
    public long sat; //스킬 공격력
    public long cat; //치명타 추가 피해
    public long def; //피해 감소 (방어력)
    public int rsp; //SP 재생
    public long aat; //피흡

    public long closeAtt; //근접공격력(기본공격)
    public long rangeAtt; //원거리공격력(기본공격)
    public int moreAmmo; //더 많은 탄약
    

    //비율 능력치
    public float criticalRate; //치명타 확률
    public float attInc; //공격력 증가
    public float mhpInc; //HP증가
    public float satInc; //스킬 공격력 증가
    public float catInc; //치명타 추가 피해 증가
    public float defInc; //피해감소 증가
    public float attSpeedInc;  //공격 속도 증감분
    public float closeAttInc; //근접공격력 증감분
    public float rangeAttInc; //원거리공격력 증감분
    public float moveSpeed;
    public float defAttInc; //방어력에 따른 공격력 증가
    public float hpAttInc;  //체력에 따른 공격력 증가

    //기타 능력치
    public float goldInc;   //골드 추가 획득
    public float expInc;    //경험치 추가 획득
    public float dropInc;   //드랍 확률 추가
    public float defIgnore; //방어력 무시
    public float defRate;   //방어율

    public double this[int index]{
        get{
            switch(index){
                case 0: return att;
                case 1: return mhp;
                case 2: return msp;
                case 3: return rhp;
                case 4: return sat;
                case 5: return cat;
                case 6: return def;
                case 7: return rsp;
                case 8: return aat;
                case 9: return closeAtt;
                case 10: return rangeAtt;
                case 11: return moreAmmo;
                case 12: return criticalRate;
                case 13: return attInc;
                case 14: return mhpInc;
                case 15: return satInc;
                case 16: return catInc;
                case 17: return defInc;
                case 18: return attSpeedInc;
                case 19: return closeAttInc;
                case 20: return rangeAttInc;
                case 21: return moveSpeed;
                case 22: return defAttInc;
                case 23: return hpAttInc;
                case 24: return goldInc;
                case 25: return expInc;
                case 26: return dropInc;
                case 27: return defIgnore;
                case 28: return defRate;
                default: return 0;
            }
        }
        set{
            switch(index){
                case 0: att = (long)value; break;
                case 1: mhp = (long)value; break;
                case 2: msp = (int)value; break;
                case 3: rhp = (long)value; break;
                case 4: sat = (long)value; break;
                case 5: cat = (long)value; break;
                case 6: def = (long)value; break;
                case 7: rsp = (int)value; break;
                case 8: aat = (long)value; break;
                case 9: closeAtt = (long)value; break;
                case 10: rangeAtt = (long)value; break;
                case 11: moreAmmo = (int)value; break;
                case 12: criticalRate = (float)value; break;
                case 13: attInc = (float)value; break;
                case 14: mhpInc = (float)value; break;
                case 15: satInc = (float)value; break;
                case 16: catInc = (float)value; break;
                case 17: defInc = (float)value; break;
                case 18: attSpeedInc = (float)value; break;
                case 19: closeAttInc = (float)value; break;
                case 20: rangeAttInc = (float)value; break;
                case 21: moveSpeed = (float)value; break;
                case 22: defAttInc = (float)value; break;
                case 23: hpAttInc = (float)value; break;
                case 24: goldInc = (float)value; break;
                case 25: expInc = (float)value; break;
                case 26: dropInc = (float)value; break;
                case 27: defIgnore = (float)value; break;
                case 28: defRate = (float)value; break;
            }
        }
    }
    public int Count{
        get{
            return 29;
        }
    }
    

/*
xp += Global.data.stat.att;    
        xp += Global.data.stat.mhp/10;    
        xp += Global.data.stat.msp/10;    
        xp += Global.data.stat.sat;    
        xp += Global.data.stat.cat/2;    
        xp += Global.data.stat.def*10;
*/


}