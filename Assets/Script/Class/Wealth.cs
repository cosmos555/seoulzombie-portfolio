using UnityEngine;

[System.Serializable]
public class Wealth
{
    //기본 능력치
    public long gold; //1
    public int dia; //2
    public long exp; //3
    public int part_weapon; //4
    public int part_cloth; //5
    public int mileage; //6
    public int ticket_search; //7
    public int ticket_defence; //8
    public int ticket_mine; //9
    public int ticket_raid; //10
    public int dice;    //11
    public int item_summon_token;   //12
    public int skill_summon_token;  //13
    public int adoff;   //광고 제거권 14
    public int dropBox1;    //드랍박스1 15
    public int dropBox2;    //드랍박스2 16
    public int dropBox3;    //드랍박스3 17
    public int dropBox4;    //드랍박스4 18
    public int free_ticket_search;
    public int free_ticket_defence;
    public int free_ticket_mine;
    public int free_ticket_raid;
    public int weapon_summon_exp;
    public int hat_summon_exp;
    public int top_summon_exp;
    public int bottom_summon_exp;
    public int shoes_summon_exp;
    public int skill_summon_exp;
    public int all_upgrade;
    public int weapon_upgrade;
    public int hat_upgrade;
    public int top_upgrade;
    public int bottom_upgrade;
    public int shoes_upgrade;
    public int active_upgrade;
    public int cNick;   //닉네임 변경권
    public int adBuffRemain1;
    public int adBuffRemain2;
    public int adBuffRemain3;
    public int adBuffRemain4;
    public int adBuffExp1;
    public int adBuffExp2;
    public int adBuffExp3;
    public int adBuffExp4;
    public int p0;
    public int p1;
    public int p2;
    public int p3;
    public int p4;
    public int p5;
    public int p6;
    public int p7;
    public int p8;
    public int p9;
    public int p10;
    public int p11;
    public int p12;
    public int p13;
    public int p14;
    public int e1;
    public int e2;
    public int e3;


    public int adBuffLevel1;
    public int adBuffLevel2;
    public int adBuffLevel3;
    public int adBuffLevel4;
    public int daily;
    public int tutorial;
    public int tCnt;
    public int search_level;
    public int defence_wave;
    public int mine_gold;
    public long raid_score;
    public int sp;
    public int kcMin;   //분당킬카운트
    public int progress;    //최대 스테이지
    public int lastConn;    //마지막 게임시간
    public int totalOff;    //총 오프라인 시간
    public int pickup;  //픽업 이벤트
    public long raid_highscore;  //레이드 하이 스코어

    public int relic;   //유물

    public int ver; //버전

    public int ticket_pvp; //결장
    public int free_ticket_pvp;
    public int pvp_score;   //pvp 점수
    public int cGen; //성별 변경권

    public double this[int index]{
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
                default: return 0;
            }
        }
        set{
            switch(index){
                case 0: gold = (long)value; break;  //1
                case 1: dia = (int)value; break;    //2
                case 2: exp = (long)value; break;   //3
                case 3: part_weapon = (int)value; break;    //4
                case 4: part_cloth = (int)value; break;     //5
                case 5: mileage = (int)value; break;        //6
                case 6: ticket_search = (int)value; break;  //7
                case 7: ticket_defence = (int)value; break;
                case 8: ticket_mine = (int)value; break;
                case 9: ticket_raid = (int)value; break;
                case 10: dice = (int)value; break;          //11
                case 11: item_summon_token = (int)value; break; //12
                case 12: skill_summon_token = (int)value; break;    //13
                case 13: adoff = (int)value; break;         //14
                case 14: dropBox1 = (int)value; break;      //15
                case 15: dropBox2 = (int)value; break;
                case 16: dropBox3 = (int)value; break;
                case 17: dropBox4 = (int)value; break;
                case 18: free_ticket_search = (int)value; break;    //19
                case 19: free_ticket_defence = (int)value; break;   //20
                case 20: free_ticket_mine = (int)value; break;
                case 21: free_ticket_raid = (int)value; break;
                case 22: weapon_summon_exp = (int)value; break;//23
                case 23: hat_summon_exp = (int)value; break;
                case 24: top_summon_exp = (int)value; break;
                case 25: bottom_summon_exp = (int)value; break;
                case 26: shoes_summon_exp = (int)value; break;
                case 27: skill_summon_exp = (int)value; break;
                case 28: all_upgrade = (int)value; break;       //29
                case 29: weapon_upgrade = (int)value; break;    //30
                case 30: hat_upgrade = (int)value; break;
                case 31: top_upgrade = (int)value; break;
                case 32: bottom_upgrade = (int)value; break;
                case 33: shoes_upgrade = (int)value; break;
                case 34: active_upgrade = (int)value; break;    //35
                case 35: cNick = (int)value; break; //36
                case 36: adBuffRemain1 = (int)value; break; //37
                case 37: adBuffRemain2 = (int)value; break;
                case 38: adBuffRemain3 = (int)value; break;
                case 39: adBuffRemain4 = (int)value; break;
                case 40: adBuffExp1 = (int)value; break;    //41
                case 41: adBuffExp2 = (int)value; break;
                case 42: adBuffExp3 = (int)value; break;
                case 43: adBuffExp4 = (int)value; break;
                case 44: p0 = (int)value; break;
                case 45: p1 = (int)value; break;
                case 46: p2 = (int)value; break;
                case 47: p3 = (int)value; break;
                case 48: p4 = (int)value; break;
                case 49: p5 = (int)value; break;
                case 50: p6 = (int)value; break;
                case 51: p7 = (int)value; break;
                case 52: p8 = (int)value; break;
                case 53: p9 = (int)value; break;
                case 54: p10 = (int)value; break;
                case 55: p11 = (int)value; break;
                case 56: p12 = (int)value; break;
                case 57: p13 = (int)value; break;
                case 58: p14 = (int)value; break;
                case 59: e1 = (int)value; break;    //60
                case 60: e2 = (int)value; break;
                case 61: e3 = (int)value; break;
                case 62: adBuffLevel1 = (int)value; break;  //63
                case 63: adBuffLevel2 = (int)value; break;
                case 64: adBuffLevel3 = (int)value; break;
                case 65: adBuffLevel4 = (int)value; break;
                case 66: daily = (int)value; break;   //67
                case 67: tutorial = (int)value; break;  //68
                case 68: tCnt = (int)value; break;      //69
                case 69: search_level = (int)value; break;  //70
                case 70: defence_wave = (int)value; break;  //71
                case 71: mine_gold = (int)value; break;     //72
                case 72: raid_score = (long)value; break;   //73
                case 73: sp = (int)value; break;        //74
                case 74: kcMin = (int)value; break;     //75
                case 75: progress = (int)value; break;  //76
                case 76: lastConn = (int)value; break;  //77
                case 77: totalOff = (int)value; break;  //78
                case 78: pickup = (int)value; break;    //79
                case 79: raid_highscore = (long)value; break; //80
                case 80: relic = (int)value; break; //81
                case 81: ver = (int)value; break;
                case 82: ticket_pvp = (int)value; break;
                case 83: free_ticket_pvp = (int)value; break;
                case 84: pvp_score = (int)value; break;
                case 85: cGen = (int)value; break;  //86
            }
        }
    }
    public int Count{
        get{
            return 86;
        }
    }
}