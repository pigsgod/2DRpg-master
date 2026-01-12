using System;
using UnityEngine;
using QFramework;
using TalentTree;
using XiaoBei.TalentTree;

namespace XiaoBei {

    public partial class Go_TalentInfoItem : ViewController {

        private void OnEnable() {

            Btn_Learning.onClick.RemoveAllListeners();
            Btn_LevelDown.onClick.RemoveAllListeners();
            Btn_LevelUp.onClick.RemoveAllListeners();
            Btn_Close.onClick.RemoveAllListeners();
            Btn_Mask.onClick.RemoveAllListeners();
            SetDrag(false);
            Btn_Close.onClick.AddListener(() => { this.Hide(); });
            Btn_Learning.onClick.AddListener(OnLevelUp);
            Btn_LevelDown.onClick.AddListener(OnLevelDown);
            Btn_LevelUp.onClick.AddListener(OnLevelUp);
            Btn_Mask.onClick.AddListener(() => { this.Hide();});
        }

        /// <summary>
        /// 升级
        /// </summary>
        private void OnLevelUp() {
            if (TalentTreeManager.Instance.TalentLevelUp(talentNode)) {
                RefreshUI();
                talentTreePanel.RefreshAllNode();
            }
        }

        /// <summary>
        /// 降级
        /// </summary>
        private void OnLevelDown() {
            if (TalentTreeManager.Instance.TalentLevelDown(talentNode)) {
                RefreshUI();
                talentTreePanel.RefreshAllNode();
            }
        }


        void Start() { }

        private TalentTree.TalentItemConfig talentItemConfig;
        private TalentTreePanel talentTreePanel;
        private TalentNode talentNode;

        public void SetData(TalentNode _talentNode, TalentTreePanel _talentTreePanel) {
            this.Show();
            talentItemConfig = _talentNode.talentItemConfig;
            talentTreePanel = _talentTreePanel;
            talentNode = _talentNode;

            LogTools.LogGreen($"点击了:{_talentNode.talentItemConfig.talentName}");
            RefreshUI();
        }

        private void RefreshUI() {
            Text_Title.text = talentItemConfig.talentName;
            Img_Icon.sprite = talentItemConfig.talentIcon;
            TMP_Desc.text = talentItemConfig.talentDesc;
            Btn_LevelUp.Hide();
            Btn_LevelDown.Hide();
            Btn_Learning.Hide();

            int currentLevel = GameDataManager.Instance.PlayerTalentTreeData.GetTalentTreeNodeLevel(talentNode.nodeId);
            TMP_Level.text = $"Lv: {currentLevel}";
            //判断是否学习了 技能 如果没学习过 显示学习按钮  如果学习过 显示升级和 降级按钮
            if (currentLevel > 0) {
                Btn_LevelUp.Show();
                Btn_LevelDown.Show();
            } else {
                Btn_Learning.Show();
            }
        }
    }

}