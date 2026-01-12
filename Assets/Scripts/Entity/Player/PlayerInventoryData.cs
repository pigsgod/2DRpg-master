using System;
using System.Collections.Generic;
using System.Linq;
using QFramework;
using UnityEngine;

namespace XiaoBei.Entity.Player {

    [Serializable]
    public class PlayerInventoryData {
        /// <summary>
        ///     消耗品
        /// </summary>
        public List<InventorySlot> ConsumablesContainer = Enumerable.Repeat(new InventorySlot(), InventoryManager.EachMaxCount).ToList();

        /// <summary>
        ///     装备
        /// </summary>
        public List<InventorySlot> EquipContainer = Enumerable.Repeat(new InventorySlot(), InventoryManager.EachMaxCount).ToList();

        /// <summary>
        ///     材料
        /// </summary>
        public List<InventorySlot> MaterialsContainer = Enumerable.Repeat(new InventorySlot(), InventoryManager.EachMaxCount).ToList();

        /// <summary>
        ///     任务
        /// </summary>
        public List<InventorySlot> QuestContainer = Enumerable.Repeat(new InventorySlot(), InventoryManager.EachMaxCount).ToList();

        /// <summary>
        ///     符文
        /// </summary>
        public List<InventorySlot> RuneContainer = Enumerable.Repeat(new InventorySlot(), InventoryManager.EachMaxCount).ToList();

        /// <summary>
        ///     获取玩家背包的所有物品
        /// </summary>
        /// <returns></returns>
        public List<InventorySlot> GetAllInventorySlot() {
            List<InventorySlot> allInventorySlot = new List<InventorySlot>();
            allInventorySlot.AddRange(EquipContainer);
            allInventorySlot.AddRange(ConsumablesContainer);
            allInventorySlot.AddRange(MaterialsContainer);
            allInventorySlot.AddRange(QuestContainer);
            allInventorySlot.AddRange(RuneContainer);
            //合并所有数组
            // List<InventorySlot> allInventorySlot = EquipContainer.Concat(ConsumablesContainer).Concat(MaterialsContainer)
            // .Concat(QuestContainer).Concat(RuneContainer).ToArray();
            return allInventorySlot;
        }


        /// <summary>
        ///     根据物品类型获取背包
        /// </summary>
        /// <param name="itemTypeEnum"></param>
        /// <returns></returns>
        public List<InventorySlot> GetContainerByItemType(InventoryItemTypeEnum itemTypeEnum) {
            if (itemTypeEnum == InventoryItemTypeEnum.Equip) {
                return EquipContainer;
            }

            if (itemTypeEnum == InventoryItemTypeEnum.Consumables) {
                return ConsumablesContainer;
            }

            if (itemTypeEnum == InventoryItemTypeEnum.Materials) {
                return MaterialsContainer;
            }

            if (itemTypeEnum == InventoryItemTypeEnum.Quest) {
                return QuestContainer;
            }

            if (itemTypeEnum == InventoryItemTypeEnum.Rune) {
                return RuneContainer;
            }

            Debug.LogError("没有找到对应的背包类型");
            return null;
        }


        public void Save() {
            LocalSaveManager.Save(GameDataSaveConstant.PlayerInventoryData, this,GameDataSaveConstant.PlayerDataSavePath);
        }


        /// <summary>
        ///     根据道具名称获取玩家背包中的 道具
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        // public InventorySlot GetItemByName(string itemName) {
        //     InventorySlot slot = GetAllInventorySlot().Where(e => e.item.itemName.Equals(itemName)).LastOrDefault();
        //     if (slot == null) {
        //         slot = new InventorySlot();
        //         LogTools.LogError($"没有找到对应的 {itemName} 物品 在玩家背包中");
        //     }
        //     return slot;
        // }


        /// <summary>
        /// 获取背包内指定品级的装备
        /// </summary>
        /// <param name="levelType"> 对应 [ItemLevelTypeEnum] 枚举   -1  等于全部 </param>
        /// <returns></returns>
        public List<InventorySlot> GetEquipByItemLevel(int levelType) {
            if (levelType == -1) {
                return GetContainerByItemType(InventoryItemTypeEnum.Equip).Where(e => e.IsNotNull() && e.item.IsNotNull())?.ToList();
            }

            return EquipContainer.Where(e => e.item?.levelTypeEnum == (ItemLevelTypeEnum)levelType)?.ToList();
        }
    }

}