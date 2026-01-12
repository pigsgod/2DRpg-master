using System.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei;

public class ItemParameterTools {


    /// <summary>
    ///     判断 物品是否是装备
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public static bool ItemIsEquip(InventoryItem item) {
        bool hasEquip = false;
        switch (item.equipPartTypeEnum) {
            case EquipPartTypeEnum.Weapon:
            case EquipPartTypeEnum.Helmet:
            case EquipPartTypeEnum.Tops:
            case EquipPartTypeEnum.Glove:
            case EquipPartTypeEnum.Ring1:
            case EquipPartTypeEnum.Ring2:
            case EquipPartTypeEnum.Belt:
            case EquipPartTypeEnum.Necklace:
            case EquipPartTypeEnum.Shoes:
                hasEquip = true;
                break;
            default:
                hasEquip = false;
                break;
        }

        return hasEquip;
    }


    /// <summary>
    ///     根据物品词缀等级 获取物品显示名称
    /// </summary>
    /// <param name="levelTypeEnum"></param>
    /// <returns></returns>
    public static Color GetItemNameColor(ItemLevelTypeEnum levelTypeEnum) {
        Color color = Color.black;

        switch (levelTypeEnum) {
            case ItemLevelTypeEnum.General:
                color = Color.white;
                break;
            case ItemLevelTypeEnum.Good:
                color = Color.green;
                break;
            case ItemLevelTypeEnum.Excellent:
                color = Color.blue;
                break;
            case ItemLevelTypeEnum.Uncommon:
                color = Color.magenta;
                break;
            case ItemLevelTypeEnum.Tale:
                color = Color.yellow;
                break;
            case ItemLevelTypeEnum.Epic:
                color = Color.red;
                break;
            default:
                color = Color.white;
                break;
        }

        return color;
    }


    public static string GetItemLevelTypeDesc(ItemLevelTypeEnum levelTypeEnum) {
        string desc = string.Empty;

        switch (levelTypeEnum) {
            case ItemLevelTypeEnum.General:
                desc = "普通的";
                break;
            case ItemLevelTypeEnum.Good:
                desc = "精良的";
                break;
            case ItemLevelTypeEnum.Excellent:
                desc = "卓越的";
                break;
            case ItemLevelTypeEnum.Uncommon:
                desc = "稀有的";
                break;
            case ItemLevelTypeEnum.Tale:
                desc = "传奇的";
                break;
            case ItemLevelTypeEnum.Epic:
                desc = "史诗的";
                break;
            default:
                desc = string.Empty;
                break;
        }

        return desc;
    }


    /// <summary>
    ///     根据附加属性枚举名称获取附加属性名称
    /// </summary>
    /// <param name="additionalAttributesEnum"></param>
    /// <returns></returns>
    public static string GetAdditionalAttributesName(AttributeTermsEnum additionalAttributesEnum) {
        string attributesName = string.Empty;
        //获取 反射获取  additionalAttributesEnum LabelText   对应的属性名称


        // 使用反射获取枚举值的字段信息
        FieldInfo fieldInfo = additionalAttributesEnum.GetType().GetField(additionalAttributesEnum.ToString());
        // 获取字段上的 LabelText 特性
        LabelTextAttribute labelTextAttribute = fieldInfo.GetCustomAttribute<LabelTextAttribute>();
        // 如果存在 LabelText 特性，则获取其值
        if (labelTextAttribute != null) {
            attributesName = labelTextAttribute.Text;
        }

        return attributesName;
        // switch (additionalAttributesEnum) {
        //     case AttributeTermsEnum.MaxHp:
        //         attributesName = "生命值上限";
        //         break;
        //     case AttributeTermsEnum.HpRegenPerSecond:
        //         attributesName = "每秒生命值回复";
        //         break;
        //     case AttributeTermsEnum.Strength:
        //         attributesName = "力量";
        //         break;
        //     case AttributeTermsEnum.Agility:
        //         attributesName = "敏捷";
        //         break;
        //     case AttributeTermsEnum.Intelligence:
        //         attributesName = "智力";
        //         break;
        //     case AttributeTermsEnum.MaxMp:
        //         attributesName = "魔力值上限";
        //         break;
        //     case AttributeTermsEnum.MpRegenPerSecond:
        //         attributesName = "每秒魔力值回复";
        //         break;
        //     case AttributeTermsEnum.PhysicalAttack:
        //         attributesName = "物理攻击力";
        //         break;
        //     case AttributeTermsEnum.MagicAttack:
        //         attributesName = "法术攻击力";
        //         break;
        //     case AttributeTermsEnum.PhysicalVamp:
        //         attributesName = "物理吸血";
        //         break;
        //     case AttributeTermsEnum.MagicVamp:
        //         attributesName = "法术吸血";
        //         break;
        //     case AttributeTermsEnum.Defense:
        //         attributesName = "防御力";
        //         break;
        //     case AttributeTermsEnum.PhysicalCritChance:
        //         attributesName = "物理暴击几率";
        //         break;
        //     case AttributeTermsEnum.PhysicalCritDamage:
        //         attributesName = "物理暴击伤害";
        //         break;
        //     case AttributeTermsEnum.MagicCritChance:
        //         attributesName = "魔法暴击几率";
        //         break;
        //     case AttributeTermsEnum.MagicCritDamage:
        //         attributesName = "魔法暴击伤害";
        //         break;
        //     case AttributeTermsEnum.AttackSpeed:
        //         attributesName = "攻击速度";
        //         break;
        //     case AttributeTermsEnum.MoveSpeed:
        //         attributesName = "移动速度";
        //         break;
        //     default:
        //         attributesName = string.Empty;
        //         break;
        // }
        // return attributesName;
    }

    /// <summary>
    ///     根据物品类型获取物品类型名称
    /// </summary>
    /// <param name="inventoryItemTypeEnum"></param>
    /// <returns></returns>
    public static string GetItemTypeName(InventoryItemTypeEnum inventoryItemTypeEnum) {
        switch (inventoryItemTypeEnum) {
            case InventoryItemTypeEnum.Equip:
                return "装备";
            case InventoryItemTypeEnum.Consumables:
                return "消耗品";
            case InventoryItemTypeEnum.Materials:
                return "材料";
            case InventoryItemTypeEnum.Quest:
                return "任务";
            default:
                return string.Empty;
        }

    }

    public static string GetEquipPartName(EquipPartTypeEnum equipPartTypeEnum) {
        switch (equipPartTypeEnum) {
            case EquipPartTypeEnum.Weapon:
                return "武器";
            case EquipPartTypeEnum.Helmet:
                return "头盔";
            case EquipPartTypeEnum.Tops:
                return "上衣";
            case EquipPartTypeEnum.Glove:
                return "手套";
            case EquipPartTypeEnum.Ring1:
            case EquipPartTypeEnum.Ring2:
                return "戒指";
            case EquipPartTypeEnum.Belt:
                return "腰带";
            case EquipPartTypeEnum.Necklace:
                return "项链";
            case EquipPartTypeEnum.Shoes:
                return "鞋子";
            default:
                return string.Empty;
        }
    }

    /// <summary>
    ///     判断当前词条属性是否应该已百分比的形式进行显示
    /// </summary>
    /// <param name="attributesEnum"></param>
    /// <returns></returns>
    public static bool IsAttributesEnumIsPercent(AttributeTermsEnum attributesEnum) {
        bool isPercent = false;
        switch (attributesEnum) {
            case AttributeTermsEnum.PhysicalCritChance:
            case AttributeTermsEnum.PhysicalCritDamage:
            case AttributeTermsEnum.MagicCritChance:
            case AttributeTermsEnum.MagicCritDamage:
            case AttributeTermsEnum.AttackSpeed:
            case AttributeTermsEnum.MoveSpeed:
                isPercent = true;
                break;
        }

        return isPercent;
    }
}