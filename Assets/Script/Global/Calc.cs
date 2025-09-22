using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public static class Calc
{
    static SHA256 _sha256 = null;
    public static string SHA256Base64(string plainText)
	{
		if( _sha256 == null )
		{
			_sha256 = new SHA256Managed();
		}
		
		Byte[] hash = _sha256.ComputeHash( Encoding.UTF8.GetBytes( plainText ) );
		return Convert.ToBase64String( hash );
	}

    static string[] danwee = new string[6] {"","TT","HM","T","TQ","HQ"};
    static string[] danwee_ko = new string[6] {"","만","억","조","경","해"};
    static string[] danwee_ja = new string[6] {"","万","億","兆","京","垓"};
    static string[] danwee_en = new string[6] {"","TT","HM","T","TQ","HQ"};

    public static int QuickslotMax = 6;

    public static int mapMinX = -2000;
    public static int mapMaxX = 2000;
    public static int mapMinY = -200;
    public static int mapMaxY = 70;
    public static int _mapMinX = -2000;
    public static int _mapMaxX = 2000;
    public static int _mapMinY = -200;
    public static int _mapMaxY = 70;
    public static int mapSideSize = 100;

    //가격을 결정하는 계수
    public static int ratt = 10;
    public static int rmhp = 1;
    public static int rmsp = 1;
    public static int rrhp = 10;
    public static int rsat = 10;
    public static int rcat = 5;
    public static int rdef = 10;

    //증가하는 스텟의 양
    public static int _ratt = 10;
    public static int _rmhp = 100;
    public static int _rmsp = 100;
    public static int _rrhp = 5;
    public static int _rsat = 10;
    public static int _rcat = 20;
    public static int _rdef = 1;

    //레벨 계산하는 상수
    public static int datt = 10;
    public static int dmhp = 100;
    public static int dmsp = 100;
    public static int drhp = 5;
    public static int dsat = 10;
    public static int dcat = 20;
    public static int ddef = 1;

    public static long PriceAtt(Stat stat){return stat.att * Calc.ratt;}
    public static long PriceMhp(Stat stat){return stat.mhp * Calc.rmhp;}
    public static long PriceMsp(Stat stat){return stat.msp * Calc.rmsp;}
    public static long PriceRhp(Stat stat){return stat.rhp * Calc.rrhp;}
    public static long PriceSat(Stat stat){return stat.sat * Calc.rsat;}
    public static long PriceCat(Stat stat){return stat.cat * Calc.rcat;}
    public static long PriceDef(Stat stat){return stat.def * Calc.rdef;} 

    public static long PriceAtt(Stat stat,int mul){
        return ((stat.att * Calc.ratt) + ((stat.att + (Calc._ratt*(mul-1)))*Calc.ratt))*mul/2;
    }
    public static long PriceMhp(Stat stat,int mul){
        return ((stat.mhp * Calc.rmhp) + ((stat.mhp + (Calc._rmhp*(mul-1)))*Calc.rmhp))*mul/2;
    }
    public static long PriceMsp(Stat stat,int mul){
        return ((stat.msp * Calc.rmsp) + ((stat.msp + (Calc._rmsp*(mul-1)))*Calc.rmsp))*mul/2;
    }
    public static long PriceRhp(Stat stat,int mul){
        return ((stat.rhp * Calc.rrhp) + ((stat.rhp + (Calc._rrhp*(mul-1)))*Calc.rrhp))*mul/2;
    }
    public static long PriceSat(Stat stat,int mul){
        return ((stat.sat * Calc.rsat) + ((stat.sat + (Calc._rsat*(mul-1)))*Calc.rsat))*mul/2;
    }
    public static long PriceCat(Stat stat,int mul){
        return ((stat.cat * Calc.rcat) + ((stat.cat + (Calc._rcat*(mul-1)))*Calc.rcat))*mul/2;
    }
    public static long PriceDef(Stat stat,int mul){
        return ((stat.def * Calc.rdef) + ((stat.def + (Calc._rdef*(mul-1)))*Calc.rdef))*mul/2;
    }


    public static int _rStat(string type){
        switch(type){
            case "att": return Calc._ratt;
            case "mhp": return Calc._rmhp;
            case "msp": return Calc._rmsp;
            case "rhp": return Calc._rrhp;
            case "sat": return Calc._rsat;
            case "cat": return Calc._rcat;
            case "def": return Calc._rdef;
        }
        return 0;
    }
    public static int rStat(string type){
        switch(type){
            case "att": return Calc.ratt;
            case "mhp": return Calc.rmhp;
            case "msp": return Calc.rmsp;
            case "rhp": return Calc.rrhp;
            case "sat": return Calc.rsat;
            case "cat": return Calc.rcat;
            case "def": return Calc.rdef;
        }
        return 0;
    }

    public static long Statlevel(Stat stat, string type){
        switch(type){
            case "att": return (stat.att - Calc.datt)/Calc._ratt;
            case "mhp": return (stat.mhp - Calc.dmhp)/Calc._rmhp;
            case "msp": return (stat.msp - Calc.dmsp)/Calc._rmsp;
            case "rhp": return (stat.rhp - Calc.drhp)/Calc._rrhp;
            case "sat": return (stat.sat - Calc.dsat)/Calc._rsat;
            case "cat": return (stat.cat - Calc.dcat)/Calc._rcat;
            case "def": return (stat.def - Calc.ddef)/Calc._rdef;
        }
        return 1;
    }

    public static long exp(Stat stat){
        long xp = 0;
        xp += (stat.att - Calc.datt)/Calc._ratt;
        xp += (stat.mhp - Calc.dmhp)/Calc._rmhp;
        xp += (stat.rhp - Calc.drhp)/Calc._rrhp;
        xp += (stat.sat - Calc.dsat)/Calc._rsat;
        xp += (stat.cat - Calc.dcat)/Calc._rcat;
        xp += (stat.def - Calc.ddef)/Calc._rdef;

        /*
        xp += ((long)(stat.att*Calc.ratt)*(long)(stat.att/Calc._ratt)-(long)(stat.att*Calc.ratt))/2;
        xp += ((long)(stat.mhp*Calc.rmhp)*(long)(stat.mhp/Calc._rmhp)-(long)(stat.mhp*Calc.rmhp))/2;
        xp += ((long)(stat.rhp*Calc.rrhp)*(long)(stat.rhp/Calc._rrhp)-(long)(stat.rhp*Calc.rrhp))/2;
        xp += ((long)(stat.sat*Calc.rsat)*(long)(stat.sat/Calc._rsat)-(long)(stat.sat*Calc.rsat))/2;
        xp += ((long)(stat.cat*Calc.rcat)*(long)(stat.cat/Calc._rcat)-(long)(stat.cat*Calc.rcat))/2;
        xp += ((long)(stat.def*Calc.rdef)*(long)(stat.def/Calc._rdef)-(long)(stat.def*Calc.rdef))/2;*/

        return xp;
    }
    
    public static int MonsterGold(int level = 1){
        return UnityEngine.Random.Range(50,150);
    }
    public static long MonsterExp(int level=0,bool boss = false,bool inc = true){
        long exp = level * 10 + 100;
        if(boss) exp *= 20;
        if(inc) exp += Convert.ToInt64(exp * Global.player.rStat.expInc);
        return exp;
    }


    public static long CombatValue(Stat stat){
        long combat = 0;
        combat += Calc.ResultStat(stat,"att");
        combat += Calc.ResultStat(stat,"sat");
        combat += Calc.ResultStat(stat,"closeAtt");
        combat += Calc.ResultStat(stat,"rangeAtt");
        combat += Calc.ResultStat(stat,"mhp");
        combat += Calc.ResultStat(stat,"def");
        return combat;
    }


    public static long dmg(Stat stat) { return stat.att + Convert.ToInt64(stat.att * stat.attInc) + Convert.ToInt64((stat.def + Convert.ToInt64(stat.def * stat.defInc)) * stat.defAttInc) + Convert.ToInt64((stat.mhp + Convert.ToInt64(stat.mhp * stat.mhpInc)) * stat.hpAttInc); }
    public static long sdmg(Stat stat) { return stat.sat + Convert.ToInt64(stat.sat * stat.satInc); }
    public static long ResultStat(Stat stat, string name){
        long value = 0;
        switch(name){
            case "att":
                value = dmg(stat);
            break;
            case "sat":
                value = sdmg(stat);
            break;
            case "closeAtt":
                value = stat.closeAtt + Convert.ToInt64(stat.closeAtt * stat.closeAttInc);
            break;
            case "rangeAtt":
                value = stat.rangeAtt + Convert.ToInt64(stat.rangeAtt * stat.rangeAttInc);
            break;
            case "mhp":
                value = stat.mhp + Convert.ToInt64(stat.mhp * stat.mhpInc);
            break;
            case "msp":
                value = stat.msp;
            break;
            case "cat":
                value = stat.cat + Convert.ToInt64(stat.cat * stat.catInc);
            break;
            case "def":
                value = stat.def + Convert.ToInt64(stat.def * stat.defInc);
            break;
            case "defAtt":
                value = Convert.ToInt64((stat.def + Convert.ToInt64(stat.def * stat.defInc)) * stat.defAttInc);
            break;
            case "hpAtt":
                value = Convert.ToInt64((stat.mhp + Convert.ToInt64(stat.mhp * stat.mhpInc)) * stat.hpAttInc);
            break;
        }
        return value;
    }

//  //비율 능력치

//     //기타 능력치
    public static string StatToString(float value,string name){
        string v;
        switch(name){
            case "criticalRate":
            case "attInc":
            case "mhpInc":
            case "satInc":
            case "catInc":
            case "defInc":
            case "attSpeedInc":
            case "goldInc":
            case "expInc":
            case "dropInc":
            case "defAttInc":
            case "hpAttInc":
                v = (value*100).ToString("0.0")+"%";
            break;
            default:
                v = value.ToString("0.0");
            break;
        }
        return v;
    }

    public static Stat StatPairListToStat(List<StatPair> list){
        Stat stat = new Stat();
        foreach(StatPair pair in list){
            switch(pair.name){
                case "att": stat.att += Convert.ToInt64(pair.value);
                break;
                case "mhp": stat.mhp += Convert.ToInt64(pair.value);
                break;
                case "msp": stat.msp += Mathf.FloorToInt(pair.value);
                break;
                case "rhp": stat.rhp += Convert.ToInt64(pair.value);
                break;
                case "sat": stat.sat += Convert.ToInt64(pair.value);
                break;
                case "cat": stat.cat += Convert.ToInt64(pair.value);
                break;
                case "def": stat.def += Convert.ToInt64(pair.value);
                break;
                case "rsp": stat.rsp += Mathf.FloorToInt(pair.value);
                break;
                case "aat": stat.aat += Convert.ToInt64(pair.value);
                break;
                case "closeAtt": stat.closeAtt += Convert.ToInt64(pair.value);
                break;
                case "rangeAtt": stat.rangeAtt += Convert.ToInt64(pair.value);
                break;
                case "moreAmmo": stat.moreAmmo += Mathf.FloorToInt(pair.value);
                break;
                case "criticalRate": stat.criticalRate += pair.value;
                break;
                case "attInc": stat.attInc += pair.value;
                break;
                case "mhpInc": stat.mhpInc += pair.value;
                break;
                case "satInc": stat.satInc += pair.value;
                break;
                case "catInc": stat.catInc += pair.value;
                break;
                case "defInc": stat.defInc += pair.value;
                break;
                case "attSpeedInc": stat.attSpeedInc += pair.value;
                break;
                case "moveSpeed": stat.moveSpeed += pair.value;
                break;
                case "defAttInc": stat.defAttInc += pair.value;
                break;
                case "hpAttInc": stat.hpAttInc += pair.value;
                break;
                case "goldInc": stat.goldInc += pair.value;
                break;
                case "expInc": stat.expInc += pair.value;
                break;
                case "dropInc": stat.dropInc += pair.value;
                break;
                case "closeAttInc": stat.closeAttInc += pair.value;
                break;
                case "rangeAttInc": stat.rangeAttInc += pair.value;
                break;
            }
        }
        return stat;
    }
    public static void SetLocale(){
        ILocalesProvider availableLocales = LocalizationSettings.AvailableLocales;
        if(LocalizationSettings.SelectedLocale == availableLocales.GetLocale( "ko" )) {
            danwee = danwee_ko;
        }
        else if(LocalizationSettings.SelectedLocale == availableLocales.GetLocale( "ja" )) {
            danwee = danwee_ja;
        }
        else{
            danwee = danwee_en;
        }
 
    }
    public static string NumberStr(long num){
        string str = "";
        int i = 0;
        for(i=0;i<danwee.Length;i++){
            if(num<Mathf.Pow(10000,i))
                break;
        }
        i--;
        if(i<=0) str = num.ToString();
        else{
            str = (num/(int)Mathf.Pow(10000,i))+danwee[i];
            long second = ((num%(int)Mathf.Pow(10000,i))/(int)Mathf.Pow(10000,i-1));
            if(second!=0) str += second+danwee[i-1];
        }
        return str;
    }

    public static Color GradeColor(int grade){
        return GradeColor(grade,false);
    }
    public static Color GradeColor(int grade,bool back){
        if(back){
            switch(grade)
            {
                case 1:
                    return new Color(0.5f,0.5f,0.5f,0.5f);
                case 2:
                    return new Color(0.88f,0.88f,0f,0.5f);
                case 3:
                    return new Color(0.015f,0.22f,0f,0.5f);
                case 4:
                    return new Color(0f,0.44f,0.44f,0.5f);  
                case 5:
                    return new Color(0f,0.07f,0.44f,0.5f);  
                case 6:
                    return new Color(0.45f,0f,0.5f,0.5f);  
                case 7:
                    return new Color(0.5f,0f,0.05f,0.5f);  
                default:
                    return new Color(0.5f,0.5f,0.5f,0.5f);
            }
        }
        else{
            switch(grade)
            {
                case 1:
                    return new Color(1f,1f,1f,1f);
                case 2:
                    return new Color(0.88f,0.88f,0f,1f);
                case 3:
                    return new Color(0.06f,0.88f,0f,1f);
                case 4:
                    return new Color(0f,0.85f,0.85f,1f);  
                case 5:
                    return new Color(0f,0.15f,0.88f,1f);  
                case 6:
                    return new Color(0.9f,0f,1f,1f);
                case 7:
                    return new Color(1f,0f,0.1f,1f);  
                default:
                    return new Color(1f,1f,1f,1f);
            }
        }
    }
    public static int[,] DropItemRate(){
        return DropItemRate(1);
    }
    public static int[,] DropItemRate(int level){
        int[,] rate = new int[8,5];
        rate[0,0] = 0;
        rate[7,0] = 0;

        switch(level){
            case 1:
                rate[1,0] = 80;
                rate[2,0] = 20;
                rate[3,0] = 0;
                rate[4,0] = 0;
                rate[5,0] = 0;
                rate[6,0] = 0;
            break;
            case 2:
                rate[1,0] = 0;
                rate[2,0] = 0;
                rate[3,0] = 100;
                rate[4,0] = 0;
                rate[5,0] = 0;
                rate[6,0] = 0;
            break;
            case 3:
                rate[1,0] = 0;
                rate[2,0] = 0;
                rate[3,0] = 0;
                rate[4,0] = 100;
                rate[5,0] = 0;
                rate[6,0] = 0;
            break;
            case 4:
                rate[1,0] = 0;
                rate[2,0] = 0;
                rate[3,0] = 0;
                rate[4,0] = 0;
                rate[5,0] = 100;
                rate[6,0] = 0;
            break;
            case 5:
                rate[1,0] = 0;
                rate[2,0] = 0;
                rate[3,0] = 0;
                rate[4,0] = 0;
                rate[5,0] = 0;
                rate[6,0] = 100;
            break;
        }


        rate[1,1] = 40;
        rate[1,2] = 30;
        rate[1,3] = 20;
        rate[1,4] = 10;

        rate[2,1] = 40;
        rate[2,2] = 30;
        rate[2,3] = 20;
        rate[2,4] = 10;
        
        rate[3,1] = 100;
        rate[3,2] = 0;
        rate[3,3] = 0;
        rate[3,4] = 0;
        
        rate[4,1] = 100;
        rate[4,2] = 0;
        rate[4,3] = 0;
        rate[4,4] = 0;
        
        rate[5,1] = 100;
        rate[5,2] = 0;
        rate[5,3] = 0;
        rate[5,4] = 0;
        
        rate[6,1] = 100;
        rate[6,2] = 0;
        rate[6,3] = 0;
        rate[6,4] = 0;

        return rate;
    }
    public static int[,] SummonItemRate(){
        return SummonItemRate(1);
    }
    public static int[,] SummonItemRate(int level){
        int[,] rate = new int[8,5];
        rate[0,0] = 0;
        switch(level){
            case 1:
                rate[1,0] = 455;
                rate[2,0] = 340;
                rate[3,0] = 205;
                rate[4,0] = 0;
                rate[5,0] = 0;
                rate[6,0] = 0;

                rate[1,1] = 40;
                rate[1,2] = 30;
                rate[1,3] = 20;
                rate[1,4] = 10;

                rate[2,1] = 40;
                rate[2,2] = 30;
                rate[2,3] = 20;
                rate[2,4] = 10;
                
                rate[3,1] = 40;
                rate[3,2] = 30;
                rate[3,3] = 20;
                rate[3,4] = 10;
                
                rate[4,1] = 40;
                rate[4,2] = 30;
                rate[4,3] = 20;
                rate[4,4] = 10;
                
                rate[5,1] = 40;
                rate[5,2] = 30;
                rate[5,3] = 20;
                rate[5,4] = 10;
                
                rate[6,1] = 40;
                rate[6,2] = 30;
                rate[6,3] = 20;
                rate[6,4] = 10;
            break;
            case 2:
                rate[1,0] = 400;
                rate[2,0] = 340;
                rate[3,0] = 205;
                rate[4,0] = 55;
                rate[5,0] = 0;
                rate[6,0] = 0;

                rate[1,1] = 40;
                rate[1,2] = 30;
                rate[1,3] = 20;
                rate[1,4] = 10;

                rate[2,1] = 40;
                rate[2,2] = 30;
                rate[2,3] = 20;
                rate[2,4] = 10;
                
                rate[3,1] = 40;
                rate[3,2] = 30;
                rate[3,3] = 20;
                rate[3,4] = 10;
                
                rate[4,1] = 40;
                rate[4,2] = 30;
                rate[4,3] = 20;
                rate[4,4] = 10;
                
                rate[5,1] = 40;
                rate[5,2] = 30;
                rate[5,3] = 20;
                rate[5,4] = 10;
                
                rate[6,1] = 40;
                rate[6,2] = 30;
                rate[6,3] = 20;
                rate[6,4] = 10;
            break;
            case 3:
                rate[1,0] = 400;
                rate[2,0] = 320;
                rate[3,0] = 205;
                rate[4,0] = 55;
                rate[5,0] = 20;
                rate[6,0] = 0;

                rate[1,1] = 40;
                rate[1,2] = 30;
                rate[1,3] = 20;
                rate[1,4] = 10;

                rate[2,1] = 40;
                rate[2,2] = 30;
                rate[2,3] = 20;
                rate[2,4] = 10;
                
                rate[3,1] = 40;
                rate[3,2] = 30;
                rate[3,3] = 20;
                rate[3,4] = 10;
                
                rate[4,1] = 40;
                rate[4,2] = 30;
                rate[4,3] = 20;
                rate[4,4] = 10;
                
                rate[5,1] = 40;
                rate[5,2] = 30;
                rate[5,3] = 20;
                rate[5,4] = 10;
                
                rate[6,1] = 40;
                rate[6,2] = 30;
                rate[6,3] = 20;
                rate[6,4] = 10;
            break;
            case 4:
                rate[1,0] = 400;
                rate[2,0] = 300;
                rate[3,0] = 205;
                rate[4,0] = 55;
                rate[5,0] = 40;
                rate[6,0] = 0;

                rate[1,1] = 40;
                rate[1,2] = 30;
                rate[1,3] = 20;
                rate[1,4] = 10;

                rate[2,1] = 40;
                rate[2,2] = 30;
                rate[2,3] = 20;
                rate[2,4] = 10;
                
                rate[3,1] = 40;
                rate[3,2] = 30;
                rate[3,3] = 20;
                rate[3,4] = 10;
                
                rate[4,1] = 40;
                rate[4,2] = 30;
                rate[4,3] = 20;
                rate[4,4] = 10;
                
                rate[5,1] = 40;
                rate[5,2] = 30;
                rate[5,3] = 20;
                rate[5,4] = 10;
                
                rate[6,1] = 40;
                rate[6,2] = 30;
                rate[6,3] = 20;
                rate[6,4] = 10;
            break;
            case 5:
                rate[1,0] = 400;
                rate[2,0] = 300;
                rate[3,0] = 200;
                rate[4,0] = 55;
                rate[5,0] = 40;
                rate[6,0] = 5;

                rate[1,1] = 40;
                rate[1,2] = 30;
                rate[1,3] = 20;
                rate[1,4] = 10;

                rate[2,1] = 40;
                rate[2,2] = 30;
                rate[2,3] = 20;
                rate[2,4] = 10;
                
                rate[3,1] = 40;
                rate[3,2] = 30;
                rate[3,3] = 20;
                rate[3,4] = 10;
                
                rate[4,1] = 40;
                rate[4,2] = 30;
                rate[4,3] = 20;
                rate[4,4] = 10;
                
                rate[5,1] = 40;
                rate[5,2] = 30;
                rate[5,3] = 20;
                rate[5,4] = 10;
                
                rate[6,1] = 40;
                rate[6,2] = 30;
                rate[6,3] = 20;
                rate[6,4] = 10;
            break;
        }
        rate[7,0] = 0;

        return rate;
    }
    public static bool isCritical(Stat stat){
        float rate = UnityEngine.Random.Range(0f,1f);
        if(stat.criticalRate>rate) return true;
        else return false;
    }

    public static Equip GetVEquip(Equip equip, Equip skin){
        Equip vEquip = new Equip();
        for(int i=0;i<vEquip.Count;i++){
            vEquip[i] = skin[i]!=-1?skin[i]:equip[i];
        }
        vEquip.gender = equip.gender;
        return vEquip;
    }
    public static Stuff SummonActive(List<int> picklist = null){
        
        Stuff stuff = new Stuff();
        stuff.type = "active";
        stuff.count = 1;
        stuff.value = 0;


        List<DB_Active> entities = new List<DB_Active>();

        int rateMax = 0;
        
        DB_Active.ForEachEntity(
            entity => 
            {
                rateMax += entity.rate;
                if(picklist!=null){
                    if(picklist.Contains(entity.no)){
                        rateMax += entity.rate;
                        entities.Add(entity);
                    }
                }
                entities.Add(entity);
            }
        );

        int r = UnityEngine.Random.Range(0,rateMax);
        int rate = 0;

        for(int i=0;i<entities.Count;i++){
            rate += entities[i].rate;
            if(r < rate){
                stuff.value = entities[i].no;
                break;
            }
        }
        

        return stuff;
    }
    public static int GetDays(int daily){
        if(daily<10000) return 0;
        DateTime date1 = new DateTime(daily/10000,daily/100%100,daily%100,0,0,0);
        DateTime date2 = new DateTime(1970,1,1,0,0,0);
        return (int) date1.Subtract(date2).TotalDays;
    }
    public static int GetUpgradeExp(int level){
        level -= 1;
        return 5*level*level + 5*level;
    }
    public static int GetUpgradeLevel(int exp){
        float level = (Mathf.Sqrt(25+20*exp)-5)/10;
        return Mathf.FloorToInt(level)+1;
    }
    public static int GetSummonLevel(int exp){
        if(exp<500) return 1;
        else if(exp<2000) return 2;
        else if(exp<10000) return 3;
        else if(exp<60000) return 4;
        else return 5;
    }
    public static int GetSummonExp(int level){
        if(level==1) return 0;
        else if(level==2) return 500;
        else if(level==3) return 2000;
        else if(level==4) return 10000;
        else if(level==5) return 60000;
        else return -1;
    }
    public static List<Stuff> SummonActiveList(int count,List<int> picklist = null){
        List<Stuff> list = new List<Stuff>();
        int i=0;
        if(Global.data.wealth.skill_summon_exp==0){
            Stuff stuff = new Stuff();
            stuff.type = "active";
            stuff.count = 1;
            stuff.value = 12;
            
            list.Add(stuff);
            i++;

            stuff = new Stuff();
            stuff.type = "active";
            stuff.count = 1;
            stuff.value = 37;
            
            list.Add(stuff);
            i++;
        }
        for(;i<count;i++){
            list.Add(SummonActive(picklist));
        }
        return list;
    }
    public static List<Stuff> DropItems(int count=1,int level=1){
        List<Stuff> list = new List<Stuff>();
        

        for(int i=0;i<count;i++){
            list.Add(DropItem(level));
        }

        return StuffListCompression(list);
    }
    public static Stuff DropItem(int level=1){
        string[] types = {"weapon","hat","top","bottom","shoes"};
        string type = types[UnityEngine.Random.Range(0,types.Length)];
        return SummonItem(level,type,true);
    }
    public static Stuff SummonItem(){
        string[] types = {"weapon","hat","top","bottom","shoes"};
        string type = types[UnityEngine.Random.Range(0,types.Length)];
        return SummonItem(1,type);
    }
    public static Stuff SummonItem(int level,string type,bool isDrop=false){
        int[,] rate = new int[8,5];

        if(isDrop) rate = DropItemRate(level);
        else rate = SummonItemRate(level);

        Stuff stuff = new Stuff();
        stuff.type = "item";
        stuff.count = 1;


        int itemGrade = 0;
        int itemLevel = 0;

        int gradeRate = 0;
        for(int i=1;i<rate.GetLength(0);i++){
            gradeRate += rate[i,0];
        }

        int r = UnityEngine.Random.Range(0,gradeRate);
        for(int i=1;i<rate.GetLength(0);i++){
            if(r<rate[i,0]){
                itemGrade=i;
                break;
            }
            r -= rate[i,0];
        }

        int levelRate = 0;
        for(int i=1;i<rate.GetLength(1);i++){
            levelRate += rate[itemGrade,i];
        }

        r = UnityEngine.Random.Range(0,levelRate);
        for(int i=1;i<rate.GetLength(1);i++){
            if(r<rate[itemGrade,i]){
                itemLevel=i;
                break;
            }
            r -= rate[itemGrade,i];
        }

                
        var entitiesType = DB_Item.GetEntitiesByKeyType(type);
        List<DB_Item> entities = new List<DB_Item>();
        foreach(var entity in entitiesType){
            if(entity.grade == itemGrade && entity.level == itemLevel)
                entities.Add(entity);
        }
        
        r = UnityEngine.Random.Range(0,entities.Count);
        stuff.value = entities[r].no;


        return stuff;
    }
    public static List<Stuff> StuffListCompression(List<Stuff> list){
        List <Stuff> newList = new List<Stuff>();
        foreach(Stuff stuff in list){
            bool isExist = false;
            foreach(Stuff newStuff in newList){
                if(stuff.type == newStuff.type && stuff.value == newStuff.value){
                    newStuff.count += stuff.count;
                    isExist = true;
                    break;
                }
            }
            if(!isExist){
                newList.Add(stuff);
            }
        }
        return newList;
    }
    public static List<Stuff> SummonItemList(int level, string type, int count){
        List<Stuff> list = new List<Stuff>();
        for(int i=0;i<count;i++){
            list.Add(SummonItem(level,type));
        }
        return StuffListCompression(list);
    }
    public static string ArrayToString(List<string> list){
        string str = "[";
        for(var i = 0; i < list.Count;i++){
            str += list[i];
            if(list.Count-1 != i ){
                str += ",";
            }
        }
        str += "]";

        return str;
    }
    public static List<string> StringToArray(string str){
        string[] delimiterChars = {"},{", "[", "]"};
        string[] list = str.Split(delimiterChars, System.StringSplitOptions.RemoveEmptyEntries);
        List<string> arr = new List<string>();

        int i=0;
    
        foreach(string col in list){
            string tmp = col;
            if(i != 0) tmp = "{"+tmp;
            if(i != list.Length-1) tmp = tmp+"}";
            arr.Add(tmp);
            i++;
        }
        return arr;
    }

    
    public static Stat SumStat(Stat s1,Stat s2){
        Stat s = new Stat();
        for(int i=0;i<s.Count;i++){
            s[i] = s1[i] + s2[i];
        }
        return s;
    } 
    //     // var sType = s1.GetType();
    //     // var fields = sType.GetFields();
    //     // Stat s = new Stat();
    //     // foreach(var member in fields) {  //능력치 더하기
    //     //     //ebug.Log(member.GetValue(s1).GetType());
    //     //     if(member.GetValue(s1) is Int32){
    //     //         member.SetValue(s,System.Convert.ToInt32(member.GetValue(s1))+System.Convert.ToInt32(member.GetValue(s2)));
    //     //     }
    //     //     else if(member.GetValue(s1) is Single){
    //     //         member.SetValue(s,System.Convert.ToSingle(member.GetValue(s1))+System.Convert.ToSingle(member.GetValue(s2)));
    //     //     }
    //     // }

        
    public static Stat MulStat(Stat s1,float multiplier){
        Stat s = new Stat();
        for(int i=0;i<s.Count;i++){
            s[i] = s1[i] * multiplier;
        }
        return s;
    }
    //         //ebug.Log(member.GetValue(s1).GetType());

    public static Stat MinStat(Stat s1,Stat s2){
        
        Stat s = new Stat();
        for(int i=0;i<s.Count;i++){
            if(s1[i] != s2[i] && s2[i]==0)
                s[i] = s1[i];
            else if((s2[i]<0 && (s1[i]<s2[i]))||(s2[i]>0 && (s1[i]>s2[i])))
                s[i] = s2[i];
            else
                s[i] = s1[i];
        }
        return s;
    }
    //         //ebug.Log(member.GetValue(s1).GetType());

    //             else

    //             else
    //             else

    public static Stat SubStat(Stat s1,Stat s2){
        
        for(int i=0;i<s1.Count;i++){
            s1[i] = s1[i] - s2[i];
        }
        return s1;
    }
        

    public static Deal MulDeal(Deal s1,float multiplier){
        Deal s = new Deal();
        for(int i=0;i<s.Count;i++){
            s[i] = s1[i] * multiplier;
        }
        return s;
    }

    public static Deal MinDeal(Deal s1,Deal s2){
        Deal s = new Deal();
        for(int i=0;i<s.Count;i++){
            if(s1[i] != s2[i] && s2[i]==0)
                s[i] = s1[i];
            else if((s2[i]<0 && (s1[i]<s2[i]))||(s2[i]>0 && (s1[i]>s2[i])))
                s[i] = s2[i];
            else
                s[i] = s1[i];
        }
        return s;
    }
    //         //ebug.Log(member.GetValue(s1).GetType());

    //             else

    //             else
    //             else


    public static Deal SumDeal(Deal s1,Deal s2){
        Deal s = new Deal();
        for(int i=0;i<s.Count;i++){
            s[i] = s1[i] + s2[i];
        }
        return s;
    }
    public static Deal SubDeal(Deal s1,Deal s2){
        Deal s = new Deal();
        for(int i=0;i<s.Count;i++){
            s[i] = s1[i] - s2[i];
        }
        return s;
    }

    public static Stat Mul(Stat s1, float multiplier){
        Stat stat = new Stat();
        for(int i=0;i<stat.Count;i++){
            stat[i] = s1[i] * multiplier;
        }
        return stat;
    }
        
    //         //ebug.Log(member.GetValue(s1).GetType());

    
    public static Wealth Sum(Wealth s1,Wealth s2){
        Wealth s = s1;
        for(int i=0;i<s.Count;i++){
            s[i] += s2[i];
        }
        return s;
    }


    public static ActiveSpec Mul(ActiveSpec s1,float multiplier){
        ActiveSpec spec = ScriptableObject.CreateInstance<ActiveSpec> ();//new ActiveSpec();
        spec.usingTime = s1.usingTime * multiplier;
        spec.coolTime = s1.coolTime * multiplier;
        spec.coolTimeRange = s1.coolTimeRange * multiplier;
        spec.attDamage = Convert.ToInt64(s1.attDamage * multiplier);
        spec.attRate = s1.attRate * multiplier;
        spec.satDamage = Convert.ToInt64(s1.satDamage * multiplier);
        spec.satRate = s1.satRate * multiplier;
        spec.count = Mathf.FloorToInt(s1.count * multiplier);
        spec.rate = s1.rate * multiplier;
        spec.sp = Mathf.FloorToInt(s1.sp * multiplier);
        spec.minRange = s1.minRange * multiplier;
        spec.maxRange = s1.maxRange * multiplier;
        if(s1.condition != null){
            spec.condition = new ConditionData[s1.condition.Length];
            for(int x=0;x<s1.condition.Length;x++){
                spec.condition[x] = new ConditionData();
                spec.condition[x].no = s1.condition[x].no;
                spec.condition[x].level = s1.condition[x].level * multiplier;
                spec.condition[x].lifeTime = s1.condition[x].lifeTime * multiplier;
            }
        }
        return spec;
    }
    public static ActiveSpec Sum(ActiveSpec s1,ActiveSpec s2){
        ActiveSpec spec = ScriptableObject.CreateInstance<ActiveSpec> ();//new ActiveSpec();
        spec.usingTime = s1.usingTime + s2.usingTime;
        spec.coolTime = s1.coolTime + s2.coolTime;
        spec.coolTimeRange = s1.coolTimeRange + s2.coolTimeRange;
        spec.attDamage = s1.attDamage + s2.attDamage;
        spec.attRate = s1.attRate + s2.attRate;
        spec.satDamage = s1.satDamage + s2.satDamage;
        spec.satRate = s1.satRate + s2.satRate;
        spec.count = s1.count + s2.count;
        spec.rate = s1.rate + s2.rate;
        spec.sp = s1.sp + s2.sp;
        spec.minRange = s1.minRange + s2.minRange;
        spec.maxRange = s1.maxRange + s2.maxRange;
        if(s1.condition != null && s2.condition != null){
            spec.condition = new ConditionData[s1.condition.Length];
            for(int x=0;x<s1.condition.Length;x++){
                if(x<s2.condition.Length)
                {
                    spec.condition[x] = new ConditionData();
                    spec.condition[x].no = s1.condition[x].no;
                    spec.condition[x].level = s1.condition[x].level + s2.condition[x].level;
                    spec.condition[x].lifeTime = s1.condition[x].lifeTime + s2.condition[x].lifeTime;
                }
            }
        }
        return spec;
    }
    public static int Min(int a,int b){
        if(a!=b && b==0) return a;
        else if((b<0 && (a<b))||(b>0 && (a>b))) return b;
        else return a;
    }
    public static float Min(float a,float b){
        if(a!=b && b==0) return a;
        else if((b<0 && (a<b))||(b>0 && (a>b))) return b;
        else return a;
    }
    public static long Min(long a,long b){
        if(a!=b && b==0) return a;
        else if((b<0 && (a<b))||(b>0 && (a>b))) return b;
        else return a;
    }

    public static ActiveSpec Min(ActiveSpec s1,ActiveSpec s2){
        ActiveSpec spec = ScriptableObject.CreateInstance<ActiveSpec> ();//new ActiveSpec();
        spec.usingTime = Min(s1.usingTime,s2.usingTime);
        spec.coolTime = Min(s1.coolTime,s2.coolTime);
        spec.coolTimeRange = Min(s1.coolTimeRange,s2.coolTimeRange);
        spec.attDamage = Min(s1.attDamage,s2.attDamage);
        spec.attRate = Min(s1.attRate,s2.attRate);
        spec.satDamage = Min(s1.satDamage,s2.satDamage);
        spec.satRate = Min(s1.satRate,s2.satRate);
        spec.count = Min(s1.count, s2.count);
        spec.rate = Min(s1.rate, s2.rate);
        spec.sp = Min(s1.sp, s2.sp);
        spec.minRange = Min(s1.minRange, s2.minRange);
        spec.maxRange = Min(s1.maxRange, s2.maxRange);
        if(s1.condition != null){
            spec.condition = new ConditionData[s1.condition.Length];
            for(int x=0;x<s1.condition.Length;x++){
                spec.condition[x] = new ConditionData();
                spec.condition[x].no = s1.condition[x].no;
                spec.condition[x].level = s1.condition[x].level;
                spec.condition[x].lifeTime = s1.condition[x].lifeTime;

                if(s2.condition != null){
                    if(x<s2.condition.Length){
                        spec.condition[x].level = Min(s1.condition[x].level,s2.condition[x].level);
                        spec.condition[x].lifeTime = Min(s1.condition[x].lifeTime,s2.condition[x].lifeTime);
                    }
                }
                
            }
        }
        return spec;
    }
    public static Weapon ConvertInfo(WeaponInfo info){
        Weapon weapon = new Weapon();
        weapon.attackType = info.attackType;
        weapon.range = info.range;
        weapon.attackTerm = info.attackTerm;
        weapon.cooltime = info.cooltime;
        weapon.rapid = info.rapid;
        weapon.count = info.count;
        weapon.projectile = info.projectile;
        return weapon;
    }
    public static void Log(string text){
    }
    public static Stat ConvertInfo(StatInfo info){
        Stat stat = new Stat();
        stat.att = info.att;
        stat.mhp = info.mhp;
        stat.msp = info.msp;
        stat.rhp = info.rhp;
        stat.sat = info.sat;
        stat.cat = info.cat;
        stat.def = info.def;
        stat.rsp = info.rsp;
        stat.aat = info.aat;
        
        stat.closeAtt = info.closeAtt;
        stat.rangeAtt = info.rangeAtt;
        stat.moreAmmo = info.moreAmmo;

        stat.criticalRate = info.criticalRate;
        stat.attInc = info.attInc;
        stat.mhpInc = info.mhpInc;
        stat.satInc = info.satInc;
        stat.catInc = info.catInc;
        stat.defInc = info.defInc;
        stat.closeAttInc = info.closeAttInc;
        stat.rangeAttInc = info.rangeAttInc;
        stat.attSpeedInc = info.attSpeedInc;
        stat.moveSpeed = info.moveSpeed;
        stat.defAttInc = info.defAttInc;
        stat.hpAttInc = info.hpAttInc;

        stat.goldInc = info.goldInc;
        stat.expInc = info.expInc;
        stat.dropInc = info.dropInc;
        stat.defIgnore = info.defIgnore;
        stat.defRate = info.defRate;
        
        return stat;
    }

    public static void AddCondition(GameObject target,ConditionData condition){
        AddCondition(target,condition,null);
    }
    public static void AddCondition(GameObject target,ConditionData condition, GameObject maker){
        var c = GameObject.Instantiate(DB_Condition.Entity(condition.no).prefab, Vector3.zero, Quaternion.identity);

        c.transform.parent = target.transform;
        c.transform.localScale = new Vector3(1, 1, 1);
        c.transform.localPosition = new Vector3(0,0,-1);

        Condition con = c.GetComponent<Condition>();

        con.level = Mathf.FloorToInt(condition.level);
        con.lifeTime = condition.lifeTime;
        if(maker != null) con.Maker = maker;
    }

    public static int GetCanvasOrder(GameObject obj){

        do{
            Canvas canvas = obj.GetComponent<Canvas>();
            if(canvas != null){
                return canvas.sortingOrder;
            }
            if(obj.transform.parent == null) obj = null;
            else obj = obj.transform.parent.gameObject;
        }while(obj != null);

        return 0;
    }
}