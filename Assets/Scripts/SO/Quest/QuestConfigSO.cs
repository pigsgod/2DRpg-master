using System;
using System.Collections.Generic;
using Enemy;
using Enemy.Quest;
using Enums;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace XiaoBei.Enemy.Config {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/任务系统/创建基础任务配置", order = 0)]
    public class QuestConfigSO : ScriptableObject {


        [Header("任务ID")] public string questId;
        [Header("任务名称")] public string questName;
        [TextArea(3, 5)] [Header("任务描述")] public string startQuestDesc;
        [Header("任务类型")] public QuestType questType;
        [Header("任务奖励")] public List<ItemRewardStruct> itemRewardStructs;

        [ShowIf("IsQuestTypeNotCollect")] [Header("任务事件相关")] public List<QuestEventConfig> questEventConfigs;

        [ShowIf("questType", QuestType.Collect)] [Header("需要收集的内容")] public List<ItemRewardStruct> collectItems;


        [Header("完成任务交付目标,如果没有名称则不需要指定目标")] public NpcConcigSO replyPeople;

        [TextArea(3, 5)] [Header("任务日志中所描述的信息")] public string manualQuestDesc;
        [TextArea(3, 5)] [Header("回复人的描述信息")] public string replyQuestDesc;

        [Header("重复次数,为0 不重复")] public int repetitionCount;

        private bool IsQuestTypeNotCollect() {
            return questType != QuestType.Collect;
        }
    }

    [Serializable]
    public class QuestEventConfig {
        [Header("任务事件名称")] public string questEventName;
        [Header("任务事件计数")] public int questEventCount;
    }


}