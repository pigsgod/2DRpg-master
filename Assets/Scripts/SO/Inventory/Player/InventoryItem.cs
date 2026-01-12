using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei.Tools;
using Random = UnityEngine.Random;

namespace XiaoBei {

    [Serializable]
    public class InventoryItem {

        public string id;

        public string itemName;

        //物品类型
        public InventoryItemTypeEnum inventoryItemTypeEnum;

        //装备部位
        public EquipPartTypeEnum equipPartTypeEnum;

        //装备等级类型
        public ItemLevelTypeEnum levelTypeEnum;

        /// <summary>
        /// 基础附加属性
        /// </summary>
        public List<AdditionalAttributeStruct> basicAttributes = new();

        /// <summary>
        /// 装备附加的额外词条属性
        /// </summary>
        public List<AdditionalAttributeStruct> extraAttributes = new();

        /// <summary>
        /// 装备附加的额外 特殊属性
        /// </summary>
        public List<SpecialAttributeStruct> specialAttributeStructs = new();

        public string exteriorId;

        /// <summary>
        /// 可用等级 0 为不限制
        /// </summary>
        public int useLevel;

        /// <summary>
        /// 强化等级
        /// </summary>
        public int intensificationLevel = 0;

        /// <summary>
        /// 精炼等级
        /// </summary>
        public int refiningLevel = 0;


        public InventoryItem() { }

        public InventoryItem(BaseInventoryItemSO inventoryItemObject,int useLevel = 0) {
            InventoryItem item = EquipTools.CreateInventoryItem(inventoryItemObject,useLevel);
            id = item.id;
            itemName = item.itemName;
            inventoryItemTypeEnum = item.inventoryItemTypeEnum;
            equipPartTypeEnum = item.equipPartTypeEnum;
            levelTypeEnum = item.levelTypeEnum;
            basicAttributes = item.basicAttributes;
            extraAttributes = item.extraAttributes;
            specialAttributeStructs = item.specialAttributeStructs;
            exteriorId = item.exteriorId;
        }


        public string GetItemName() {
            //如果是暗金装备 则不变色 使用特殊变色规则
            if (levelTypeEnum == ItemLevelTypeEnum.DarkGold) {
                return itemName;
            }

            Color nameColor = ItemParameterTools.GetItemNameColor(levelTypeEnum);
            return TextTools.TextColorToColor(itemName, nameColor);
        }


        /// <summary>
        ///     获取单件装备的预估装备分数
        /// </summary>
        /// <returns></returns>
        public int GetEquipAssessScore() {
            if (EquipTools.IsEquip(inventoryItemTypeEnum)) {
                // EquipmentItemObject item = InventoryManager.Instance.GetItemById(id) as EquipmentItemObject;
                // int itemHp = item.HP;
                // int itemLifeRecovery = item.LifeRecovery;
                // int itemAtk = item.ATK;
                // int itemSuckBlood = item.SuckBlood;
                // int itemDef = item.DEF;
                // int itemPickRange = item.PickRange;
                // int itemCriticalChance = item.CriticalChance;
                // int itemCriticalHitDamage = item.CriticalHitDamage;
                // int itemMovementSpeed = item.MovementSpeed;
                // int itemExtraExp = item.ExtraExp;
                // int totalValue = itemHp +itemLifeRecovery +itemAtk +itemSuckBlood +itemDef +
                //                  itemPickRange +itemCriticalChance +itemCriticalHitDamage +itemMovementSpeed +itemExtraExp;
                // return totalValue;


            }

            return 0;
        }
    }


}