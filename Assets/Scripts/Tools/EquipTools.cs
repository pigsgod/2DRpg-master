using System.Collections.Generic;
using UnityEngine;
using XiaoBei.Enemy.Config;

namespace XiaoBei.Tools {

    public class EquipTools {

        /// <summary>
        /// 忽略锻造的词缀,如果装备附带对应词缀 则强化 和精炼 均对该词条不生效
        /// </summary>
        public static List<AttributeTermsEnum> ignoreForging = new() {
            // AttributeTermsEnum.ProjectilesNumber,
            // AttributeTermsEnum.ProjectilesPenetrationCount,
            AttributeTermsEnum.HolyLightExplosionSkillDamage,
            AttributeTermsEnum.HolyLightExplosionSkillRange,
            AttributeTermsEnum.HolyLightExplosionSkillCoolDown,
            AttributeTermsEnum.FlyingBladeDanceSkillDamage,
            AttributeTermsEnum.FlyingBladeDanceSkillCoolDown,
            AttributeTermsEnum.FlyingBladeDanceSkillRange,
            AttributeTermsEnum.BlackHoleSkillDamage,
            AttributeTermsEnum.BlackHoleSkillCoolDown,
            AttributeTermsEnum.BlackHoleSkillRange
        };


        public static InventoryItem CreateInventoryItem(BaseInventoryItemSO itemSO, int useLevel) {
            InventoryItem item = new();
            item.id = itemSO.id;
            item.itemName = itemSO.itemName;
            item.levelTypeEnum = itemSO.levelTypeEnum;
            item.inventoryItemTypeEnum = itemSO.inventoryItemTypeEnum;
            item.useLevel = useLevel;
            EquipmentInventoryItemSO equipItemSO = itemSO as EquipmentInventoryItemSO;
            if (equipItemSO != null) {
                item.equipPartTypeEnum = equipItemSO.equipPartTypeEnum;
                item.exteriorId = equipItemSO.exteriorId;
                if (itemSO.levelTypeEnum != ItemLevelTypeEnum.DarkGold) {
                    int randomAffixCount = GetRandomAffixCount();
                    item.levelTypeEnum = GetLevelType(randomAffixCount);
                }

                item.specialAttributeStructs = equipItemSO.specialAttributes;

                // ------ 根据装备部位获取基础属性和值 ------
                SetBasicAttributes(equipItemSO, useLevel, item);
                // 根据品级 设置装备额外附加属性
                SetExtraAttributes(equipItemSO, useLevel, item);
            }

            return item;
        }

        /// <summary>
        /// 根据品级设置装备额外的属性
        /// </summary>
        /// <param name="equipItemSO"></param>
        /// <param name="useLevel"></param>
        /// <param name="item"></param>
        private static void SetExtraAttributes(EquipmentInventoryItemSO equipItemSO, int useLevel, InventoryItem item) {
            // ------ 基础装备 ------

            int randomAffixCount = 0;
            switch (item.levelTypeEnum) {
                case ItemLevelTypeEnum.General:
                    randomAffixCount = 1;
                    break;
                case ItemLevelTypeEnum.Good:
                    randomAffixCount = 2;
                    break;
                case ItemLevelTypeEnum.Excellent:
                    randomAffixCount = 3;
                    break;
                case ItemLevelTypeEnum.Uncommon:
                    randomAffixCount = 4;
                    break;
                case ItemLevelTypeEnum.Tale:
                    randomAffixCount = 5;
                    break;
                case ItemLevelTypeEnum.Epic:
                    randomAffixCount = 6;
                    break;
                case ItemLevelTypeEnum.DarkGold:
                    randomAffixCount = 6;
                    break;
            }

            //从全部可以出现的词条列表中选取随机词条
            List<AdditionalAttributeStruct> extraBasicAttributes = GameGlobalConfigManager.Instance.GetRandomAttributes(randomAffixCount, GameGlobalConfigManager.GameConfigGlobalSo.RandomAllShowAttribute);
            extraBasicAttributes = SetExtraBasicAttributes(extraBasicAttributes, useLevel);
            //先赋予固定属性
            item.extraAttributes.AddRange(extraBasicAttributes);
        }

        private static void SetBasicAttributes(EquipmentInventoryItemSO equipItemSO, int useLevel, InventoryItem item) {
            // ------ 基础装备 ------
            List<AdditionalAttributeStruct> itemBasicAttributes = equipItemSO.basicAttributes;

            int randomAffixCount = 0;
            switch (item.levelTypeEnum) {
                case ItemLevelTypeEnum.General:
                    randomAffixCount = 1;
                    break;
                case ItemLevelTypeEnum.Good:
                    randomAffixCount = 2;
                    break;
                case ItemLevelTypeEnum.Excellent:
                    randomAffixCount = 3;
                    break;
                case ItemLevelTypeEnum.Uncommon:
                    randomAffixCount = 4;
                    break;
                case ItemLevelTypeEnum.Tale:
                    randomAffixCount = 5;
                    break;
                case ItemLevelTypeEnum.Epic:
                    randomAffixCount = 6;
                    break;
            }

            List<AdditionalAttributeStruct> extraBasicAttributes = GetExtraBasicAttributes(equipItemSO, randomAffixCount);
            extraBasicAttributes = SetExtraBasicAttributes(extraBasicAttributes, useLevel);
            //先赋予固定属性
            // itemBasicAttributes.AddRange(extraBasicAttributes);
            item.basicAttributes.AddRange(itemBasicAttributes);
            item.basicAttributes.AddRange(extraBasicAttributes);
        }

        /// <summary>
        /// 设置随机属性值
        /// </summary>
        /// <param name="additionalAttributes"></param>
        /// <param name="useLevel"></param>
        /// <returns></returns>
        private static List<AdditionalAttributeStruct> SetExtraBasicAttributes(List<AdditionalAttributeStruct> additionalAttributes, int useLevel) {
            List<AdditionalAttributeStruct> list = new();

            foreach (AdditionalAttributeStruct attribute in additionalAttributes) {
                AdditionalAttributeStruct additionalAttributeStruct = attribute;
                additionalAttributeStruct.value = Random.Range(1, 3) * Random.Range(useLevel - 1, useLevel + 2);
                if (additionalAttributeStruct.value <= 0) {
                    additionalAttributeStruct.value = 1;
                }

                list.Add(additionalAttributeStruct);
            }

            return list;
        }


        /// <summary>
        /// 根据装备类型不同获取装备词条
        /// </summary>
        /// <param name="equipItemSo"></param>
        /// <param name="randomAffixCount"></param>
        /// <returns></returns>
        private static List<AdditionalAttributeStruct> GetExtraBasicAttributes(EquipmentInventoryItemSO equipItemSo, int randomAffixCount) {
            GameGlobalConfigManager globalConfigManager = GameGlobalConfigManager.Instance;
            GameConfigGlobalSO globalSo = GameGlobalConfigManager.GameConfigGlobalSo;
            List<AdditionalAttributeStruct> resultList = new List<AdditionalAttributeStruct>();
            switch (equipItemSo.equipPartTypeEnum) {
                case EquipPartTypeEnum.Weapon:
                    switch (equipItemSo.weaponTypeEnum) {
                        case WeaponTypeEnum.Bow:
                            resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.BowShowAttribute);
                            break;
                        case WeaponTypeEnum.Guns:
                            resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.GunsShowAttribute);
                            break;
                        case WeaponTypeEnum.GreatSword:
                            resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.GreatSwordShowAttribute);
                            break;
                        case WeaponTypeEnum.StaffOfDharma:
                            resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.StaffOfDharmaShowAttribute);
                            break;
                    }

                    break;
                case EquipPartTypeEnum.Helmet:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.HelmetShowAttribute);
                    break;
                case EquipPartTypeEnum.Tops:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.TopsShowAttribute);
                    break;
                case EquipPartTypeEnum.Glove:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.GloveShowAttribute);
                    break;
                case EquipPartTypeEnum.Ring1:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.RingShowAttribute);
                    break;

                case EquipPartTypeEnum.Belt:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.BeltShowAttribute);
                    break;
                case EquipPartTypeEnum.Necklace:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.NecklaceShowAttribute);
                    break;
                case EquipPartTypeEnum.Shoes:
                    resultList = globalConfigManager.GetRandomAttributes(randomAffixCount, globalSo.ShoesShowAttribute);
                    break;
            }

            return resultList;
        }

        /// <summary>
        /// 获取随机词条数量
        /// </summary>
        /// <returns></returns>
        public static int GetRandomAffixCount() {
            // 定义权重数组
            int[] weights = { 1, 2, 3, 4, 5, 6 };
            float[] probabilities = { 0.1f, 0.2f, 0.3f, 0.2f, 0.15f, 0.05f };

            // 生成随机值
            float randomValue = Random.value;

            // 遍历概率数组,找到对应的权重值
            for (int i = 0; i < probabilities.Length; i++) {
                if (randomValue <= probabilities[i]) {
                    return weights[i];
                }

                randomValue -= probabilities[i];
            }

            // 如果前面的逻辑有问题,返回默认值
            return weights[0];
        }


        /// <summary>
        /// 根据词缀数量获取装备等级类型
        /// </summary>
        /// <param name="affixCount"></param>
        /// <returns></returns>
        public static ItemLevelTypeEnum GetLevelType(int affixCount) {
            switch (affixCount) {
                case 1:
                    return ItemLevelTypeEnum.General;
                case 2:
                    return ItemLevelTypeEnum.Good;
                case 3:
                    return ItemLevelTypeEnum.Excellent;
                case 4:
                    return ItemLevelTypeEnum.Uncommon;
                case 5:
                    return ItemLevelTypeEnum.Tale;
                case 6:
                    return ItemLevelTypeEnum.Epic;
                default:
                    return ItemLevelTypeEnum.General;
            }
        }

        /// <summary>
        ///     是否是装备 true 是 false 不是
        /// </summary>
        /// <returns></returns>
        public static bool IsEquip(InventoryItemTypeEnum inventoryItemTypeEnum) {
            return inventoryItemTypeEnum == InventoryItemTypeEnum.Equip;
        }

        /// <summary>
        /// 是否是戒指
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool IsRing(InventoryItem item) {
            return item.equipPartTypeEnum == EquipPartTypeEnum.Ring1 || item.equipPartTypeEnum == EquipPartTypeEnum.Ring2;
        }

        /// <summary>
        /// 是否是符文
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static bool IsRune(InventoryItem item) {
            return item.inventoryItemTypeEnum == InventoryItemTypeEnum.Rune;
        }

        /// <summary>
        /// 计算装备强化附加属性
        /// </summary>
        /// <param name="value"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public static int ComputationEquipIntensificationAttributes(int value, int level) {
            return (int)(value * (0.06 * level));
        }

        /// <summary>
        /// 计算装备强化附加属性 带忽略词缀判定
        /// </summary>
        /// <param name="additionalAttributeStruct"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public static int ComputationEquipIntensificationAttributes(AdditionalAttributeStruct additionalAttributeStruct, int level) {
            if (ignoreForging.Contains(additionalAttributeStruct.valueEnum)) {
                return 0;
            }

            return ComputationEquipIntensificationAttributes(additionalAttributeStruct.value, level);
        }


        /// <summary>
        /// 填充特殊属性字符串
        /// </summary>
        /// <param name="str"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static string SpecialAttributeFormatString(string str, List<SpecialAttributeParameter> parameters) {
            for (int i = 0; i < parameters.Count; i++) {
                SpecialAttributeParameter param = parameters[i];
                string value = param.percentage ? $"{param.value}%" : param.value.ToString();
                str = str.Replace($"{{{i}}}", value);
            }

            return str;
        }


    }

}