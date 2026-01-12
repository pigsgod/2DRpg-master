using System;
using System.Collections.Generic;
using System.IO;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei;
using XiaoBei.Tools;

[Serializable]
public abstract class BaseInventoryItemSO : ScriptableObject {
    // protected const string LEFT_VERTICAL_GROUP = "Split/Left";
    // protected const string STATS_BOX_GROUP = "Split/Left/Stats";
    // protected const string GENERAL_SETTINGS_VERTICAL_GROUP = "Split/Left/General Settings/Split/Right";

#if UNITY_EDITOR
    public void 添加到背包中() {
        if (Application.isPlaying) {
            FindObjectOfType<TestManager>().获取道具(this.id);
        } else {
            Debug.Log("请在运行时添加到背包中");
        }
    }
#endif

    protected const string 基础属性 = "基础属性";

    [BoxGroup(基础属性)]
    public string id;

    [BoxGroup(基础属性)]
    [LabelText("是否可用")]
    [InlineButton("GenerateRandomID", "生成ID")]
    [InlineButton("ReductionId", "撤销生成")]
    [InlineButton("添加到背包中", "添加到背包中")]
    public bool isEnable = false;

    [BoxGroup(基础属性)]
    [LabelText("全域掉落,如果为true 则任意怪物都有几率掉落")]
    public bool globalDrop = true;


    [PreviewField(100)]
    [BoxGroup(基础属性)]
    [LabelText("物品图标")]
    public Sprite itemIcon;

    [BoxGroup(基础属性)]
    [InlineButton("从文件名读取名称")]
    [LabelText("物品名称")]
    public string itemName;


    [BoxGroup(基础属性)]
    [EnumToggleButtons]
    [LabelText("物品类型")]
    public InventoryItemTypeEnum inventoryItemTypeEnum;

    [BoxGroup(基础属性)]
    [LabelText("使用等级")]
    public int useLevel;

    // [HideInInspector]
    [LabelText("物品等级")]
    [EnumToggleButtons]
    [BoxGroup(基础属性)]
    public ItemLevelTypeEnum levelTypeEnum = ItemLevelTypeEnum.General;

    [BoxGroup(基础属性)]
    [LabelText("允许堆叠")]
    public bool isStack = false;

    [BoxGroup(基础属性)]
    public int 卖出价格;

    [BoxGroup(基础属性)]
    [TextArea(5, 5)]
    public string itemDesc;

    private string currentId;

    public string GetItemName() {
        //如果是暗金装备 则不变色 使用特殊变色规则
        if (levelTypeEnum == ItemLevelTypeEnum.DarkGold) {
            return itemName;
        }

        Color nameColor = ItemParameterTools.GetItemNameColor(levelTypeEnum);
        return TextTools.TextColorToColor(itemName, nameColor);
    }


    protected virtual void Awake() { }

    // [Button("生成随机ID,请谨慎使用")]
    public void GenerateRandomID() {
#if UNITY_EDITOR
        // List<BaseItemScriptableObject> allItemSo = GetEditroAllBaseItem("Assets/Art/ScriptableObject_Data/Inventory");
        // int maxId = 0;
        // foreach (BaseItemScriptableObject item in allItemSo) {
        //     if (item.id > maxId) {
        //         maxId = item.id;
        //     }
        // }
        // if (maxId == this.id) {
        //     return;
        // }
        // maxId++;
        // this.id = maxId;
        // id = Random.Range(0, 999999999).ToString();

        if (currentId.IsNullOrEmpty()) {
            currentId = id;
        }

        id = Guid.NewGuid().ToString().Replace("-", "");
#endif

    }

    public void ReductionId() {
        if (currentId.IsNotNullAndEmpty()) {
            id = currentId;
        }
    }

    public void 从文件名读取名称() {
        string[] split = name.Split("_");
        itemName = split[2];
        id = split[0] + "_" + split[1];
    }


    /// <summary>
    ///     获取装备类型描述
    /// </summary>
    /// <returns></returns>
    public string GetItemTypeDesc() {
        string value = string.Empty;
        switch (inventoryItemTypeEnum) {
            case InventoryItemTypeEnum.Equip:
                value = "装备";
                break;
            case InventoryItemTypeEnum.Consumables:
                value = "消耗品";
                break;
            case InventoryItemTypeEnum.Materials:
                value = "材料";
                break;
            case InventoryItemTypeEnum.Quest:
                value = "任务";
                break;
        }

        return value;
    }


#if UNITY_EDITOR
    [Button("保存所有修改")]
    public void SaveNow() {
        this.Save();
        AssetDatabase.Refresh();
        LogTools.LogGreen(itemName + "保存成功");
    }
#endif
}