using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using Enemy.Quest;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;
using XiaoBei;
using XiaoBei.Enemy.Config;
using XiaoBei.Entity.Player;
using YooAsset;

public class TestManager : MonoBehaviour {

    private int index = 1;

    [Button]
    public void 弹出Tips(TipsType tipsType) {
        MessageManager.ShowTips("测试Tips消息  " + index, true, tipsType);
        index++;
    }

    [Button]
    public void 弹出对话框() {
        MessageManager.OpenMessageBox("是否确认强化装备?强化装备有可能导致装备损坏\r\n还请三思而后行", "确定",
            () => { LogTools.LogGreen("点击了确定"); }, "取消",
            () => { LogTools.LogGreen("点击了取消"); });
    }

    [Button]
    public void 获取道具(string itemId, int amount = 1) {
        InventoryManager.Instance.AddItem(new InventoryItem(ItemDataBaseManager.Instance.GetItemById(itemId),Random.Range(1,15)), amount);
        MessageManager.ShowTips("添加道具成功");
    }

    [Button]
    public void 存储任务() {
        PlayerQuestData questData = GameDataManager.Instance.PlayerQuestData;
        questData.PlayerQuestItems.Add(new PlayerQuestItem() {
            questId = "quest_1",
            questState = QuestState.Active
            // questEventCount = 1
        });
        questData.Save();
        LogTools.LogGreen($"quest save success!");
    }

    [Button]
    public void 释放技能(int skillId, Vector2 position) {

        GameLayerController.Instance.PlayerController.UseSkill(skillId, position);

    }

    [Button]
    public void 清理背包(InventoryItemTypeEnum type = InventoryItemTypeEnum.Equip) {
        List<InventorySlot> container = null;
        if (type == InventoryItemTypeEnum.Equip) {
            container = GameDataManager.Instance.PlayerInventoryData.EquipContainer;
        }

        if (type == InventoryItemTypeEnum.Consumables) {
            container = GameDataManager.Instance.PlayerInventoryData.ConsumablesContainer;
        }

        if (type == InventoryItemTypeEnum.Materials) {
            container = GameDataManager.Instance.PlayerInventoryData.MaterialsContainer;
        }

        if (type == InventoryItemTypeEnum.Quest) {
            container = GameDataManager.Instance.PlayerInventoryData.QuestContainer;
        }

        if (type == InventoryItemTypeEnum.Rune) {
            container = GameDataManager.Instance.PlayerInventoryData.RuneContainer;
        }

        for (int i = 0; i < container.Count; i++) {
            container[i] = new InventorySlot();
        }

        LogTools.Log($"清理背包完成");
    }

    [Button]
    public void 获取任务材料() {
        // List<InventorySlot> equipContainer = GameDataManager.Instance.PlayerInventoryData.EquipContainer;
        //
        // for (var i = 0; i < equipContainer.Length; i++) {
        //     equipContainer[i] = null;
        // }
        //
        // InventoryManager.Instance.inventoryDatabaseAllObject.itemObjects.ForEach(e => { InventoryManager.Instance.AddItem(new InventoryItem(e)); });
        InventoryManager.Instance.AddItem(new InventoryItem(ItemDataBaseManager.Instance.GetItemById("Materials_1")), 1);
        InventoryManager.Instance.AddItem(new InventoryItem(ItemDataBaseManager.Instance.GetItemById("Materials_2")), 1);
    }


    [Button]
    public void 获取所有物品到背包() {
        List<InventorySlot> equipContainer = GameDataManager.Instance.PlayerInventoryData.EquipContainer;

        for (int i = 0; i < equipContainer.Count; i++) {
            equipContainer[i] = new InventorySlot();
        }

        ItemDataBaseManager.Instance.inventoryDatabaseAllSo.list.ForEach(e => { InventoryManager.Instance.AddItem(new InventoryItem(e)); });
    }


    // [Button]
    // public void 随机更换装备() {
    // GameLayerController.Instance.PlayerController.character.Randomize();
    // }

    [Button]
    public void 打开背包面板() {
        UIKit.OpenPanel<InventoryPanel>();
    }


    [Button]
    public void 随机获取一个指定部位的装备(EquipPartTypeEnum equipPartTypeEnum = EquipPartTypeEnum.Weapon) {
        List<EquipmentInventoryItemSO> equipmentItemObjects = ItemDataBaseManager.Instance.GetEquipmentItemObjects();
        List<EquipmentInventoryItemSO> itemObjects = equipmentItemObjects.Where(e => e.equipPartTypeEnum == equipPartTypeEnum).ToList();
        EquipmentInventoryItemSO randomInventoryItem = itemObjects.GetRandomItem();
        InventoryManager.Instance.AddItem(randomInventoryItem);
    }

    [Button]
    public void 随机添加金币和钻石() {
        GameDataManager.Coin(Random.Range(100, 100000));
        GameDataManager.Gem(Random.Range(100, 100000));
    }

    [Button]
    public void 随机获取怪物() {
        GameObject enemyPrefab = EnemyManager.Instance.GetRandomNormalEnemyPrefab(100, Vector2.zero);
    }

    [Button]
    public void 创建全部怪物() {
        List<GameObject> gameObjects = EnemyManager.Instance.GetAllNormalEnemys();

    }


    [Button]
    public void 添加经验值(int value) {
        GameDataManager.Instance.PlayerBaseInfoData.currentExp.Value += value;
    }


    [Button]
    public void 在当前位置创建怪物(string enemyId) {
        Vector2 startPosition = Vector2.zero;
        // if (startPosition==Vector2.zero) {
        //     startPosition = GameLayerController.Instance.PlayerController.transform.position;
        // }

        if (enemyId.IsNullOrEmpty()) {
            enemyId = "Enemy_1";
        }

        EnemyManager.Instance.CreateNormalEnemyById(100, enemyId, startPosition);
    }


}