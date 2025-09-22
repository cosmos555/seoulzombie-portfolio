using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Stat", menuName = "Scriptable Object/Stat", order = int.MaxValue), System.Serializable]
public class StatInfo : ScriptableObject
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
}