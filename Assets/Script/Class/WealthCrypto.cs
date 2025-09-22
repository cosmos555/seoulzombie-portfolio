using UnityEngine;

[System.Serializable]
public class WealthCrypto
{
    public string gold; //1
    public string dia; //2
    public string exp; //3
    public string part_weapon; //4
    public string part_cloth; //5
    public string mileage; //6
    public string ticket_search; //7
    public string ticket_defence; //8
    public string ticket_mine; //9
    public string ticket_raid; //10
    public string dice;    //11
    public string item_summon_token;   //12
    public string skill_summon_token;  //13
    public string adoff;   //광고 제거권 14
    public string dropBox1;    //드랍박스1 15
    public string dropBox2;    //드랍박스2 16
    public string dropBox3;    //드랍박스3 17
    public string dropBox4;    //드랍박스4 18
    public string free_ticket_search;
    public string free_ticket_defence;
    public string free_ticket_mine;
    public string free_ticket_raid;
    public string weapon_summon_exp;
    public string hat_summon_exp;
    public string top_summon_exp;
    public string bottom_summon_exp;
    public string shoes_summon_exp;
    public string skill_summon_exp;
    public string all_upgrade;
    public string weapon_upgrade;
    public string hat_upgrade;
    public string top_upgrade;
    public string bottom_upgrade;
    public string shoes_upgrade;
    public string active_upgrade;
    public string cNick;   //닉네임 변경권
    public string adBuffRemain1;
    public string adBuffRemain2;
    public string adBuffRemain3;
    public string adBuffRemain4;
    public string adBuffExp1;
    public string adBuffExp2;
    public string adBuffExp3;
    public string adBuffExp4;
    public string p0;
    public string p1;
    public string p2;
    public string p3;
    public string p4;
    public string p5;
    public string p6;
    public string p7;
    public string p8;
    public string p9;
    public string p10;
    public string p11;
    public string p12;
    public string p13;
    public string p14;
    public string e1;
    public string e2;
    public string e3;

    public string adBuffLevel1;
    public string adBuffLevel2;
    public string adBuffLevel3;
    public string adBuffLevel4;
    public string daily;
    public string tutorial;
    public string tCnt;
    public string search_level;
    public string defence_wave;
    public string mine_gold;
    public string raid_score;
    public string sp;
    public string kcMin;   //분당킬카운트
    public string progress;    //최대 스테이지
    public string lastConn;    //마지막 게임시간
    public string totalOff;    //총 오프라인 시간
    public string pickup;  //픽업 이벤트
    public string raid_highscore;   //레이드 하이 스코어
    
    public string relic;//유물
    public string ver;  //버전

    public string ticket_pvp;
    public string free_ticket_pvp;
    public string pvp_score;
    public string cGen;

    public string this[int index]{
        get{
            switch(index){
                case 0: return gold;
                case 1: return dia;
                case 2: return exp;
                case 3: return part_weapon;
                case 4: return part_cloth;
                case 5: return mileage;
                case 6: return ticket_search;
                case 7: return ticket_defence;
                case 8: return ticket_mine;
                case 9: return ticket_raid;
                case 10: return dice;
                case 11: return item_summon_token;
                case 12: return skill_summon_token;
                case 13: return adoff;
                case 14: return dropBox1;
                case 15: return dropBox2;
                case 16: return dropBox3;
                case 17: return dropBox4;
                case 18: return free_ticket_search;
                case 19: return free_ticket_defence;
                case 20: return free_ticket_mine;
                case 21: return free_ticket_raid;
                case 22: return weapon_summon_exp;
                case 23: return hat_summon_exp;
                case 24: return top_summon_exp;
                case 25: return bottom_summon_exp;
                case 26: return shoes_summon_exp;
                case 27: return skill_summon_exp;
                case 28: return all_upgrade;
                case 29: return weapon_upgrade;
                case 30: return hat_upgrade;
                case 31: return top_upgrade;
                case 32: return bottom_upgrade;
                case 33: return shoes_upgrade;
                case 34: return active_upgrade;
                case 35: return cNick;
                case 36: return adBuffRemain1;
                case 37: return adBuffRemain2;
                case 38: return adBuffRemain3;
                case 39: return adBuffRemain4;
                case 40: return adBuffExp1;
                case 41: return adBuffExp2;
                case 42: return adBuffExp3;
                case 43: return adBuffExp4;
                case 44: return p0;
                case 45: return p1;
                case 46: return p2;
                case 47: return p3;
                case 48: return p4;
                case 49: return p5;
                case 50: return p6;
                case 51: return p7;
                case 52: return p8;
                case 53: return p9;
                case 54: return p10;
                case 55: return p11;
                case 56: return p12;
                case 57: return p13;
                case 58: return p14;
                case 59: return e1;
                case 60: return e2;
                case 61: return e3;
                case 62: return adBuffLevel1;
                case 63: return adBuffLevel2;
                case 64: return adBuffLevel3;
                case 65: return adBuffLevel4;
                case 66: return daily;
                case 67: return tutorial;
                case 68: return tCnt;
                case 69: return search_level;
                case 70: return defence_wave;
                case 71: return mine_gold;
                case 72: return raid_score;
                case 73: return sp;
                case 74: return kcMin;
                case 75: return progress;
                case 76: return lastConn;
                case 77: return totalOff;
                case 78: return pickup;
                case 79: return raid_highscore;
                case 80: return relic;
                case 81: return ver;
                case 82: return ticket_pvp;
                case 83: return free_ticket_pvp;
                case 84: return pvp_score;
                case 85: return cGen;
                default: return "";
            }
        }
        set{
            switch(index){
                case 0: gold = value; break;
                case 1: dia = value; break;
                case 2: exp = value; break;
                case 3: part_weapon = value; break;
                case 4: part_cloth = value; break;
                case 5: mileage = value; break;
                case 6: ticket_search = value; break;
                case 7: ticket_defence = value; break;
                case 8: ticket_mine = value; break;
                case 9: ticket_raid = value; break;
                case 10: dice = value; break;
                case 11: item_summon_token = value; break;
                case 12: skill_summon_token = value; break;
                case 13: adoff = value; break;
                case 14: dropBox1 = value; break;
                case 15: dropBox2 = value; break;
                case 16: dropBox3 = value; break;
                case 17: dropBox4 = value; break;
                case 18: free_ticket_search = value; break;
                case 19: free_ticket_defence = value; break;
                case 20: free_ticket_mine = value; break;
                case 21: free_ticket_raid = value; break;
                case 22: weapon_summon_exp = value; break;
                case 23: hat_summon_exp = value; break;
                case 24: top_summon_exp = value; break;
                case 25: bottom_summon_exp = value; break;
                case 26: shoes_summon_exp = value; break;
                case 27: skill_summon_exp = value; break;
                case 28: all_upgrade = value; break;
                case 29: weapon_upgrade = value; break;
                case 30: hat_upgrade = value; break;
                case 31: top_upgrade = value; break;
                case 32: bottom_upgrade = value; break;
                case 33: shoes_upgrade = value; break;
                case 34: active_upgrade = value; break;
                case 35: cNick = value; break;
                case 36: adBuffRemain1 = value; break;
                case 37: adBuffRemain2 = value; break;
                case 38: adBuffRemain3 = value; break;
                case 39: adBuffRemain4 = value; break;
                case 40: adBuffExp1 = value; break;
                case 41: adBuffExp2 = value; break;
                case 42: adBuffExp3 = value; break;
                case 43: adBuffExp4 = value; break;
                case 44: p0 = value; break;
                case 45: p1 = value; break;
                case 46: p2 = value; break;
                case 47: p3 = value; break;
                case 48: p4 = value; break;
                case 49: p5 = value; break;
                case 50: p6 = value; break;
                case 51: p7 = value; break;
                case 52: p8 = value; break;
                case 53: p9 = value; break;
                case 54: p10 = value; break;
                case 55: p11 = value; break;
                case 56: p12 = value; break;
                case 57: p13 = value; break;
                case 58: p14 = value; break;
                case 59: e1 = value; break;
                case 60: e2 = value; break;
                case 61: e3 = value; break;
                case 62: adBuffLevel1 = value; break;
                case 63: adBuffLevel2 = value; break;
                case 64: adBuffLevel3 = value; break;
                case 65: adBuffLevel4 = value; break;
                case 66: daily = value; break;
                case 67: tutorial = value; break;
                case 68: tCnt = value; break;
                case 69: search_level = value; break;
                case 70: defence_wave = value; break;
                case 71: mine_gold = value; break;
                case 72: raid_score = value; break;
                case 73: sp = value; break;
                case 74: kcMin = value; break;
                case 75: progress = value; break;
                case 76: lastConn = value; break;
                case 77: totalOff = value; break;
                case 78: pickup = value; break;
                case 79: raid_highscore = value; break;
                case 80: relic = value; break;
                case 81: ver = value; break;
                case 82: ticket_pvp = value; break;
                case 83: free_ticket_pvp = value; break;
                case 84: pvp_score = value; break;
                case 85: cGen = value; break;
            }
        }
    }
    public int Count{
        get{
            return 85;
        }
    }

    public void SetCrypto(Wealth wealth){
        gold = Calc.SHA256Base64(wealth.gold.ToString()); //1
        dia = Calc.SHA256Base64(wealth.dia.ToString()); //2
        exp = Calc.SHA256Base64(wealth.exp.ToString()); //3
        part_weapon = Calc.SHA256Base64(wealth.part_weapon.ToString()); //4
        part_cloth = Calc.SHA256Base64(wealth.part_cloth.ToString()); //5
        mileage = Calc.SHA256Base64(wealth.mileage.ToString()); //6
        ticket_search = Calc.SHA256Base64(wealth.ticket_search.ToString()); //7
        ticket_defence = Calc.SHA256Base64(wealth.ticket_defence.ToString()); //8
        ticket_mine = Calc.SHA256Base64(wealth.ticket_mine.ToString()); //9
        ticket_raid = Calc.SHA256Base64(wealth.ticket_raid.ToString()); //10
        dice = Calc.SHA256Base64(wealth.dice.ToString());    //11
        item_summon_token = Calc.SHA256Base64(wealth.item_summon_token.ToString());   //12
        skill_summon_token = Calc.SHA256Base64(wealth.skill_summon_token.ToString());  //13
        adoff = Calc.SHA256Base64(wealth.adoff.ToString());   //광고 제거권 14
        dropBox1 = Calc.SHA256Base64(wealth.dropBox1.ToString());    //드랍박스1 15
        dropBox2 = Calc.SHA256Base64(wealth.dropBox2.ToString());    //드랍박스2 16
        dropBox3 = Calc.SHA256Base64(wealth.dropBox3.ToString());    //드랍박스3 17
        dropBox4 = Calc.SHA256Base64(wealth.dropBox4.ToString());    //드랍박스4 18
        free_ticket_search = Calc.SHA256Base64(wealth.free_ticket_search.ToString());
        free_ticket_defence = Calc.SHA256Base64(wealth.free_ticket_defence.ToString());
        free_ticket_mine = Calc.SHA256Base64(wealth.free_ticket_mine.ToString());
        free_ticket_raid = Calc.SHA256Base64(wealth.free_ticket_raid.ToString());
        weapon_summon_exp = Calc.SHA256Base64(wealth.weapon_summon_exp.ToString());
        hat_summon_exp = Calc.SHA256Base64(wealth.hat_summon_exp.ToString());
        top_summon_exp = Calc.SHA256Base64(wealth.top_summon_exp.ToString());
        bottom_summon_exp = Calc.SHA256Base64(wealth.bottom_summon_exp.ToString());
        shoes_summon_exp = Calc.SHA256Base64(wealth.shoes_summon_exp.ToString());
        skill_summon_exp = Calc.SHA256Base64(wealth.skill_summon_exp.ToString());
        all_upgrade = Calc.SHA256Base64(wealth.all_upgrade.ToString());
        weapon_upgrade = Calc.SHA256Base64(wealth.weapon_upgrade.ToString());
        hat_upgrade = Calc.SHA256Base64(wealth.hat_upgrade.ToString());
        top_upgrade = Calc.SHA256Base64(wealth.top_upgrade.ToString());
        bottom_upgrade = Calc.SHA256Base64(wealth.bottom_upgrade.ToString());
        shoes_upgrade = Calc.SHA256Base64(wealth.shoes_upgrade.ToString());
        active_upgrade = Calc.SHA256Base64(wealth.active_upgrade.ToString());
        cNick = Calc.SHA256Base64(wealth.cNick.ToString());   //닉네임 변경권
        adBuffRemain1 = Calc.SHA256Base64(wealth.adBuffRemain1.ToString());
        adBuffRemain2 = Calc.SHA256Base64(wealth.adBuffRemain2.ToString());
        adBuffRemain3 = Calc.SHA256Base64(wealth.adBuffRemain3.ToString());
        adBuffRemain4 = Calc.SHA256Base64(wealth.adBuffRemain4.ToString());
        adBuffExp1 = Calc.SHA256Base64(wealth.adBuffExp1.ToString());
        adBuffExp2 = Calc.SHA256Base64(wealth.adBuffExp2.ToString());
        adBuffExp3 = Calc.SHA256Base64(wealth.adBuffExp3.ToString());
        adBuffExp4 = Calc.SHA256Base64(wealth.adBuffExp4.ToString());
        p0 = Calc.SHA256Base64(wealth.p0.ToString());
        p1 = Calc.SHA256Base64(wealth.p1.ToString());
        p2 = Calc.SHA256Base64(wealth.p2.ToString());
        p3 = Calc.SHA256Base64(wealth.p3.ToString());
        p4 = Calc.SHA256Base64(wealth.p4.ToString());
        p5 = Calc.SHA256Base64(wealth.p5.ToString());
        p6 = Calc.SHA256Base64(wealth.p6.ToString());
        p7 = Calc.SHA256Base64(wealth.p7.ToString());
        p8 = Calc.SHA256Base64(wealth.p8.ToString());
        p9 = Calc.SHA256Base64(wealth.p9.ToString());
        p10 = Calc.SHA256Base64(wealth.p10.ToString());
        p11 = Calc.SHA256Base64(wealth.p11.ToString());
        p12 = Calc.SHA256Base64(wealth.p12.ToString());
        p13 = Calc.SHA256Base64(wealth.p13.ToString());
        p14 = Calc.SHA256Base64(wealth.p14.ToString());
        e1 = Calc.SHA256Base64(wealth.e1.ToString());
        e2 = Calc.SHA256Base64(wealth.e2.ToString());
        e3 = Calc.SHA256Base64(wealth.e3.ToString());

        adBuffLevel1 = Calc.SHA256Base64(wealth.adBuffLevel1.ToString());
        adBuffLevel2 = Calc.SHA256Base64(wealth.adBuffLevel2.ToString());
        adBuffLevel3 = Calc.SHA256Base64(wealth.adBuffLevel3.ToString());
        adBuffLevel4 = Calc.SHA256Base64(wealth.adBuffLevel4.ToString());
        daily = Calc.SHA256Base64(wealth.daily.ToString());
        tutorial = Calc.SHA256Base64(wealth.tutorial.ToString());
        tCnt = Calc.SHA256Base64(wealth.tCnt.ToString());
        search_level = Calc.SHA256Base64(wealth.search_level.ToString());
        defence_wave = Calc.SHA256Base64(wealth.defence_wave.ToString());
        mine_gold = Calc.SHA256Base64(wealth.mine_gold.ToString());
        raid_score = Calc.SHA256Base64(wealth.raid_score.ToString());
        sp = Calc.SHA256Base64(wealth.sp.ToString());
        kcMin = Calc.SHA256Base64(wealth.kcMin.ToString());   //분당킬카운트
        progress = Calc.SHA256Base64(wealth.progress.ToString());    //최대 스테이지
        lastConn = Calc.SHA256Base64(wealth.lastConn.ToString());    //마지막 게임시간
        totalOff = Calc.SHA256Base64(wealth.totalOff.ToString());    //총 오프라인 시간
        pickup = Calc.SHA256Base64(wealth.pickup.ToString());    //총 오프라인 시간
        raid_highscore = Calc.SHA256Base64(wealth.raid_highscore.ToString());    //레이드 하이스코언

        relic = Calc.SHA256Base64(wealth.relic.ToString());    //유물
        ver = Calc.SHA256Base64(wealth.ver.ToString());    //버전

        ticket_pvp = Calc.SHA256Base64(wealth.ticket_pvp.ToString());
        free_ticket_pvp = Calc.SHA256Base64(wealth.free_ticket_pvp.ToString());
        pvp_score = Calc.SHA256Base64(wealth.pvp_score.ToString());
        cGen = Calc.SHA256Base64(wealth.cGen.ToString());
    }
}