using System;
using UnityEngine;
using QFramework;

namespace XiaoBei {

    public partial class PickingGoItem : ViewController {
        private void OnEnable() {
            SetDrag(false);
        }


        private DropItem dropItem;

        public void SetData(DropItem _dropItem) {
            dropItem = _dropItem;
            Text_ItemName.text = dropItem.databaseItem.itemName;
            if (dropItem.isEquip) {
                EmptySlot.SetData(new InventorySlot(dropItem.equipItem));
                Text_ItemName.color = ItemParameterTools.GetItemNameColor(dropItem.equipItem.levelTypeEnum);
            } else {
                Text_ItemName.color = ItemParameterTools.GetItemNameColor(dropItem.databaseItem.levelTypeEnum);
                EmptySlot.SetData(new InventorySlot(dropItem.databaseItem.id, new InventoryItem(dropItem.databaseItem), dropItem.amount));
            }

            Btn_Pick.onClick.RemoveAllListeners();
            Btn_Pick.onClick.AddListener(PickUp);
        }

        /// <summary>
        /// 拾取道具
        /// </summary>
        public void PickUp() {
            //尝试添加到背包
            bool addItemFlag = false;
            if (dropItem.isEquip) {
                addItemFlag = InventoryManager.Instance.AddItem(dropItem.equipItem, dropItem.amount);
            } else {
                addItemFlag = InventoryManager.Instance.AddItem(dropItem.databaseItem, dropItem.amount);
            }

            if (addItemFlag) {
                //如果添加成功则回收
                dropItem.Recycling();
                PickingItemManager.Instance.RemovePickingUI(dropItem);
            }
        }

    }

}