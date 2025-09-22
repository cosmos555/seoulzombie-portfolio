[System.Serializable]
public class ConditionDataExplain
{
    public string no;
    public string level;
    public string lifeTime;

    public ConditionDataExplain(ConditionData conditionData){
        no = "<color=#00ff00>"+conditionData.no.ToString()+"</color>";
        level = "<color=#00ff00>"+conditionData.level.ToString()+"</color>";
        lifeTime = "<color=#00ff00>"+(conditionData.lifeTime/1000f).ToString()+"</color>";
    }
}