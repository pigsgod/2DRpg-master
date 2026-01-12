using System;
using System.Collections.Generic;
using System.Linq;
using QFramework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei;
using XiaoBei.Enemy.Config;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;
using Random = UnityEngine.Random;

public class InventoryManager : Singleton<InventoryManager> {

    private InventoryManager() { }

    /// <summary>
    ///     每个类型背包的最大数量
    /// </summary>
    public static int EachMaxCount = 10 * 6;

    /// <summary>
    ///     玩家库存So
    /// </summary>
    public PlayerInventoryData PlayerInventoryData => GameDataManager.Instance.PlayerInventoryData;


    /// <summary>
    /// 玩家背包中的所有栏位
    /// </summary>
    public List<EmptySlot> InventoryAllSlots = new();


    /// <summary>
    /// 获取玩家背包指定的 {itemId} 道具数量
    /// </summary>
    /// <param name="itemId"></param>
    /// <returns></returns>
    public int GetPlayerItemCount(string itemId) {
        int itemCount = 0;
        List<InventorySlot> allInventorySlot = PlayerInventoryData.GetAllInventorySlot();
        foreach (InventorySlot slot in allInventorySlot)
            if (slot.IsNotNull()) {
                if (slot.item.id.Equals(itemId)) {
                    itemCount += slot.amount;
                }
            }

        return itemCount;
    }

    /// <summary>
    ///     从玩家背包中 通过 item 获取道具
    /// </summary>
    /// <param name="itemId"></param>
    /// <returns></returns>
    public InventorySlot GetPlayerItemById(string itemId) {
        List<InventorySlot> allInventorySlot = PlayerInventoryData.GetAllInventorySlot();
        foreach (InventorySlot slot in allInventorySlot)
            if (slot.IsNotNull()) {
                if (slot.item.id.Equals(itemId)) {
                    return slot;
                }
            }

        return null;
    }

    public void AddItem(string itemId, int count = 1) {
        AddItem(new InventoryItem(ItemDataBaseManager.Instance.GetItemById(itemId)), count);
    }

    public bool AddItem(InventoryItem item, int amount = 1) {
        bool addItemToInventory = AddItemToInventory(item, amount);
        if (addItemToInventory) {
            //发送事件通知背包刷新
            EnumEventSystem.Global.Send(UIEventEnum.RefreshInventUIPanel);
            PlayerInventoryData.Save();
        }

        return addItemToInventory;
    }

    public bool AddItem(BaseInventoryItemSO itemSO, int amount = 1) {
        InventoryItem item = new(itemSO);
        bool addFlag = AddItemToInventory(item, amount);
        if (addFlag) {
            MessageManager.ShowTips($"获得 [{item.GetItemName()}] ×{amount}", true);
            //发送事件通知背包刷新
            EnumEventSystem.Global.Send(UIEventEnum.RefreshInventUIPanel, itemSO);
            PlayerInventoryData.Save();
        }

        return addFlag;
    }

    public void AddItem(List<ItemRewardStruct> rewardStructs) {
        rewardStructs.ForEach(e => { AddItemToInventory(new InventoryItem(e.inventoryItem), e.count); });
        //发送事件通知背包刷新
        EnumEventSystem.Global.Send(UIEventEnum.RefreshInventUIPanel);
        PlayerInventoryData.Save();
    }


    public void RemoveItem(string itemId, int count = 1) {
        RemoveItem(new InventoryItem(ItemDataBaseManager.Instance.GetItemById(itemId)), count);
    }

    public void RemoveItem(InventoryItem item, int count = 1) {
        List<InventorySlot> allInventorySlot = PlayerInventoryData.GetAllInventorySlot();
        for (int i = 0; i < allInventorySlot.Count; i++) {
            InventorySlot slot = allInventorySlot[i];
            if (slot.IsNull()) {
                continue;
            }

            if (slot != null && slot.item == item) {
                List<InventorySlot> slots = PlayerInventoryData.GetContainerByItemType(item.inventoryItemTypeEnum);
                slot.amount -= count;
                int itemIndex = slots.ToList().IndexOf(slot);
                if (slot.amount <= 0) {
                    slots[itemIndex] = new InventorySlot();
                }

                break;
            }
        }

        //发送事件通知背包刷新
        EnumEventSystem.Global.Send(UIEventEnum.RefreshInventUIPanel);
        PlayerInventoryData.Save();
    }


    /// <summary>
    ///     添加道具到背包中
    /// </summary>
    /// <param name="_item"> 道具 </param>
    /// <param name="_amount">数量 </param>
    /// <returns></returns>
    private bool AddItemToInventory(InventoryItem _item, int _amount) {
        //如果是金币或者钻石 直接累加
        if (PropsTools.IsCoinOrGemOrExp(_item.id)) {
            AddCoinOrGemOrExp(_item, _amount);
            return true;
        }

        List<InventorySlot> container = PlayerInventoryData.GetContainerByItemType(_item.inventoryItemTypeEnum);
        bool hasItem = false;
        //先遍历查看当前列表中是否存在物品
        //如果存在 并且是可以累加数量的类型 直接累加数量
        if (!hasItem) {
            foreach (InventorySlot slot in container) {
                try {
                    if (slot.IsNotNull() && slot.item.id == _item.id && ItemDataBaseManager.Instance.GetItemById(slot.id).isStack) {
                        slot.AddAmount(_amount);
                        hasItem = true;
                        break;
                    }
                }
                catch (Exception e) {
                    Console.WriteLine(e);
                    throw;
                }
            }
        }

        //如果不存在 并且背包有空格子
        if (!hasItem) {
            for (int i = 0; i < container.Count; i++)
                if (container[i].IsNull()) {
                    InventorySlot inventorySlot = new(_item.id, _item, _amount);
                    container[i] = inventorySlot;
                    hasItem = true;
                    break;
                }

            // foreach (InventorySlot slot in container) {
            //     if (slot.IsNull()) {
            //         InventorySlot inventorySlot = new InventorySlot(inventoryItem.id, inventoryItem, amount);
            //         container[container.IndexOf(slot)] = inventorySlot;
            //         hasItem = true;
            //         break;
            //     }
            // }
        }

        //背包满了
        if (!hasItem) {
            if (container.Count >= EachMaxCount) {
                // LogTools.LogGreen(_item.inventoryItemTypeEnum, "背包已满");
                MessageManager.ShowTips("背包已满", false, TipsType.Error);
                return false;
            }
        }

        // InventorySlot inventorySlot = new InventorySlot(inventoryItem.id, inventoryItem, amount);
        // //如果不存在
        // if (!hasItem) {
        //     container.Add(inventorySlot);
        // }

        // TipsManager.Instance.AddTips($"获得物品: <color=#{ColorUtility.ToHtmlStringRGBA(ItemParameter.GetItemNameColor(inventoryItem.levelType))}>{inventoryItem.itemName}</color>");
        return true;
    }

    /// <summary>
    /// 添加金币和钻石
    /// </summary>
    /// <param name="item"></param>
    /// <param name="amount"></param>
    private void AddCoinOrGemOrExp(InventoryItem item, int amount) {
        ItemIdConfigGlobalSO itemIdConfigGlobalSo = GameGlobalConfigManager.ItemIdConfigGlobalSo;
        if (item.id.Equals(itemIdConfigGlobalSo.Exp.id)) {
            LogTools.LogGreen($"获得经验值: {amount}");
        }

        if (item.id.Equals(itemIdConfigGlobalSo.Gem.id)) {
            GameDataManager.Gem(amount);
            LogTools.LogGreen($"获得钻石: {amount}");
        }

        if (item.id.Equals(itemIdConfigGlobalSo.Coin.id)) {
            GameDataManager.Coin(amount);
            LogTools.LogGreen($"获得金币: {amount}");
        }

    }


    /// <summary>
    /// 拖拽到指定格子
    /// </summary>
    /// <param name="targetSlot"></param>
    public bool DragToTargetSlot(EmptySlot currentSlot, EmptySlot targetSlot) {
        //如果是同一个格子 直接返回
        if (currentSlot == targetSlot) {
            return false;
        }

        //如果是装备栏 符文栏 互相拖拽 直接返回
        if ((currentSlot.SlotPositionEnum == SlotPositionEnum.Equipment && targetSlot.SlotPositionEnum == SlotPositionEnum.Equipment)
            ||
            (currentSlot.SlotPositionEnum == SlotPositionEnum.EquipRunes && targetSlot.SlotPositionEnum == SlotPositionEnum.EquipRunes)
           ) {
            LogTools.LogGreen($"装备栏互相拖拽 返回");
            return false;
        }

        //如果是锻造格子 则只能拖拽到背包
        if (currentSlot.SlotPositionEnum == SlotPositionEnum.Forging) {
            if (targetSlot.SlotPositionEnum != SlotPositionEnum.Backpack) {
                return false;
            }
        }

        //背包内互相拖拽
        if (targetSlot.SlotPositionEnum == SlotPositionEnum.Backpack) {
            return BackpackMoveToIndexSlot(currentSlot, targetSlot);
        }

        //拖拽到装备格子 或者是 符文格子
        if (targetSlot.SlotPositionEnum == SlotPositionEnum.Equipment || targetSlot.SlotPositionEnum == SlotPositionEnum.EquipRunes) {
            return EquipmentMoveToIndexSlot(currentSlot, targetSlot);
        }

        //拖拽到锻造格子
        if (targetSlot.SlotPositionEnum == SlotPositionEnum.Forging) {
            return MoveToNpcDialog(currentSlot, targetSlot);
        }


        return false;
    }


    /// <summary>
    /// 拖拽到NPC目标格子
    /// 用于装备强化和精炼
    /// </summary>
    /// <param name="currentSlot"></param>
    /// <param name="targetSlot"></param>
    /// <returns></returns>
    private bool MoveToNpcDialog(EmptySlot currentSlot, EmptySlot targetSlot) {
        if (currentSlot == null || targetSlot == null || PlayerInventoryData == null) {
            // 空指针检查
            return false;
        }

        //如果拖拽的不是装备 直接返回
        if (!DragIsEquip(currentSlot)) {
            return false;
        }

        //如果目标格子有东西了
        if (targetSlot.InventorySlot.IsNotNull()) {
            //先把东西返回到背包
            Instance.AddItem(targetSlot.InventorySlot.item);
        }

        //如果拖拽上去  则销毁背包上的物品
        targetSlot.SetData(currentSlot.InventorySlot);
        Instance.RemoveItem(currentSlot.InventorySlot.item);

        return true;
    }

    /// <summary>
    /// 当前拖拽的格子是否是装备
    /// true 是装备 false 不是装备
    /// </summary>
    /// <param name="currentSlot"></param>
    /// <returns></returns>
    private bool DragIsEquip(EmptySlot currentSlot) {
        if (currentSlot.InventorySlot.item.inventoryItemTypeEnum == InventoryItemTypeEnum.Equip
            || currentSlot.InventorySlot.item.inventoryItemTypeEnum == InventoryItemTypeEnum.Rune
           ) {
            return true;
        }

        LogTools.LogGreen($"当前拖拽的不是装备!");
        return false;
    }


    private bool EquipmentMoveToIndexSlot(EmptySlot currentSlot, EmptySlot targetSlot) {

        if (currentSlot == null || targetSlot == null || PlayerInventoryData == null) {
            // 空指针检查
            return false;
        }

        //如果拖拽的不是装备 直接返回
        if (!DragIsEquip(currentSlot)) {
            return false;
        }

        CharacterEquipUIItem target = targetSlot.transform.parent.GetComponent<CharacterEquipUIItem>();
        //如果目标位置不是装备位置 直接返回
        if (target.IsNull()) {
            return false;
        }

        PlayerBaseInfoData playerBaseInfoData = GameDataManager.Instance.PlayerBaseInfoData;
        InventoryItem item = currentSlot.InventorySlot.item;

        //如果是戒指 则单独处理
        if (EquipTools.IsRing(item)) {
            if (target.equipPartTypeEnum == EquipPartTypeEnum.Ring1 || target.equipPartTypeEnum == EquipPartTypeEnum.Ring2) {
                return playerBaseInfoData.Equipment(item, target.equipPartTypeEnum, true);
            }
        }

        //如果是符文 单独处理
        if (EquipTools.IsRune(item)) {
            LogTools.LogGreen($"移动符文");
            return playerBaseInfoData.EquipmentRune(item, target.index);
        }

        //如果装备位置不一样 直接返回
        if (item.equipPartTypeEnum != target.equipPartTypeEnum) {
            LogTools.LogGreen($"装备位置不一样 !");
            return false;
        }


        return playerBaseInfoData.Equipment(item, target.equipPartTypeEnum, true);

    }

    /// <summary>
    /// 拖动到背包中的指定格子
    /// </summary>
    /// <param name="currentSlot"></param>
    /// <param name="targetSlot"></param>
    /// <returns></returns>
    public bool BackpackMoveToIndexSlot(EmptySlot currentSlot, EmptySlot targetSlot) {
        // if (currentSlot == null || targetSlot == null || playerDataInventory == null) {
        //     // 空指针检查
        //     return false;
        // }

        List<InventorySlot> container = PlayerInventoryData.GetContainerByItemType(currentSlot.InventorySlot.item.inventoryItemTypeEnum);
        if (container == null || currentSlot.index < 0 || currentSlot.index >= container.Count ||
            targetSlot.index < 0 || targetSlot.index >= container.Count) {
            //器边界检查
            return false;
        }

        //判断来源 如果是从装备栏拖拽过来的
        if (currentSlot.SlotPositionEnum == SlotPositionEnum.Equipment) {
            EquipPartTypeEnum equipPartTypeEnum = currentSlot.InventorySlot.item.equipPartTypeEnum;
            //如果拖拽的是戒指 则单独处理
            if (EquipTools.IsRing(currentSlot.InventorySlot.item)) {
                CharacterEquipUIItem equipUIItem = currentSlot.transform.parent.GetComponent<CharacterEquipUIItem>();
                equipPartTypeEnum = equipUIItem.equipPartTypeEnum;
            }

            return GameDataManager.Instance.PlayerBaseInfoData.SetEquipmentIsNull(equipPartTypeEnum);
        }

        //判断来源 如果是从符文栏拖拽过来的
        if (currentSlot.SlotPositionEnum == SlotPositionEnum.EquipRunes) {
            CharacterEquipUIItem equipUIItem = currentSlot.transform.parent.GetComponent<CharacterEquipUIItem>();
            return GameDataManager.Instance.PlayerBaseInfoData.SetRuneIsNull(equipUIItem.index);
        }

        InventorySlot currentInventorySlot = currentSlot.InventorySlot;
        InventorySlot targetInventorySlot = targetSlot.InventorySlot;

        // 如果目标格子有物品
        if (targetInventorySlot.IsNotNull()) {
            container[currentSlot.index] = targetInventorySlot;
            container[targetSlot.index] = currentInventorySlot;
            currentSlot.SetData(targetInventorySlot);
            targetSlot.SetData(currentInventorySlot);
        } else {
            // 如果目标格子没有物品
            container[currentSlot.index] = new InventorySlot();
            container[targetSlot.index] = currentInventorySlot;
            targetSlot.SetData(currentInventorySlot);
            currentSlot.Clear();
        }

        // 保存数据
        PlayerInventoryData.Save();
        return true;
    }


    /// <summary>
    /// 整理库存
    /// </summary>
    /// <param name="container"> 传入要被整理的容器 可以是背包 也可以是仓库</param>
    public void NeatenInventory(List<InventorySlot> container) {
        if (container.IsNull()) {
            return;
        }

        List<InventorySlot> inventorySlots = container.ToList();
        inventorySlots.Sort((a, b) => {
            if (a.IsNull() && b.IsNull()) {
                return 0;
            }

            if (a.IsNull()) {
                return 1;
            }

            if (b.IsNull()) {
                return -1;
            }

            return b.item.levelTypeEnum.CompareTo(a.item.levelTypeEnum);
        });

        for (int i = 0; i < container.Count; i++) {
            container[i] = inventorySlots[i];
        }

        PlayerInventoryData.Save();
    }

    /// <summary>
    /// 设置背包内所有物品的选择状态
    /// </summary>
    /// <param name="flag"></param>
    public void SetInventoryAllSelect(bool flag) {
        foreach (EmptySlot slot in InventoryAllSlots) {
            slot.SetSelect(flag);
        }
    }

    /// <summary>
    /// 分解背包内的装备
    /// </summary>
    /// <param name="item"></param>
    public void DecompositionItem(InventoryItem item) {

        ItemLevelTypeEnum levelTypeEnum = item.levelTypeEnum;
        MaterialInventoryItemSO giveMaterial = null;
        int giveMaterialNum = 0;
        switch (levelTypeEnum) {
            case ItemLevelTypeEnum.General:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_PuTong;
                giveMaterialNum = Random.Range(2, 5);
                break;
            case ItemLevelTypeEnum.Good:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_Good;
                giveMaterialNum = Random.Range(2, 5);
                break;
            case ItemLevelTypeEnum.Excellent:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_Excellent;
                giveMaterialNum = Random.Range(2, 5);
                break;
            case ItemLevelTypeEnum.Uncommon:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_Uncommon;
                giveMaterialNum = Random.Range(2, 5);
                break;
            case ItemLevelTypeEnum.Tale:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_Tale;
                giveMaterialNum = Random.Range(1, 3);
                break;
            case ItemLevelTypeEnum.Epic:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_Epic;
                giveMaterialNum = Random.Range(1, 3);
                break;
            case ItemLevelTypeEnum.DarkGold:
                giveMaterial = GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_Decomposition_DarkGold;
                giveMaterialNum = 1;
                break;
        }

        if (giveMaterial.IsNotNull()) {
            //添加到背包
            AddItem(giveMaterial, giveMaterialNum);
            //移除装备
            RemoveItem(item);
            MessageManager.ShowTips(($"分解[{item.GetItemName()}]成功,获得{giveMaterial.GetItemName()} ×{giveMaterialNum}"), true);
        }
    }
}