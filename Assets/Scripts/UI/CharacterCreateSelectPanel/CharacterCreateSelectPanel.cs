using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using Sirenix.OdinInspector;

namespace XiaoBei {

    public class CharacterCreateSelectPanelData : UIPanelData {
        /// <summary>
        /// 是否显示回退按钮 如果是刚进入游戏 则不要显示
        /// </summary>
        public bool isShowBackBtn = false;
    }

    public partial class CharacterCreateSelectPanel : UIPanel {

        public List<Slot_Character> SlotCharacters;

        public Go_CreateCharacter GoCreateCharacter;

        /// <summary>
        /// 当前选择的下标
        /// </summary>
        private int selectSlotIndex = -1;

        protected override void OnInit(IUIData uiData = null) {
            SetDrag(false);
            mData = uiData as CharacterCreateSelectPanelData ?? new CharacterCreateSelectPanelData();
            RefreshUI();
            Btn_Confirm.onClick.AddListener(OnEnterGame);
            Button_Back.gameObject.SetActive(mData.isShowBackBtn);
            Button_Back.onClick.AddListener(CloseSelf);
        }

        /// <summary>
        /// 进入游戏按钮
        /// </summary>
        private void OnEnterGame() {
            if (selectSlotIndex == -1) {
                return;
            }

            this.CloseSelf();
            GameManager.Instance.EnterGame(selectSlotIndex);
        }

        [Button]
        public void RefreshUI() {
            selectSlotIndex = -1;
            for (var i = 0; i < SlotCharacters.Count; i++) {
                Slot_Character slotCharacter = SlotCharacters[i];
                slotCharacter.OnInit(i, this);
                int slotTempIndex = i;
                Button itemBtn = slotCharacter.GetComponent<Button>();
                itemBtn.onClick.RemoveAllListeners();
                itemBtn.onClick.AddListener(() => { SetSelectSlotIndex(slotTempIndex); });
            }


            //设置选中状态
            for (var i = SlotCharacters.Count - 1; i >= 0; i--) {
                if (!SlotCharacters[i].isEmptySlot) {
                    SetSelectSlotIndex(i);
                }
            }
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }


        /// <summary>
        /// 设置指定格子为选中状态
        /// </summary>
        /// <param name="slotIndex"></param>
        public void SetSelectSlotIndex(int slotIndex) {

            LogTools.LogGreen($"点击:{slotIndex}");
            //取消所有格子选中状态
            for (var i = 0; i < SlotCharacters.Count; i++) {
                Slot_Character slotCharacter = SlotCharacters[i];
                slotCharacter.SetSelect(false);
            }

            Slot_Character currentSlotCharacter = SlotCharacters[slotIndex];
            if (currentSlotCharacter.isEmptySlot) {
                GoCreateCharacter.SetIndex(slotIndex,this);
                GoCreateCharacter.ShowOrHide(true);
                ShowOrHideAllCharacterModel(false);
            } else {
                currentSlotCharacter.SetSelect(true);
                selectSlotIndex = slotIndex;
            }

        }

        /// <summary>
        /// 显示或者隐藏选择角色中的角色模型
        /// </summary>
        /// <param name="flag"></param>
        public void ShowOrHideAllCharacterModel(bool flag) {
            foreach (Slot_Character slotCharacter in SlotCharacters) {
                slotCharacter.character4D.gameObject.SetActive(flag);
            }

        }
    }

}