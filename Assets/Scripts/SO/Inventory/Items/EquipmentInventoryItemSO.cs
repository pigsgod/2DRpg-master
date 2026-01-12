using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace XiaoBei {

    /// <summary>
    ///     装备
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "游戏配置/库存系统/创建物品/装备")]
    public class EquipmentInventoryItemSO : BaseInventoryItemSO {


        [BoxGroup(基础属性)]
        [EnumToggleButtons]
        [LabelText("装备类型")]
        public EquipPartTypeEnum equipPartTypeEnum = EquipPartTypeEnum.Weapon;

        [BoxGroup(基础属性)]
        [EnumToggleButtons]
        [LabelText("武器类型")]
        [ShowIf("equipPartTypeEnum", EquipPartTypeEnum.Weapon)]
        public WeaponTypeEnum weaponTypeEnum;

        [BoxGroup(基础属性)]
        [LabelText("固定附加属性")]
        public List<AdditionalAttributeStruct> basicAttributes = new();

        [BoxGroup(基础属性)]
        [LabelText("特殊属性")]
        public List<SpecialAttributeStruct> specialAttributes = new();

        [BoxGroup(基础属性)]
        [LabelText("外观id")]
        public string exteriorId;


        protected override void Awake() {
            base.Awake();
            inventoryItemTypeEnum = InventoryItemTypeEnum.Equip;
        }
    }

}