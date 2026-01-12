using System.Collections.Generic;
using QFramework;
using TMPro;
using UnityEngine.UI;
using XiaoBei.Enemy.Config;

namespace XiaoBei {

    public partial class QuestListPanel : ViewController {

        private QuestPromulgator QuestPromulgator;


        private List<QuestConfigSO> questConfigSos;

        public void SetQuestList(QuestPromulgator _questPromulgator) {
            QuestPromulgator = _questPromulgator;
            questConfigSos = QuestPromulgator.QuestConfigSos;
            Go_Quest_Content.Show();
            RefreshUI();
        }

        private void RefreshUI() {
            //如果没有可用的任务直接返回
            List<QuestConfigSO> availableQuestList = QuestPromulgator.IsAvailableQuest();
            if (availableQuestList.IsNullOrEmpty()) {
                return;
            }

            // if (questConfigSos.IsNullOrEmpty()) {
            //     return;
            // }

            foreach (QuestConfigSO quest in availableQuestList)
                Btn_Quest_Item.InstantiateWithParent(Go_Quest_Content).Self(self => {
                    self.transform.Find("Text_QuestName").GetComponent<TMP_Text>().text = quest.questName;
                    self.GetComponent<Button>().onClick.AddListener(() => { OpenQuestInfoPanel(quest); });
                    self.Show();
                });

        }


        /// <summary>
        /// 打开任务详情面板
        /// </summary>
        /// <param name="quest"></param>
        private void OpenQuestInfoPanel(QuestConfigSO quest) {
            Go_Quest_Content.Hide();
            QuestInfoPanel.Show();
            QuestInfoPanel.SetData(quest);
        }

    }

}