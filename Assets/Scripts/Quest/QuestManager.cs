using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Enemy.Quest;
using LitJson;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei;
using XiaoBei.Enemy.Config;
using XiaoBei.Entity.Player;


[MonoSingletonPath("[MonoSingleton]/QuestManager")]
public class QuestManager : MonoSingleton<QuestManager> {

    private Dictionary<string, QuestConfigSO> questDict = new();

    private PlayerQuestData playerQuestData => GameDataManager.Instance.PlayerQuestData;

    /// <summary>
    /// 当前玩家已接受的任务列表
    /// </summary>
    public List<PlayerQuestItem> PlayerQuestList => playerQuestData.PlayerQuestItems;

    public override void OnSingletonInit() {
        List<QuestConfigSO> databaseObject = ResManager.LoadAsset<QuestListSO>("Assets/Art/DefaultPackage/Configs/SO/List/QuestDataBaseSO.asset").List;
        databaseObject.ForEach(e => {
            if (!questDict.ContainsKey(e.questId)) {
                questDict.Add(e.questId, e);
            } else {
                Debug.LogError($"任务ID重复 {e.questId}");
            }
        });

        RegisteringEvents();
    }

    private void RegisteringEvents() {
        EnumEventSystem.Global.Register(GameEventEnum.QuestCountChanges, OnQuestCountChanges)
                       .UnRegisterWhenGameObjectDestroyed(gameObject);
    }

    private void OnQuestCountChanges(int arg1, object[] arg2) {
        QuestType questType = (QuestType)arg2[0];
        string parame = (string)arg2[1];

        LogTools.LogGreen($"收到任务计数发生改变事件 {questType} {parame}");

        List<PlayerQuestItem> playerQuestItems = playerQuestData.PlayerQuestItems;
        foreach (PlayerQuestItem playerQuestItem in playerQuestItems) {
            if (playerQuestItem.questState != QuestState.Active) {
                //如果任务不是当前已接受的 直接跳过
                continue;
            }

            QuestConfigSO questConfig = GetQuestConfig(playerQuestItem.questId);

            questConfig.questEventConfigs.ForEach(e => {
                if (e.questEventName.Equals(parame)) {
                    playerQuestItem.AddQuestCount(questConfig.questId, e.questEventName, 1, e.questEventCount);
                }
            });

            if (questType == QuestType.KillMonster) {
                questConfig.questEventConfigs.ForEach(e => {
                    if (e.questEventName.Equals("任意怪物")) {
                        playerQuestItem.AddQuestCount(questConfig.questId, "任意怪物", 1, e.questEventCount);
                    }
                });
            }

            if (questConfig.questType != QuestType.Collect) {
                //判断任务是否完成
                bool isSuccess = questConfig.questEventConfigs.All(configEvent =>
                    playerQuestItem.questEventConfigs.Any(playerEvent =>
                        playerEvent.questEventName == configEvent.questEventName &&
                        playerEvent.questEventCount >= configEvent.questEventCount
                    )
                );
                if (isSuccess) {
                    SuccessQuest(questConfig.questId);
                }
            }

        }

        EnumEventSystem.Global.Send(GameEventEnum.RefreshQuestRemind);

    }

    /// <summary>
    /// 修改状态到完成任务
    /// </summary>
    /// <param name="_questId"></param>
    public void SuccessQuest(string _questId) {
        PlayerQuestItem questItem = PlayerExistQuest(_questId);
        if (questItem.IsNull()) {
            return;
        }

        questItem.questState = QuestState.Successful;
        playerQuestData.Save();
        LogTools.LogGreen($"完成任务: {_questId}");
    }


    /// <summary>
    /// 获取任务配置信息
    /// </summary>
    /// <param name="questId">任务id</param>
    /// <returns></returns>
    public QuestConfigSO GetQuestConfig(string questId) {
        QuestConfigSO questConfigSo = questDict[questId];
        if (questConfigSo.IsNull()) {
            LogTools.LogError($"没有找到 {questId} 的ID任务配置");
        }

        return questConfigSo;
    }


    /// <summary>
    /// 修改玩家的当前任务状态
    /// 不做任何判断 强制修改
    /// </summary>
    /// <param name="questId">任务id</param>
    /// <param name="questState">状态</param>
    public void UpdatePlayerQuestState(string _questId, QuestState questState) {
        QuestConfigSO questConfig = GetQuestConfig(_questId);
        PlayerQuestItem playerQuestItem = PlayerExistQuest(_questId);
        playerQuestItem.questState = questState;
        if (playerQuestItem.IsNotNull()) {
            if (questState == QuestState.TheEnd) {
                AddPlayerQuestDoneCount(_questId);
                if (GetPlayerQuestDoneCount(_questId) < questConfig.repetitionCount) {
                    PlayerQuestList.Remove(playerQuestItem);
                }
            }

            playerQuestData.Save();
        }

        EnumEventSystem.Global.Send(GameEventEnum.RefreshQuestRemind);
    }

    /// <summary>
    /// 用户接受任务
    /// </summary>
    /// <param name="_questId"></param>
    public bool PlayerAcceptQuest(string _questId) {
        //1.先判断用户是否接受了任务
        bool existQuest = PlayerExistQuest(_questId).IsNotNull();
        if (existQuest) {
            LogTools.LogError($"当前玩家已经接受过:{_questId}的任务了");
            return false;
        }

        PlayerQuestItem questItem = new() { questId = _questId, questState = QuestState.Active };
        playerQuestData.PlayerQuestItems.Add(questItem);
        playerQuestData.Save();
        EnumEventSystem.Global.Send(GameEventEnum.RefreshQuestRemind);
        return true;
    }

    /// <summary>
    /// 玩家是否接受了指定ID的任务
    /// </summary>
    /// <param name="_questId"></param>
    /// <returns> true 接受 false 未接受</returns>
    public PlayerQuestItem PlayerExistQuest(string _questId) {
        List<PlayerQuestItem> playerCurrentQuestList = playerQuestData.PlayerQuestItems;
        PlayerQuestItem questItem = playerCurrentQuestList.Where(e => e.questId == _questId).LastOrDefault();
        return questItem;
    }


    /// <summary>
    /// 玩家是否完成了指定ID的任务
    /// </summary>
    /// <param name="_questId"></param>
    /// <returns> true 完成 false 未完成</returns>
    public bool PlayerIsSuccessQuest(string _questId) {
        PlayerQuestItem questItem = PlayerExistQuest(_questId);
        if (questItem.IsNull()) {
            return false;
        }

        return questItem.questState == QuestState.Successful;
    }

    /// <summary>
    /// 获取任务完成次数
    /// </summary>
    public int GetPlayerQuestDoneCount(string _questId) {
        List<PlayerQuestDone> questDones = playerQuestData.PlayerQuestDones;
        PlayerQuestDone questDone = questDones.LastOrDefault(e => e.questId.Equals(_questId));
        if (questDone.IsNull()) {
            return 0;
        } else {
            return questDone.repetitionCount;
        }
    }

    /// <summary>
    /// 增加任务完成次数
    /// </summary>
    /// <param name="_questId"></param>
    public void AddPlayerQuestDoneCount(string _questId) {
        List<PlayerQuestDone> questDones = playerQuestData.PlayerQuestDones;
        PlayerQuestDone questDone = questDones.LastOrDefault(e => e.questId.Equals(_questId));
        if (questDone.IsNull()) {
            questDone = new PlayerQuestDone() {
                questId = _questId,
                repetitionCount = 1
            };
            questDones.Add(questDone);
            return;
        }

        questDone.repetitionCount++;
        playerQuestData.Save();
    }


    /// <summary>
    /// 提交任务
    /// </summary>
    public void QuestSubmit(string _questId) {
        LogTools.Log($"提交任务:{_questId}");
        UpdatePlayerQuestState(_questId, QuestState.TheEnd);
        // 发放奖励
        QuestConfigSO questConfig = GetQuestConfig(_questId);
        //如果是收集任务,则扣除背包中的物品
        if (questConfig.questType == QuestType.Collect) {

            questConfig.collectItems.ForEach(e => { InventoryManager.Instance.RemoveItem(new InventoryItem(e.inventoryItem), e.count); });
        }

        LogTools.LogGreen($"发放奖励:{questConfig.questName}");
    }


}