using System;
using System.Collections.Generic;
using System.Linq;
using Enemy.Quest;
using QFramework;
using XiaoBei.Enemy.Config;

namespace XiaoBei.Entity.Player {

    [Serializable]
    public class PlayerQuestData {
        /// <summary>
        /// 任务数据
        /// </summary>
        public List<PlayerQuestItem> PlayerQuestItems = new();

        /// <summary>
        /// 任务完成数据
        /// </summary>
        public List<PlayerQuestDone> PlayerQuestDones = new();


        public void Save() {
            LocalSaveManager.Save(GameDataSaveConstant.PlayerQuestData, this,GameDataSaveConstant.PlayerDataSavePath);
        }

    }

    public class PlayerQuestItem {
        public string questId;

        /// <summary>
        /// 任务状态
        /// </summary>
        public QuestState questState;

        public List<QuestEventConfig> questEventConfigs = new();


        /// <summary>
        /// 添加任务事件计数
        /// </summary>
        /// <param name="questId"></param>
        /// <param name="eventName"></param>
        /// <param name="i"></param>
        /// <param name="newCount"></param>
        public void AddQuestCount(string questId, string eventName, int newCount, int maxCount) {
            QuestEventConfig questEventConfig = questEventConfigs.Where(e => e.questEventName.Equals(eventName)).LastOrDefault();
            if (questEventConfig.IsNull()) {
                questEventConfigs.Add(new QuestEventConfig() { questEventName = eventName, questEventCount = newCount });
            } else {
                if (questEventConfig.questEventCount < maxCount) {
                    questEventConfig.questEventCount++;
                }
            }

            // LogTools.LogGreen($"任务计数 {questId} {questEventConfig.questEventName} {questEventConfig.questEventCount}");
            GameDataManager.Instance.PlayerQuestData.Save();
        }

        /// <summary>
        /// 获取指定事件的计数
        /// </summary>
        /// <param name="eventName"></param>
        /// <returns></returns>
        public int GetEventCount(string eventName) {
            QuestEventConfig questEventConfig = questEventConfigs.Where(e => e.questEventName.Equals(eventName)).LastOrDefault();
            if (questEventConfig.IsNull()) {
                return 0;
            } else {
                return questEventConfig.questEventCount;
            }
        }
    }

    /// <summary>
    /// 任务完成数据
    /// </summary>
    public class PlayerQuestDone {

        public string questId;

        /// <summary>
        /// 完成次数
        /// </summary>
        public int repetitionCount;
    }

}