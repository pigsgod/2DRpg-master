using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class DecompositionPanelData : UIPanelData { }

    public partial class DecompositionPanel : UIPanel {
        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as DecompositionPanelData ?? new DecompositionPanelData();
            Btn_Close.onClick.AddListener(CloseSelf);
            Btn_Submit.onClick.AddListener(OnSubmit);

            Toggle_All.onValueChanged.AddListener(flag => { ShowSelected(-1); });
            Toggle_General.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.General); });
            Toggle_Good.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.Good); });
            Toggle_Excellent.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.Excellent); });
            Toggle_Uncommon.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.Uncommon); });
            Toggle_Tale.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.Tale); });
            Toggle_Epic.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.Epic); });
            Toggle_DarkGold.onValueChanged.AddListener(flag => { ShowSelected((int)ItemLevelTypeEnum.DarkGold); });

        }

        private int itemLevelType;
        private List<InventorySlot> inventorySlots;

        private void ShowSelected(int _itemLevelType) {
            itemLevelType = _itemLevelType;
            inventorySlots = GameDataManager.Instance.PlayerInventoryData.GetEquipByItemLevel(_itemLevelType);
            //取消包裹内所有选中的图标
            InventoryManager.Instance.SetInventoryAllSelect(false);
            if (inventorySlots.IsNullOrEmpty()) {
                return;
            }
            //勾选包裹内符合条件的装备
            List<EmptySlot> inventoryAllSlots = InventoryManager.Instance.InventoryAllSlots;
            foreach (EmptySlot slot in inventoryAllSlots) {
                foreach (InventorySlot inventorySlot in inventorySlots) {
                    if (inventorySlot?.item == slot?.InventorySlot?.item) {
                        slot.SetSelect(true);
                    }
                }
            }


        }

        /// <summary>
        /// 确认分解
        /// </summary>
        private void OnSubmit() {
            //获取背包里指定品级的装备
            inventorySlots = GameDataManager.Instance.PlayerInventoryData.GetEquipByItemLevel(itemLevelType);
            if (inventorySlots.IsNullOrEmpty()) {
                return;
            }

            LogTools.LogGreen($"当前背包中 {itemLevelType} 品级装备有 {inventorySlots.Count} 个");
            MessageManager.OpenMessageBox($"确定要进行分解背包内的[{inventorySlots.Count}]件装备吗? \r\n 该操作无法撤回!",
                () => { ConfirmDecomposition(inventorySlots); }, () => { });
        }

        /// <summary>
        /// 确认分解
        /// </summary>
        /// <param name="inventorySlots"></param>
        private void ConfirmDecomposition(List<InventorySlot> inventorySlots) {
            InventoryManager.Instance.SetInventoryAllSelect(false);
            foreach (InventorySlot slot in inventorySlots) {
                InventoryItem item = slot.item;
                if (slot.IsNotNull() && item.IsNotNull()) {
                    LogTools.LogGreen($"分解成功,当前的装备品级是 :{item.levelTypeEnum} 装备名是:{item.itemName}");
                    //移除背包物品
                    InventoryManager.Instance.DecompositionItem(item);
                }
            }

        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() {
            UIKit.OpenPanel<InventoryPanel>();
            ShowSelected(0);
        }

        protected override void OnHide() {
            //取消包裹内所有选中的图标
            InventoryManager.Instance.SetInventoryAllSelect(false);
        }

        protected override void OnClose() { }
    }

}