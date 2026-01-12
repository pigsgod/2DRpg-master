using System;
using System.Linq;
using Assets.HeroEditor4D.Common.Scripts.CharacterScripts;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;

namespace XiaoBei {

    public class EquipmentPanelData : UIPanelData { }

    public partial class EquipmentPanel : UIPanel {

        /// <summary>
        /// tab切换的索引 0 装备 1 属性
        /// </summary>
        private int currentTabIndex = 0;

        /// <summary>
        /// 角色当前的每一个装备部位格子
        /// </summary>
        private CharacterEquipUIItem[] characterEquipUIItems;

        /// <summary>
        /// 角色当前的每一个符文格子
        /// </summary>
        private CharacterEquipUIItem[] runeUIItems;

        /// <summary>
        /// 具体的每一个状态
        /// </summary>
        private StatAttributeUI[] statAttributeUIs;

        public Character4D character4D;

        private PlayerBaseInfoData playerBaseInfoData => GameDataManager.Instance.PlayerBaseInfoData;

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as EquipmentPanelData ?? new EquipmentPanelData();
            LogTools.LogGreen(name + " OnInit");
            characterEquipUIItems = Go_Equipment_Character.GetComponentsInChildren<CharacterEquipUIItem>();
            runeUIItems = Go_EquipRunePanel.Go_Content.GetComponentsInChildren<CharacterEquipUIItem>();
            statAttributeUIs = Go_Sc_AttributeInfo.GetComponentsInChildren<StatAttributeUI>();
            RegisterUIEvent();

            Btn_Close.onClick.AddListener(Hide);

            Btn_Tab_Equipment.onClick.AddListener(() => {
                SwitchTab(0); // 切换到装备选项卡
            });

            Btn_Tab_Attribute.onClick.AddListener(() => {
                SwitchTab(1); // 切换到属性选项卡
            });

            Btn_Rune.onClick.AddListener(() => {
                RefreshRuneUI();
                Go_EquipRunePanel.Show();
            });

            RefreshAttributesUI();
            character4D.RefreshModel();
        }

        private void SwitchTab(int tabIndex) {
            if (currentTabIndex == tabIndex) {
                return;
            }

            currentTabIndex = tabIndex;
            // 隐藏所有选项卡的焦点线和内容
            Btn_Tab_Equipment.transform.Find("LineFocus").Hide();
            Btn_Tab_Attribute.transform.Find("LineFocus").Hide();
            Go_Equipment_Character.Hide();
            Go_Sc_AttributeInfo.Hide();

            // 根据传入的选项卡索引显示对应的焦点线和内容
            if (tabIndex == 0) {
                Btn_Tab_Equipment.transform.Find("LineFocus").Show();
                Go_Equipment_Character.Show();
            } else if (tabIndex == 1) {
                Btn_Tab_Attribute.transform.Find("LineFocus").Show();
                Go_Sc_AttributeInfo.Show();
            }
        }

        private void RegisterUIEvent() {
            EnumEventSystem.Global.Register(UIEventEnum.RefreshPlayerEquipUI, OnRefreshPlayerEquipUI)
                           .UnRegisterWhenGameObjectDestroyed(gameObject);
            EnumEventSystem.Global.Register(UIEventEnum.RefreshPlayerAttributes, OnRefreshPlayerAttributes)
                           .UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        /// <summary>
        /// 刷新玩家装备属性
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnRefreshPlayerAttributes(int arg1, object[] arg2) {
            //刷新装备属性
            RefreshAttributesUI();
        }

        /// <summary>
        /// 刷新玩家角色模型UI
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnRefreshPlayerEquipUI(int arg1, object[] arg2) {
            //刷新装备页面中的角色模型
            character4D.RefreshModel();
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }

        public void RefreshAttributesUI() {

            Text_Job.text = JobTools.GetDescription(playerBaseInfoData.jobEnum);
            Text_Name.text = playerBaseInfoData.playerName;

            //刷新当前角色属性
            foreach (EquipPartTypeEnum equipPartType in Enum.GetValues(typeof(EquipPartTypeEnum)))
                if (equipPartType == EquipPartTypeEnum.Rune) {
                    RefreshRuneUI();
                } else {
                    characterEquipUIItems.Where(e => e.equipPartTypeEnum == equipPartType)?.LastOrDefault()?.RefreshUI();
                }

            statAttributeUIs.ForEach(e => { e.RefreshUI(); });

        }

        /// <summary>
        /// 刷新符文装备UI
        /// </summary>
        private void RefreshRuneUI() {
            runeUIItems.ForEach(e => { e.RefreshUI(); });
            LogTools.LogGreen($"刷新符文装备UI");
        }
    }

}