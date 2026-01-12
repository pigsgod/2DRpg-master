using System;
using System.Collections.Generic;
using Enemy;
using QFramework;
using UnityEngine;

namespace XiaoBei {

    public class ItemDataBaseManager : Singleton<ItemDataBaseManager> {

        private ItemDataBaseManager() { }

        /// <summary>
        ///     所有物品So
        /// </summary>
        public InventoryDatabaseSO inventoryDatabaseAllSo;

        private List<EquipmentInventoryItemSO> equipmentItemObjects;

        /// <summary>
        ///     在内存中存在的所有物品ID - 物品信息
        /// </summary>
        public Dictionary<string, BaseInventoryItemSO> itemDatabase = new();

        public Dictionary<string, BaseInventoryItemSO> itemDatabaseByName = new();

        /// <summary>
        /// 全域掉落列表
        /// </summary>
        public List<BaseInventoryItemSO> globalDropList = new();

        public override void OnSingletonInit() {

            InventoryDatabaseSO databaseSo = ResManager.LoadAsset<InventoryDatabaseSO>("Assets/Art/DefaultPackage/Configs/SO/List/InventoryDatabaseSO.asset");
            inventoryDatabaseAllSo = databaseSo;

            List<BaseInventoryItemSO> baseItemObjects = inventoryDatabaseAllSo.list;
            string id = null;
            try {
                foreach (BaseInventoryItemSO item in baseItemObjects) {
                    id = item.id;
                    itemDatabase.Add(item.id, item);
                    itemDatabaseByName.Add(item.itemName, item);
                    // 添加到全域掉落列表
                    if (item.globalDrop) {
                        globalDropList.Add(item);
                    }
                }
            }
            catch (Exception e) {
                Debug.LogError(id);
                Debug.LogError(e);
            }

            Debug.Log("道具初始化完毕");

        }

        /// <summary>
        /// 获取道具 通过 {itemName}
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public BaseInventoryItemSO GetItemByItemName(string itemName) {
            if (itemDatabaseByName.TryGetValue(itemName, out BaseInventoryItemSO item)) {
                return item;
            }

            Debug.LogError(" 没有找到: " + itemName + "的物品 ");
            return null;
        }


        /// <summary>
        ///     从道具库中通过 {itemId} 获取道具
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public BaseInventoryItemSO GetItemById(string itemId) {
            try {
                if (itemDatabase.TryGetValue(itemId, out BaseInventoryItemSO item)) {
                    return item;
                }
            }
            catch (Exception e) {
                LogTools.LogGreen(itemId + " 不存在");
                Console.WriteLine(e);
                throw;
            }

            return null;
        }

        /// <summary>
        /// 获取所有数据库中装备的列表
        /// </summary>
        /// <returns></returns>
        public List<EquipmentInventoryItemSO> GetEquipmentItemObjects() {
            if (equipmentItemObjects.IsNull()) {
                equipmentItemObjects = new List<EquipmentInventoryItemSO>();
                inventoryDatabaseAllSo.list.ForEach(e => {
                    if (e.inventoryItemTypeEnum == InventoryItemTypeEnum.Equip) {
                        equipmentItemObjects.Add(e as EquipmentInventoryItemSO);
                    }
                });
            }

            return equipmentItemObjects;
        }


        /// <summary>
        /// 获取全域掉落的物品
        /// </summary>
        /// <param name="enemy"> 敌人来源 </param>
        /// <param name="itemCount"> 获取的条数</param>
        /// <returns></returns>
        public List<BaseInventoryItemSO> GetRandomGlobalDropItems(BaseEnemy enemy, int itemCount) {
            // 从 globalDropList 列表中随机获取 itemCount 个物品
            List<BaseInventoryItemSO> randomGlobalDropItems = new();
            for (int i = 0; i < itemCount; i++) {
                int randomIndex = UnityEngine.Random.Range(0, globalDropList.Count);
                randomGlobalDropItems.Add(globalDropList[randomIndex]);
            }
            return randomGlobalDropItems;
        }
    }

}