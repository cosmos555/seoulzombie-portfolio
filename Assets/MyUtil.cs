#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

public class MyUtil : MonoBehaviour
{
    static int max = 73;
    [MenuItem("MyUtil/MapLeveling")]
    static void MapLeveling()
    {
        for(int group=1;group<=max;group++){
            for(int level=1;level<=10;level++){
                MonsterRateList ml = Resources.Load<MonsterRateList>("info/Field/MonsterRate/"+group+"/"+level);
                for(int mx=0;mx<ml.monster.Length;mx++){
                    ml.monster[mx].level=(group-1)*10+level;
                }
                for(int bx=0;bx<ml.boss.Length;bx++){
                    ml.boss[bx].level=(group-1)*10+level;
                }
                EditorUtility.SetDirty(ml);
            }
        }
        AssetDatabase.Refresh();
        Debug.Log("MapLeveling done.");
        // MonsterRateList mrl = Resources.Load<MonsterRateList>("info/Field/MonsterRate/1/1");
        // Debug.Log(mrl.ToString());
        // mrl.monster[0].rate=0;
        // Debug.Log("done.");
    }

    [MenuItem("MyUtil/MapBossRate")]
    static void MapBossRate(){
        for(int group=1;group<=max;group++){
            for(int level=1;level<=10;level++){
                MonsterRateList ml = Resources.Load<MonsterRateList>("info/Field/MonsterRate/"+group+"/"+level);
                if(ml.boss.Length==ml.monster.Length)
                {
                    for(int bx=0;bx<ml.boss.Length;bx++){
                        ml.boss[bx].rate=ml.monster[bx].rate;
                    }
                }
                EditorUtility.SetDirty(ml);
            }
        }
        AssetDatabase.Refresh();
        Debug.Log("MapBossRate done.");
    }

    [MenuItem("MyUtil/MapBossSync")]
    static void MapBossSync(){
        for(int group=1;group<=max;group++){
            for(int level=1;level<=10;level++){
                MonsterRateList ml = Resources.Load<MonsterRateList>("info/Field/MonsterRate/"+group+"/"+level);
                if(ml.boss.Length!=1){
                    if(ml.boss.Length<=ml.monster.Length)
                    {
                        for(int bx=0;bx<ml.boss.Length;bx++){
                            ml.boss[bx].rate=ml.monster[bx].rate;
                            ml.boss[bx].level=ml.monster[bx].level;
                            ml.boss[bx].monster=ml.monster[bx].monster;
                        }
                    }
                }
                
                EditorUtility.SetDirty(ml);
            }
        }
        AssetDatabase.Refresh();
        Debug.Log("MapBossSync done.");
    }

    [MenuItem("MyUtil/SetFemaleSticker")]
    static void SetFemaleSticker(){
        Sticker[] stickers = Resources.LoadAll<Sticker>("info/equip/StickerFemale");
        for(int i=0;i<stickers.Length;i++){
            for(int x=0;x<stickers[i].img.Length;x++){
                string path = AssetDatabase.GetAssetPath(stickers[i].img[x]);
                if(path.Contains("/weapon/")){
                    
                }
                else{
                    string _path = path.Replace("equip_male","equip_female");
                    Debug.Log(_path);
                    RuntimeAnimatorController rac = (RuntimeAnimatorController)AssetDatabase.LoadAssetAtPath(_path, typeof(RuntimeAnimatorController));
                    stickers[i].img[x] = rac;
                }
                
            }
            EditorUtility.SetDirty(stickers[i]);
        }

        AssetDatabase.Refresh();
        Debug.Log("SetFemaleSticker done.");
    }

    [MenuItem("MyUtil/SetFemaleStickerData")]
    static void SetFemaleStickerData(){
        StickerData data = Resources.Load<StickerData>("info/StickerData");

        for(int i=0;i<data.stickerRow.Length;i++){
            string path = AssetDatabase.GetAssetPath(data.stickerRow[i].sticker[0]);
            string _path = path.Replace("StickerMale","StickerFemale");
            Debug.Log(_path);
            Sticker sticker = (Sticker)AssetDatabase.LoadAssetAtPath(_path, typeof(Sticker));
            data.stickerRow[i].sticker[1] = sticker;
        }
        EditorUtility.SetDirty(data);
        AssetDatabase.Refresh();
        Debug.Log("SetFemaleStickerData done.");
    }

    [MenuItem("MyUtil/SetFemaleIdle1")]
    static void SetFemaleIdle1(){
        Idle1Data data = Resources.Load<Idle1Data>("info/Idle1Data");

        for(int i=0;i<data.idle1Row.Length;i++){
            string path = AssetDatabase.GetAssetPath(data.idle1Row[i].idle1[0]);
            string _path = path.Replace("equip_male","equip_female");
            Debug.Log(_path);
            Idle1 idle1 = (Idle1)AssetDatabase.LoadAssetAtPath(_path, typeof(Idle1));
            data.idle1Row[i].idle1[1] = idle1;
        }
        EditorUtility.SetDirty(data);
        AssetDatabase.Refresh();
        Debug.Log("SetFemaleIdle1 done.");
    }

    [MenuItem("MyUtil/SetItemIcon")]
    static void SetItemIcon(){
        ItemIconData data = Resources.Load<ItemIconData>("info/ItemIconData");

        for(int i=0;i<data.row.Length;i++){
            string path = AssetDatabase.GetAssetPath(data.row[i].img[0]);
            string _path = path.Replace("male","female");
            Debug.Log(_path);
            Sprite icon = (Sprite)AssetDatabase.LoadAssetAtPath(_path, typeof(Sprite));
            data.row[i].img[1] = icon;
        }
        EditorUtility.SetDirty(data);
        AssetDatabase.Refresh();
        Debug.Log("SetItemIcon done.");
    }
    [MenuItem("MyUtil/MapAllOpen")]
    static void MapAllOpen(){
        for(int i=0;i<Global.data.map.Count;i++){
            Global.data.map[i].open = true;
        }
        //Global.data.map.Count
        Debug.Log("MapAllOpen done.");
    }

    [MenuItem("MyUtil/ExecuteCode")]
    static void ExecuteCode(){
        // ItemIconData data = Resources.Load<ItemIconData>("info/ItemIconData");
        // DB_Skin.ForEachEntity(
        //     entity => 
        //     {
        //         data.row[entity.no].img = new Sprite[2];
        //         data.row[entity.no].img[0] = entity.icon;
        //         data.row[entity.no].img[1] = entity.icon;
        //         Debug.Log(entity.no);
        //         //entity.icon;
        //     }
        // );
        
        // EditorUtility.SetDirty(data);
        // AssetDatabase.Refresh();

        // DB_Item.ForEachEntity(
        //     entity => 
        //     {

        //         Debug.Log(entity.no);
        //         entity.Set<int>("icon",entity.no);
        //         //entity.icon;
        //     }
        // );

        // DB_Skin.ForEachEntity(
        //     entity => 
        //     {

        //         Debug.Log(entity.no);
        //         entity.Set<int>("icon",entity.no);
        //         //entity.icon;
        //     }
        // );

        // StickerData data = Resources.Load<StickerData>("info/StickerData");

        // for(int i=0;i<data.stickerRow.Length;i++){
        //     string path = AssetDatabase.GetAssetPath(data.stickerRow[i].sticker[0]);
        //     string _path = path.Replace("StickerMale","StickerFemale");
        //     Debug.Log(_path);
        //     Sticker sticker = (Sticker)AssetDatabase.LoadAssetAtPath(_path, typeof(Sticker));
        //     data.stickerRow[i].sticker[1] = sticker;
        // }
        // EditorUtility.SetDirty(data);
        // AssetDatabase.Refresh();
        // Debug.Log("SetFemaleStickerData done.");

        int x=0;
        DB_Map.ForEachEntity(
            entity => 
            {
                Debug.Log(x);
                entity.Set<int>("no",x++);
                
            }
        );

        Debug.Log("ExecuteCode done.");
    }

}
#endif