using System.Collections.Generic;
using Enemy.Quest;
using UnityEngine;
using QFramework;
using UnityEngine.UIElements;
using XiaoBei.Enemy.Config;

namespace XiaoBei {

    public partial class QuestInfoPanel : ViewController {

        private QuestConfigSO questConfig;

        private void Start() {
            // Code Here
        }

        public void SetData(QuestConfigSO _quest) {
            questConfig = _quest;
            RefreshUI();
        }

        private void RefreshUI() {
            Text_QuestDesc.text = questConfig.startQuestDesc;
            List<ItemRewardStruct> rewardStructs = questConfig.itemRewardStructs;


            if (rewardStructs.IsNotNullAndEmpty()) {
                Go_Reward.Show();
            } else {
                Go_Reward.Hide();
            }

            foreach (ItemRewardStruct rewardStruct in rewardStructs)
                EmptySlot.InstantiateWithParent(Go_Reward).Self(self => {
                    self.Show();
                    self.SetDrag(false);
                    self.SetData(new InventorySlot(rewardStruct));
                });

            //判断任务是否已经完成
            bool isSuccess = QuestManager.Instance.PlayerIsSuccessQuest(questConfig.questId);
            if (isSuccess) {
                Text_QuestDesc.text = questConfig.replyQuestDesc;
                Btn_QuestSubmit.Show();
                Btn_QuestSubmit.onClick.AddListener(OnQuestSubmit);
            } else {
                Btn_QuestTake.Show();
                Btn_QuestTake.onClick.AddListener(OnQuestTask);
            }

        }

        /// <summary>
        /// 提交任务
        /// </summary>
        private void OnQuestSubmit() {

            QuestManager.Instance.QuestSubmit(questConfig.questId);
            UIKit.ClosePanel<NPCDialogPanel>();
        }

        /// <summary>
        /// 接受任务
        /// </summary>
        private void OnQuestTask() {

            QuestManager.Instance.PlayerAcceptQuest(questConfig.questId);
            LogTools.LogGreen($"点击接受任务:{questConfig.questName}");
            UIKit.ClosePanel<NPCDialogPanel>();
        }


    }

}