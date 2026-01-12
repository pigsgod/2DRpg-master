using System.Collections.Generic;
using System.Linq;
using Enemy.Quest;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;
using XiaoBei.Enemy.Config;
using XiaoBei.Entity.Player;

namespace XiaoBei {

    public class QuestPanelData : UIPanelData { }

    public partial class QuestPanel : UIPanel {

        private EmptySlot[] emptySlots;

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as QuestPanelData ?? new QuestPanelData();
            Btn_Close.onClick.AddListener(CloseSelf);
            Go_Right.Hide();
            emptySlots = Go_Reward.GetComponentsInChildren<EmptySlot>();
            CheckCollectItemQuest();
            RefreshUI();
            emptySlots.ForEach(e => e.Hide());
        }

        private void CheckCollectItemQuest() {
            // if (questConfig.questType != QuestType.Collect) {
            //     //判断任务是否完成
            //     bool isSuccess = questConfig.questEventConfigs.All(configEvent =>
            //         playerQuestItem.questEventConfigs.Any(playerEvent =>
            //             playerEvent.questEventName == configEvent.questEventName &&
            //             playerEvent.questEventCount >= configEvent.questEventCount
            //         )
            //     );
            //     if (isSuccess) {
            //         SuccessQuest(questConfig.questId);
            //     }
            // }

            List<PlayerQuestItem> playerQuestItems = GameDataManager.Instance.PlayerQuestData.PlayerQuestItems;
            foreach (PlayerQuestItem playerQuestItem in playerQuestItems) {
                bool isSuccess = false;
                QuestConfigSO questConfigSo = QuestManager.Instance.GetQuestConfig(playerQuestItem.questId);
                if (questConfigSo.questType == QuestType.Collect) {
                    List<ItemRewardStruct> collectItems = questConfigSo.collectItems;
                    foreach (ItemRewardStruct collectItem in collectItems) {
                        int playerItemCount = InventoryManager.Instance.GetPlayerItemCount(collectItem.inventoryItem.id);
                        if (playerItemCount >= collectItem.count) {
                            isSuccess = true;

                        } else {
                            isSuccess = false;
                        }
                    }
                }

                if (isSuccess) {
                    QuestManager.Instance.SuccessQuest(playerQuestItem.questId);
                }

            }

        }

        private void RefreshUI() {
            List<PlayerQuestItem> playerQuestList = QuestManager.Instance.PlayerQuestList;
            foreach (PlayerQuestItem playerQuestItem in playerQuestList) {
                if (playerQuestItem.questState == QuestState.TheEnd) {
                    continue;
                }

                QuestConfigSO questConfig = QuestManager.Instance.GetQuestConfig(playerQuestItem.questId);
                Btn_Quest.InstantiateWithParent(Content).LocalIdentity()
                         .Self(self => {
                             self.Show();
                             self.GetComponentInChildren<TMP_Text>().text = questConfig.questName;
                             self.GetComponent<Button>().onClick.AddListener(() => { ShowQuestInfo(questConfig, playerQuestItem); });
                         });
            }

            // PlayerQuestItem questItem = playerQuestList.Where(e => e.questState == QuestState.Active).LastOrDefault();
            // if (questItem.IsNotNull()) {
            //     QuestConfigSO questConfig = QuestManager.Instance.GetQuestConfig(questItem.questId);
            //     ShowQuestInfo(questConfig, questItem);
            // }
        }

        private void ShowQuestInfo(QuestConfigSO questConfig, PlayerQuestItem playerQuestItem) {
            Go_Right.Show();
            Btn_QuestSubmit.Hide();
            emptySlots.ForEach(e => e.Hide());
            string manualQuestDesc = questConfig.manualQuestDesc;
            foreach (QuestEventConfig eventConfig in questConfig.questEventConfigs) {
                string eventContainsStr = $"[#{eventConfig.questEventName}]";
                if (questConfig.manualQuestDesc.Contains(eventContainsStr)) {
                    //如果包含 则进行替换
                    manualQuestDesc = manualQuestDesc.Replace(eventContainsStr,
                        playerQuestItem.GetEventCount(eventConfig.questEventName).ToString());
                }
            }

            if (questConfig.questType == QuestType.Collect) {
                foreach (ItemRewardStruct collectItem in questConfig.collectItems) {
                    string eventContainsStr = $"[#{collectItem.inventoryItem.itemName}]";
                    if (questConfig.manualQuestDesc.Contains(collectItem.inventoryItem.itemName)) {
                        //如果包含 则进行替换
                        manualQuestDesc = manualQuestDesc.Replace(eventContainsStr,
                            InventoryManager.Instance.GetPlayerItemCount(collectItem.inventoryItem.id).ToString());
                    }
                }
            }

            Text_QuestDesc.text = manualQuestDesc;

            for (int i = 0; i < questConfig.itemRewardStructs.Count; i++) {
                EmptySlot emptySlot = emptySlots[i];
                emptySlot.Show();
                emptySlot.SetData(new InventorySlot(questConfig.itemRewardStructs[i]));
                emptySlot.SetDrag(false);
            }

            if (questConfig.replyPeople == null && playerQuestItem.questState == QuestState.Successful) {
                Btn_QuestSubmit.Show();
                Btn_QuestSubmit.onClick.AddListener(() => { QuestManager.Instance.QuestSubmit(questConfig.questId); });
            }
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}