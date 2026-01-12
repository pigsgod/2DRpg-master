using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Enemy.Quest;
using QFramework;
using UnityEngine;
using XiaoBei.Enemy.Config;
using XiaoBei.Entity.Player;

/// <summary>
/// 任务发布者
/// </summary>
public class QuestPromulgator : MonoBehaviour {

    public List<QuestConfigSO> QuestConfigSos;

    private void Start() { }

    private NpcConcigSO npcConcigSo;

    public void SetQuestConfigSos(NpcConcigSO _npcConcigSo) {
        npcConcigSo = _npcConcigSo;
        QuestConfigSos = _npcConcigSo.questConfigSos;
    }

    /// <summary>
    /// 是否有可用的任务,来判断是否显示任务选项和图标等
    /// </summary>
    /// <returns></returns>
    public List<QuestConfigSO> IsAvailableQuest() {
        List<QuestConfigSO> availableQuest = new();

        // bool isShowFlag = false;
        QuestConfigSos.ForEach(e => {
            PlayerQuestItem playerQuestItem = QuestManager.Instance.PlayerExistQuest(e.questId);
            if (playerQuestItem.IsNull()) {
                availableQuest.Add(e);
                // isShowFlag = true;
            }
        });

        //判断是否有已接受的任务和当前NPC有关系,如果有则显示图标
        List<PlayerQuestItem> playerQuestList = QuestManager.Instance.PlayerQuestList;

        playerQuestList.ForEach(e => {
            if (e.questState == QuestState.Successful) {
                //如果是已完成的任务,判断是否和自身NPC有关
                QuestConfigSO questConfig = QuestManager.Instance.GetQuestConfig(e.questId);

                if (questConfig.replyPeople.IsNotNull() && questConfig.replyPeople.npcName.Equals(npcConcigSo.npcName)) {
                    // if (questConfig.repetitionCount < e.repetitionCount) {
                    availableQuest.Add(questConfig);
                    // }
                    // isShowFlag = true;
                }
            }
        });
        return availableQuest;
    }

    /// <summary>
    /// 是否有和当前NPC相关的对话任务
    /// </summary>
    /// <returns></returns>
    public bool IsAvailableDialogue() {
        PlayerQuestData playerQuestData = GameDataManager.Instance.PlayerQuestData;
        List<PlayerQuestItem> playerQuestItems = playerQuestData.PlayerQuestItems;
        bool isAvailableDialogue = false;
        foreach (PlayerQuestItem e in playerQuestItems) {
            QuestConfigSO questConfigSo = QuestManager.Instance.GetQuestConfig(e.questId);
            if (questConfigSo.questType == QuestType.Dialogue && e.questState == QuestState.Active) {
                foreach (QuestEventConfig questEventConfig in questConfigSo.questEventConfigs)
                    if (questEventConfig.questEventName.Equals(npcConcigSo.npcName)) {
                        isAvailableDialogue = true;
                        break;
                    }
            }
        }

        return isAvailableDialogue;

    }

}