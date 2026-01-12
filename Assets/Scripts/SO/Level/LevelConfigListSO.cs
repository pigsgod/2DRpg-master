using System;
using System.Collections;
using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/级别配置/创建升级列表", order = 0)]
public class LevelConfigListSO : ScriptableObject {

    public List<LevelConfigItem> list;


    [Button]
    public void 一键生成级别配置(int maxLevel, int cardinality) {
        list = new List<LevelConfigItem>();

        for (int i = 1; i <= maxLevel; i++) {
            list.Add(new LevelConfigItem() {
                level = i,
                needExp = (i * i * cardinality) / 2
            });
        }

#if UNITY_EDITOR
        this.Save();
#endif
        LogTools.LogGreen("生成成功");
    }
}

[Serializable]
public class LevelConfigItem {
    [Header("级别")] public int level;
    [Header("所需经验值")] public long needExp;
}