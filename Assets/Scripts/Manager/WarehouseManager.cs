using System;
using System.Collections.Generic;
using System.Linq;
using QFramework;
using XiaoBei.Entity.Player;

namespace XiaoBei {


    public class WarehouseManager : Singleton<WarehouseManager> {


        //私有构造方法
        private WarehouseManager() { }

        /// <summary>
        /// 每页最大的格子数量
        /// </summary>
        public int MaximumNumberOfSquaresPerPage = 42;

        /// <summary>
        /// 仓库类型 0角色仓库 1账号仓库
        /// </summary>
        private int warehouseType = 0;
        /// <summary>
        /// 设置当前仓库容器类型
        /// </summary>
        /// <param name="type"></param>
        public void SetWarehouseType(int type) {
            warehouseType = type;
            LogTools.LogGreen($"当前读取的仓库类型是:{type}");
        }

        public List<InventorySlot> characterWarehouseContainer {
            get {
                if (warehouseType == 0) {
                    return GameDataManager.Instance.PlayerWarehouseData.CharacterWarehouseContainer;
                }

                if (warehouseType == 1) {
                    return GameDataManager.Instance.PlayerCommonData.AccountWarehouseContainer;
                }

                return null;
            }
        }


        /// <summary>
        /// 获取仓库容器数据
        /// </summary>
        /// <param name="tabIndex"> 获取第几页的数据 </param>
        /// <returns></returns>
        public List<InventorySlot> GetWarehouseContainerData(int tabIndex) {

            List<InventorySlot> resultList = new();

            // 计算每个tab对应的起始索引和结束索引
            int startIndex = (tabIndex - 1) * 42;
            int endIndex = startIndex + 42;

            // 检查startIndex是否在合法范围内
            if (startIndex >= characterWarehouseContainer.Count) {
                // 如果startIndex已经超过了inventorySlots的大小，直接返回一个全null的列表，长度为42
                resultList.AddRange(Enumerable.Repeat<InventorySlot>(new InventorySlot(), 42));
            } else {
                // 获取从startIndex到endIndex的实际元素，如果endIndex超过原列表长度，则只取到实际长度
                resultList.AddRange(characterWarehouseContainer.GetRange(startIndex, Math.Min(endIndex, characterWarehouseContainer.Count) - startIndex));

                // 如果实际获取的元素数量少于42个，则用null填充剩余部分
                if (resultList.Count < 42) {
                    resultList.AddRange(Enumerable.Repeat<InventorySlot>(new InventorySlot(), 42 - resultList.Count));
                }
            }

            return resultList;
        }

        /// <summary>
        /// 拖拽到仓库
        /// </summary>
        /// <param name="currentSlot"></param>
        /// <param name="targetSlot"></param>
        /// <returns></returns>
        public bool DragAndDrop(EmptySlot currentSlot, EmptySlot targetSlot) {

            //背包到仓库
            if (currentSlot.SlotPositionEnum == SlotPositionEnum.Backpack && targetSlot.SlotPositionEnum == SlotPositionEnum.Warehouse) {
                return BackpackToWarehouse(currentSlot, targetSlot);
            }

            //仓库到仓库
            if (currentSlot.SlotPositionEnum == SlotPositionEnum.Warehouse && targetSlot.SlotPositionEnum == SlotPositionEnum.Warehouse) {
                return WarehouseToWarehouse(currentSlot, targetSlot);
            }

            //仓库到背包
            if (currentSlot.SlotPositionEnum == SlotPositionEnum.Warehouse && targetSlot.SlotPositionEnum == SlotPositionEnum.Backpack) {
                return WarehouseToBackpack(currentSlot, targetSlot);
            }

            return false;
        }

        /// <summary>
        /// 仓库到背包
        /// </summary>
        /// <param name="currentSlot"></param>
        /// <param name="targetSlot"></param>
        /// <returns></returns>
        private bool WarehouseToBackpack(EmptySlot currentEmptySlot, EmptySlot targetEmptySlot) {
            bool flag = false;
            InventorySlot slot = characterWarehouseContainer[currentEmptySlot.index];
            if (slot.IsNull()) {
                flag = true;
            } else {
                //如果有 返回到背包
                if (InventoryManager.Instance.AddItem(slot.item, slot.amount)) {
                    flag = true;
                }
            }

            if (flag) {
                //如果放置成功 从仓库中扣除物品
                characterWarehouseContainer[currentEmptySlot.index] = new();
                Save();
            }

            return flag;
        }

        /// <summary>
        /// 从仓库之间互相拖拽
        /// </summary>
        /// <param name="currentEmptySlot"></param>
        /// <param name="targetEmptySlot"></param>
        /// <returns></returns>
        private bool WarehouseToWarehouse(EmptySlot currentEmptySlot, EmptySlot targetEmptySlot) {
            //交换两个之间的元素
            //如果对方格子有位置 先取出
            InventorySlot slot = characterWarehouseContainer[currentEmptySlot.index];
            characterWarehouseContainer[currentEmptySlot.index] = targetEmptySlot.InventorySlot;
            characterWarehouseContainer[targetEmptySlot.index] = slot;

            Save();
            return true;
        }


        /// <summary>
        /// 从背包放置物品到仓库
        /// </summary>
        /// <param name="slotIndex">要放置的仓库格子索引</param>
        /// <param name="currentEmptySlot">物品</param>
        /// <returns></returns>
        public bool BackpackToWarehouse(EmptySlot currentEmptySlot, EmptySlot targetEmptySlot) {
            bool flag = false;
            //判断仓库中指定格子是否有物品 如果没有 则放置 并且扣除背包物品
            InventorySlot targetSlot = characterWarehouseContainer[targetEmptySlot.index];
            //查找仓库中是否有相同物品 如果有并且可以叠加 则直接合并数量
            InventorySlot currentInventory = currentEmptySlot.InventorySlot;
            if (currentInventory.IsNotNull() && ItemDataBaseManager.Instance.GetItemById(currentInventory.id).isStack) {
                //如果可以叠加 找到相同物品的格子 进行数量增加
                for (int i = 0; i < characterWarehouseContainer.Count; i++) {
                    InventorySlot inventorySlot = characterWarehouseContainer[i];
                    if (inventorySlot.IsNotNull() && inventorySlot.id == currentInventory.id) {
                        characterWarehouseContainer[i].AddAmount(currentInventory.amount);
                        flag = true;
                        break;
                    }
                }
            }

            //如果不是 材料 或者仓库没有相同材料
            if (!flag) {
                characterWarehouseContainer[targetEmptySlot.index] = new InventorySlot(currentInventory.id, currentInventory.item, currentInventory.amount);
                if (!targetSlot.IsNull()) {
                    InventoryManager.Instance.AddItem(targetSlot.item, targetSlot.amount);
                }

                flag = true;
            }

            if (flag) {
                //如果放置成功 从背包中扣除物品
                InventoryManager.Instance.RemoveItem(currentInventory.item, currentInventory.amount);
                Save();
            }

            return flag;
        }


        public void Save() {
            if (warehouseType == 0) {
                GameDataManager.Instance.PlayerWarehouseData.Save();
            }

            if (warehouseType == 1) {
                GameDataManager.Instance.PlayerCommonData.Save();
            }
        }

    }

}