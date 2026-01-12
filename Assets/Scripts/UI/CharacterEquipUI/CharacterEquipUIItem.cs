using System;
using UnityEngine;
using QFramework;
using UnityEngine.Serialization;
using UnityEngine.UI;
using XiaoBei.Entity.Player;

namespace XiaoBei {

    public partial class CharacterEquipUIItem : ViewController {

        public EquipPartTypeEnum equipPartTypeEnum;

        [Header("索引,如果类型是符文,则写入每一个符文的索引")] public int index;

        private PlayerBaseInfoData _playerBaseInfoData;

        private EmptySlot slot;
        private Image icon;


        public void RefreshUI() {
            _playerBaseInfoData = GameDataManager.Instance.PlayerBaseInfoData;
            InventoryItem equipItem = _playerBaseInfoData.GetCurrentEquip(equipPartTypeEnum, index);
            SetItem(equipItem);
        }

        /// <summary>
        /// 设置显示的图标 如果是有对应的装备,则显示装备的图标,否则显示一个默认的图标
        /// </summary>
        /// <param name="equipItem"></param>
        private void SetItem(InventoryItem equipItem) {
            if (slot.IsNull()) {
                slot = transform.Find("Slot").GetComponent<EmptySlot>();
            }

            if (icon.IsNull()) {
                icon = transform.Find("Icon").GetComponent<Image>();
            }

            if (equipItem != null) {
                icon.Hide();
                slot.SetData(new InventorySlot(equipItem));
            } else {
                slot.Clear();
                icon.Show();
            }
        }

        // /// <summary>
        // /// 刷新符文UI
        // /// </summary>
        // public void RefreshRuneUI() {
        //     InventoryItem runeItem = _playerCharacterPropertyData.GetCurrentEquip(equipPartTypeEnum, index);
        //     SetItem(runeItem);
        // }

    }

}