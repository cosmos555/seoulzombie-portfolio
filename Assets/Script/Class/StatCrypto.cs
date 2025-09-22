using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class StatCrypto
{
    //기본 능력치
    public string att; //공격력
    public string mhp; //HP
    public string msp; //SP
    public string rhp; //HP 재생
    public string sat; //스킬 공격력
    public string cat; //치명타 추가 피해
    public string def; //피해 감소 (방어력)
    public string rsp; //SP 재생
    public string aat; //피흡

    public string closeAtt; //근접공격력(기본공격)
    public string rangeAtt; //원거리공격력(기본공격)
    public string moreAmmo; //더 많은 탄약
    

    //비율 능력치
    public string criticalRate; //치명타 확률
    public string attInc; //공격력 증가
    public string mhpInc; //HP증가
    public string satInc; //스킬 공격력 증가
    public string catInc; //치명타 추가 피해 증가
    public string defInc; //피해감소 증가
    public string attSpeedInc;  //공격 속도 증감분
    public string closeAttInc; //근접공격력 증감분
    public string rangeAttInc; //원거리공격력 증감분
    public string moveSpeed;
    public string defAttInc; //방어력에 따른 공격력 증가
    public string hpAttInc;  //체력에 따른 공격력 증가

    //기타 능력치
    public string goldInc;   //골드 추가 획득
    public string expInc;    //경험치 추가 획득
    public string dropInc;   //드랍 확률 추가
    public string defIgnore; //방어력 무시
    public string defRate;   //방어율

    public string this[int index]{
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
                default: return "";
            }
        }
        set{
            switch(index){
                case 0: att = value; break;
                case 1: mhp = value; break;
                case 2: msp = value; break;
                case 3: rhp = value; break;
                case 4: sat = value; break;
                case 5: cat = value; break;
                case 6: def = value; break;
                case 7: rsp = value; break;
                case 8: aat = value; break;
                case 9: closeAtt = value; break;
                case 10: rangeAtt = value; break;
                case 11: moreAmmo = value; break;
                case 12: criticalRate = value; break;
                case 13: attInc = value; break;
                case 14: mhpInc = value; break;
                case 15: satInc = value; break;
                case 16: catInc = value; break;
                case 17: defInc = value; break;
                case 18: attSpeedInc = value; break;
                case 19: closeAttInc = value; break;
                case 20: rangeAttInc = value; break;
                case 21: moveSpeed = value; break;
                case 22: defAttInc = value; break;
                case 23: hpAttInc = value; break;
                case 24: goldInc = value; break;
                case 25: expInc = value; break;
                case 26: dropInc = value; break;
                case 27: defIgnore = value; break;
                case 28: defRate = value; break;
            }
        }
    }
    public int Count{
        get{
            return 27;
        }
    }
    
    public void SetCrypto(Stat stat){
        att = Calc.SHA256Base64(stat.att.ToString()); //공격력
        mhp = Calc.SHA256Base64(stat.mhp.ToString()); //HP
        msp = Calc.SHA256Base64(stat.msp.ToString()); //SP
        rhp = Calc.SHA256Base64(stat.rhp.ToString()); //HP 재생
        sat = Calc.SHA256Base64(stat.sat.ToString()); //스킬 공격력
        cat = Calc.SHA256Base64(stat.cat.ToString()); //치명타 추가 피해
        def = Calc.SHA256Base64(stat.def.ToString()); //피해 감소 (방어력)
        rsp = Calc.SHA256Base64(stat.rsp.ToString()); //SP 재생
        aat = Calc.SHA256Base64(stat.aat.ToString()); //피흡

        closeAtt = Calc.SHA256Base64(stat.closeAtt.ToString()); //근접공격력(기본공격)
        rangeAtt = Calc.SHA256Base64(stat.rangeAtt.ToString()); //원거리공격력(기본공격)
        moreAmmo = Calc.SHA256Base64(stat.moreAmmo.ToString()); //더 많은 탄약
        

        //비율 능력치
        criticalRate = Calc.SHA256Base64(stat.criticalRate.ToString()); //치명타 확률
        attInc = Calc.SHA256Base64(stat.attInc.ToString()); //공격력 증가
        mhpInc = Calc.SHA256Base64(stat.mhpInc.ToString()); //HP증가
        satInc = Calc.SHA256Base64(stat.satInc.ToString()); //스킬 공격력 증가
        catInc = Calc.SHA256Base64(stat.catInc.ToString()); //치명타 추가 피해 증가
        defInc = Calc.SHA256Base64(stat.defInc.ToString()); //피해감소 증가
        attSpeedInc = Calc.SHA256Base64(stat.attSpeedInc.ToString());  //공격 속도 증감분
        closeAttInc = Calc.SHA256Base64(stat.closeAttInc.ToString()); //근접공격력 증감분
        rangeAttInc = Calc.SHA256Base64(stat.rangeAttInc.ToString()); //원거리공격력 증감분
        moveSpeed = Calc.SHA256Base64(stat.moveSpeed.ToString());
        defAttInc = Calc.SHA256Base64(stat.defAttInc.ToString()); //방어력에 따른 공격력 증가
        hpAttInc = Calc.SHA256Base64(stat.hpAttInc.ToString());  //체력에 따른 공격력 증가

        //기타 능력치
        goldInc = Calc.SHA256Base64(stat.goldInc.ToString());   //골드 추가 획득
        expInc = Calc.SHA256Base64(stat.expInc.ToString());    //경험치 추가 획득
        dropInc = Calc.SHA256Base64(stat.dropInc.ToString());   //드랍 확률 추가
        
    }
    
}