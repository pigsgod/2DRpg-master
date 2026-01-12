using System;
using QFramework;

namespace XiaoBei {


    [Serializable]
    public class InventorySlot {
        public string id;
        public InventoryItem item;
        public int amount;

        public InventorySlot() { }

        public InventorySlot(InventoryItem item) {
            id = item.id;
            this.item = item;
            amount = 1;
        }

        public InventorySlot(string id, InventoryItem inventoryItem, int amount) {
            this.id = id;
            item = inventoryItem;
            this.amount = amount;
        }

        public InventorySlot(ItemRewardStruct rewardStruct) {
            BaseInventoryItemSO structInventoryItem = rewardStruct.inventoryItem;
            id = structInventoryItem.id;
            item = new InventoryItem(structInventoryItem);
            amount = rewardStruct.count;
        }

        public void AddAmount(int value) {
            amount += value;
        }


        /// <summary>
        /// 判断是否为空
        /// </summary>
        /// <returns></returns>
        public bool IsNull() {
            if (this == null || this.item == null || this.id.IsNullOrEmpty()) {
                return true;
            }

            return false;
        }

        public bool IsNotNull() {
            return !IsNull();
        }

    }


}