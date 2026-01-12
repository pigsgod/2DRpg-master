using System.Collections.Generic;
using Enums;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using XiaoBei.Enemy.Config;

namespace XiaoBei {

    public class NPCDialogPanelData : UIPanelData {
        public NpcConcigSO NpcConfig { get; set; }
        public QuestPromulgator QuestPromulgator { get; set; }
    }

    public partial class NPCDialogPanel : UIPanel {

        private NpcConcigSO npcConfig;
        private QuestPromulgator questPromulgator;

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as NPCDialogPanelData ?? new NPCDialogPanelData();
            Btn_Close.onClick.AddListener(CloseSelf);
            npcConfig = mData.NpcConfig;
            questPromulgator = mData.QuestPromulgator;
            Text_Title.text = npcConfig.npcName;
            Text_DialogText.text = npcConfig.npcDefaultDialogueText;

            ShowBtns(npcConfig.NpcScopeEnums);

            HideAllPanel();
            Go_Main.Show();

            Btn_Shop.onClick.AddListener(OnOpenShop);
            Btn_CharacterWarehouse.onClick.AddListener(OnOpenCharacterWarehouse);
            Btn_Decomposition.onClick.AddListener(OnOpenDecomposition);
            Btn_Forge.onClick.AddListener(OnOpenForge);
            Btn_Quest.onClick.AddListener(OnOpenQuest);
            Btn_AccountWarehouse.onClick.AddListener(OnOpenAccountWarehouse);

        }

        private void OnOpenAccountWarehouse() {
            CloseSelf();
            UIKit.ClosePanel<WarehousePanel>();
            UIKit.OpenPanel<WarehousePanel>(new WarehousePanelData(){warehouseType = 1});
        }

        private void OnOpenQuest() {
            HideAllPanel();
            Go_QuestListPanel.Show();
            Go_QuestListPanel.SetQuestList(questPromulgator);
        }

        private void HideAllPanel() {
            Go_Main.Hide();
            Go_QuestListPanel.Hide();
        }

        private void OnOpenForge() {
            HideAllPanel();
            Text_Title.text = "锻造";
            Go_ForgingPanel.Show();
            LogTools.LogGreen($"点击 OpenForge");
        }

        private void OnOpenDecomposition() {
            LogTools.LogGreen($"点击 OpenDecomposition");
            CloseSelf();
            UIKit.OpenPanel<DecompositionPanel>();
        }

        /// <summary>
        /// 打开角色仓库
        /// </summary>
        private void OnOpenCharacterWarehouse() {
            LogTools.LogGreen($"点击 OpenWarehouse");
            CloseSelf();
            UIKit.ClosePanel<WarehousePanel>();
            UIKit.OpenPanel<WarehousePanel>(new WarehousePanelData(){warehouseType = 0});
        }

        private void OnOpenShop() {
            LogTools.LogGreen($"点击 OpenShop");
        }


        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() {

        }

        protected override void OnHide() { }

        protected override void OnClose() { }

        /// <summary>
        /// 刷新任务状态
        /// </summary>
        // private void RefreshQuestState() {
        //     if (questPromulgator.IsNotNull()) {
        //         questPromulgator.GetQuestStateIcon();
        //     }
        //
        // }
        private void ShowBtns(List<NpcScopeEnum> npcConfigNpcScopeEnums) {
            Btn_Shop.Hide();
            Btn_CharacterWarehouse.Hide();
            Btn_Decomposition.Hide();
            Btn_Forge.Hide();
            Btn_AccountWarehouse.Hide();
            Btn_Quest.gameObject.SetActive(questPromulgator.IsAvailableQuest().IsNotNullAndEmpty());


            foreach (NpcScopeEnum npcScopeEnum in npcConfigNpcScopeEnums)
                switch (npcScopeEnum) {
                    case NpcScopeEnum.Shop:
                        Btn_Shop.Show();
                        break;
                    case NpcScopeEnum.CharacterWarehouse:
                        Btn_CharacterWarehouse.Show();
                        break;
                    case NpcScopeEnum.Decomposition:
                        Btn_Decomposition.Show();
                        break;
                    case NpcScopeEnum.Forge:
                        Btn_Forge.Show();
                        break;
                    case NpcScopeEnum.AccountWarehouse:
                        Btn_AccountWarehouse.Show();
                        break;
                    default:
                        break;
                }
        }


    }

}