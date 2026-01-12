using System.Collections.Generic;
using QFramework;
using TalentTree;
using UnityEngine;
using XiaoBei.TalentTree;
using XiaoBei.Tools;

namespace XiaoBei.Entity.Player {

    public class PlayerAttributesData {

        /// <summary>
        ///     玩家固定属性 由装备 天赋树 所带来的
        /// </summary>
        private Dictionary<AttributeTermsEnum, AdditionalAttributeStruct> playerAttribute = new();

        /// <summary>
        ///     玩家临时游戏内的属性 由 技能选择带来的
        /// </summary>
        private Dictionary<AttributeTermsEnum, AdditionalAttributeStruct> tempPlayerAttributesDict = new();


        private PlayerBaseInfoData playerBaseInfoData => GameDataManager.Instance.PlayerBaseInfoData;

        /// <summary>
        ///     获取指定属性加成
        /// </summary>
        /// <param name="attributesEnum"> 属性枚举 </param>
        /// <param name="isWhole"> 是否获取全部属性 true 获取全部 附带临时属性  false 获取 固定属性 </param>
        /// <returns></returns>
        public AdditionalAttributeStruct GetPlayerAttribute(AttributeTermsEnum attributesEnum, bool isWhole = true) {
            AdditionalAttributeStruct attributeStruct = new();
            attributeStruct.valueEnum = attributesEnum;
            if (this.playerAttribute.TryGetValue(attributesEnum, out AdditionalAttributeStruct playerAttribute)) {
                attributeStruct.value += playerAttribute.value;
                attributeStruct.isPercentage = playerAttribute.isPercentage;
            }

            if (isWhole) {
                if (tempPlayerAttributesDict.TryGetValue(attributesEnum, out AdditionalAttributeStruct tempAttribute)) {
                    attributeStruct.value += tempAttribute.value;
                    attributeStruct.isPercentage = tempAttribute.isPercentage;
                }
            }

            return attributeStruct;
        }


        /// <summary>
        ///     添加临时属性
        /// </summary>
        /// <param name="attributeTermsEnum"> 属性枚举 </param>
        /// <param name="value">属性值</param>
        /// <param name="isPercentage"> 是否是百分比 true 是 false 否</param>
        public void AddTempAttributes(AttributeTermsEnum attributeTermsEnum, int value, bool isPercentage = false) {
            // 检查属性是否已存在于字典中
            if (tempPlayerAttributesDict.TryGetValue(attributeTermsEnum, out AdditionalAttributeStruct attribute)) {
                // 如果存在，更新属性值和百分比标志
                attribute.value += value;
                // attribute.isPercentage = isPercentage;
                // 更新字典中的属性
                tempPlayerAttributesDict[attributeTermsEnum] = attribute;
            } else {
                // 如果不存在，直接添加新属性到字典中
                tempPlayerAttributesDict.Add(attributeTermsEnum, new AdditionalAttributeStruct() {
                    valueEnum = attributeTermsEnum,
                    value = value,
                    isPercentage = isPercentage
                });
            }
        }

        /// <summary>
        ///     清除临时属性
        /// </summary>
        public void ClearTempAttributes() {
            tempPlayerAttributesDict.Clear();
        }


        /// <summary>
        ///     更新角色属性
        /// </summary>
        public void RefreshPlayerAttributes() {

            List<InventoryItem> allEquips = playerBaseInfoData.GetAllEquip();
            playerAttribute.Clear();
            // 获取所有装备然后计算每一件装备所附带的属性
            AddBasicsAdditionalAttribute();
            foreach (InventoryItem item in allEquips) {
                //计算装备所附加的属性 包含强化属性
                CalculateAdditionalAffixes(item);
            }

            foreach (InventoryItem rune in playerBaseInfoData.Runes) {
                //计算符文附加的属性
                CalculateRuneAttribute(rune);
            }

            //计算天赋树给玩家带来的增益
            CalculateTalentTreeAttribute();

            EnumEventSystem.Global.Send(UIEventEnum.RefreshPlayerAttributes);
        }

        /// <summary>
        /// 计算天赋树给玩家带来的增益
        /// </summary>
        private void CalculateTalentTreeAttribute() {
            List<PlayerTalentTreeItem> treeItems = GameDataManager.Instance.PlayerTalentTreeData.talentTreeItems;
            if (treeItems.IsNullOrEmpty()) {
                return;
            }

            foreach (PlayerTalentTreeItem talentTreeItem in treeItems) {
                if (talentTreeItem.level <= 0) {
                    continue;
                }

                TalentItemConfig itemConfig = TalentTreeManager.Instance.GetTalentNodeByNodeId(talentTreeItem.nodeId).talentItemConfig;
                if (itemConfig.basicAttributes.IsNullOrEmpty()) {
                    continue;
                }

                List<AdditionalAttributeStruct> basicAttributes = new();
                foreach (AdditionalAttributeStruct attribute in itemConfig.basicAttributes) {
                    basicAttributes.Add(new AdditionalAttributeStruct() {
                        valueEnum = attribute.valueEnum,
                        value = attribute.value * talentTreeItem.level,
                        isPercentage = attribute.isPercentage
                    });
                }

                if (basicAttributes.IsNotNullAndEmpty()) {
                    CalculateAdditionalAffixes(basicAttributes);
                }
            }
        }


        /// <summary>
        ///     计算符文所附加的属性
        /// </summary>
        /// <param name="item"></param>
        private void CalculateRuneAttribute(InventoryItem item) {
            if (item.IsNull() || item.id.IsNullOrEmpty()) {
                return;
            }

            int intensificationLevel = item.intensificationLevel;
            int refiningLevel = item.refiningLevel;

            RuneInventoryItemSO itemSo = ItemDataBaseManager.Instance.GetItemById(item.id) as RuneInventoryItemSO;
            if (itemSo.basicAttributes.IsNotNullAndEmpty()) {
                //基础属性
                List<AdditionalAttributeStruct> basicAttributes = new();
                foreach (AdditionalAttributeStruct e in itemSo.basicAttributes) {
                    AdditionalAttributeStruct tempAttributeStruct = e;
                    tempAttributeStruct.value = e.value + EquipTools.ComputationEquipIntensificationAttributes(e, intensificationLevel);
                    basicAttributes.Add(tempAttributeStruct);
                }

                CalculateAdditionalAffixes(basicAttributes);
            }

            if (item.extraAttributes.IsNotNullAndEmpty()) {
                //额外属性
                List<AdditionalAttributeStruct> equipAdditionalAttributes = new();
                foreach (AdditionalAttributeStruct e in item.extraAttributes) {
                    AdditionalAttributeStruct tempAttributeStruct = e;
                    tempAttributeStruct.value = e.value + EquipTools.ComputationEquipIntensificationAttributes(e, refiningLevel);
                    equipAdditionalAttributes.Add(tempAttributeStruct);
                }

                CalculateAdditionalAffixes(equipAdditionalAttributes);
            }

        }


        /// <summary>
        ///     计算装备附加属性 包含装备的强化等级 , 精炼等级
        /// </summary>
        /// <param name="item"></param>
        private void CalculateAdditionalAffixes(InventoryItem item) {
            if (item.IsNull() || item.id.IsNullOrEmpty()) {
                return;
            }


            //如果穿戴了魔戒
            if (item.id.Equals(GameGlobalConfigManager.ItemIdConfigGlobalSo.Ring_MoJie.id)) {
                InventoryItem ring1 = playerBaseInfoData.Ring1;
                InventoryItem ring2 = playerBaseInfoData.Ring2;
                //判断当前是哪个戒指孔位
                if (ring1.IsNotNull()) {
                    if (ring1.id.Equals(GameGlobalConfigManager.ItemIdConfigGlobalSo.Ring_MoJie.id)) {
                        item = ring2;
                    }
                }

                if (ring2.IsNotNull()) {
                    if (ring2.id.Equals(GameGlobalConfigManager.ItemIdConfigGlobalSo.Ring_MoJie.id)) {
                        item = ring1;
                    }
                }

                if (item.IsNull()) {
                    return;
                }
            }

            int intensificationLevel = item.intensificationLevel;
            int refiningLevel = item.refiningLevel;

            // EquipmentInventoryItemSO equipmentInventoryItemSo = ItemDataBaseManager.Instance.GetItemById(item.id) as EquipmentInventoryItemSO;
            //基础属性 白字
            if (item.basicAttributes.IsNotNullAndEmpty()) {
                List<AdditionalAttributeStruct> basicAttributes = new();
                foreach (AdditionalAttributeStruct e in item.basicAttributes) {
                    AdditionalAttributeStruct tempAttributeStruct = e;
                    tempAttributeStruct.value = e.value + EquipTools.ComputationEquipIntensificationAttributes(e, intensificationLevel);
                    basicAttributes.Add(tempAttributeStruct);
                }

                CalculateAdditionalAffixes(basicAttributes);
            }

            //额外属性 绿字
            if (item.extraAttributes.IsNotNullAndEmpty()) {
                List<AdditionalAttributeStruct> equipAdditionalAttributes = new();
                foreach (AdditionalAttributeStruct e in item.extraAttributes) {
                    AdditionalAttributeStruct tempAttributeStruct = e;
                    tempAttributeStruct.value = e.value + EquipTools.ComputationEquipIntensificationAttributes(e, refiningLevel);
                    equipAdditionalAttributes.Add(tempAttributeStruct);
                }

                CalculateAdditionalAffixes(equipAdditionalAttributes);
            }


            //特殊属性
            if (item.specialAttributeStructs.IsNotNullAndEmpty()) {
                CalculateSpecialAttribute(item.specialAttributeStructs);
            }

        }

        /// <summary>
        /// 计算装备上的 特殊属性
        /// </summary>
        /// <param name="_specialAttributeStructs"></param>
        private void CalculateSpecialAttribute(List<SpecialAttributeStruct> _specialAttributeStructs) {
            foreach (SpecialAttributeStruct specialAttribute in _specialAttributeStructs) {
                if (specialAttribute.valueEnum == SpecialAttributeTermsEnum.SpecialId_3) {
                    AddToPlayerAttributes(AttributeTermsEnum.AttackSpeed, specialAttribute.specialAttributeParameters[0].value,specialAttribute.specialAttributeParameters[0].percentage);
                    AddToPlayerAttributes(AttributeTermsEnum.MoveSpeed, specialAttribute.specialAttributeParameters[0].value,specialAttribute.specialAttributeParameters[0].percentage);
                }

            }

        }

        /// <summary>
        ///     计算装备属性
        ///     计算方式  list <装备词条>
        /// </summary>
        /// <param name="affixes"> 要计算的词条 </param>
        private void CalculateAdditionalAffixes(List<AdditionalAttributeStruct> affixes) {
            if (affixes.IsNullOrEmpty()) {
                return;
            }

            foreach (AdditionalAttributeStruct attribute in affixes) {
                AddToPlayerAttributes(attribute.valueEnum, attribute.value, attribute.isPercentage);
            }

        }

        /// <summary>
        /// 添加属性到玩家信息
        /// </summary>
        /// <param name="valueEnum"> 属性字段</param>
        /// <param name="value"> 值</param>
        /// <param name="isPercentage"> 值是否是百分比</param>
        private void AddToPlayerAttributes(AttributeTermsEnum valueEnum, int value, bool isPercentage = false) {
            int tempValue = value;
            if (isPercentage) {
                AdditionalAttributeStruct additionalAttributeStruct = GetPlayerAttribute(valueEnum, false);
                tempValue = (int)((value / 100f) * additionalAttributeStruct.value);
            }

            if (playerAttribute.ContainsKey(valueEnum)) {
                AdditionalAttributeStruct attributeStructEntity = playerAttribute[valueEnum];
                attributeStructEntity.value += value;
                playerAttribute[valueEnum] = attributeStructEntity;
            } else {
                playerAttribute.Add(valueEnum, new AdditionalAttributeStruct() {
                    valueEnum = valueEnum,
                    value = value
                });
            }
        }


        /// <summary>
        ///     添加用户基础属性
        /// </summary>
        public void AddBasicsAdditionalAttribute() {
            List<AdditionalAttributeStruct> basicAttributes = new();

            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.MaxHp,
                value = 100
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.MaxMp,
                value = 100
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.Defense,
                value = 5
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.Strength,
                value = 5
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.Agility,
                value = 5
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.Intelligence,
                value = 5
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.AttackSpeed,
                value = 100
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.MoveSpeed,
                value = 100
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.PhysicalCritDamage,
                value = 200
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.MagicCritDamage,
                value = 200
            });

            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.PhysicalAttack,
                value = 5
            });

            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.MagicAttack,
                value = 5
            });

            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.ProjectilesPenetrationCount,
                value = 1
            });
            basicAttributes.Add(new AdditionalAttributeStruct() {
                valueEnum = AttributeTermsEnum.ProjectilesNumber,
                value = 1
            });
            CalculateAdditionalAffixes(basicAttributes);
        }


        /// <summary>
        ///     获取物理攻击伤害 并且计算暴击
        /// </summary>
        /// <returns> 伤害,是否暴击 </returns>
        public (int, bool) GetPhysicalDamage() {
            int physicalAttack = GetPlayerAttribute(AttributeTermsEnum.PhysicalAttack).value;
            //物理暴击率
            int physicalCritChance = GetPlayerAttribute(AttributeTermsEnum.PhysicalCritChance).value;
            //判断是否暴击
            bool isCrit = Random.Range(0, 100) < physicalCritChance;
            //暴击伤害
            int physicalCritDamage = GetPlayerAttribute(AttributeTermsEnum.PhysicalCritDamage).value;
            float physicalCritDamageFloat = physicalCritDamage / 100f;
            //如果暴击 则 物理攻击力 * 暴击伤害
            int damage = (int)(isCrit ? physicalAttack * physicalCritDamageFloat : physicalAttack);

            //随机生成 0.8 ~ 1.2 之间的数字作为伤害系数
            float damageCoefficient = Random.Range(0.95f, 1.05f);
            damage = (int)(damage * damageCoefficient);

            if (damage < -1) {
                damage = int.MaxValue;
            }

            // LogTools.LogGreen($"造成伤害:{damage}");
            // if (isCrit) {
            //     LogTools.LogYellow("暴击了,造成伤害:" + damage);
            // } else {
            //     LogTools.Log("没暴击,造成伤害" + damage);
            // }

            return (damage, isCrit);
        }

        /// <summary>
        ///     获取魔法攻击伤害
        /// </summary>
        /// <returns> 伤害值,是否暴击</returns>
        public (int, bool) GetMagicAttackDamage() {
            int physicalAttack = GetPlayerAttribute(AttributeTermsEnum.MagicAttack).value;
            //魔法暴击率
            int physicalCritChance = GetPlayerAttribute(AttributeTermsEnum.MagicCritChance).value;
            //判断是否暴击
            bool isCrit = Random.Range(0, 100) < physicalCritChance;
            //暴击伤害
            int physicalCritDamage = GetPlayerAttribute(AttributeTermsEnum.MagicCritDamage).value;
            float physicalCritDamageFloat = physicalCritDamage / 100f;
            //如果暴击 则 攻击力 * 暴击伤害
            int damage = (int)(isCrit ? physicalAttack * physicalCritDamageFloat : physicalAttack);

            //随机生成 0.8 ~ 1.2 之间的数字作为伤害系数
            float damageCoefficient = Random.Range(0.9f, 1.1f);
            damage = (int)(damage * damageCoefficient);
            // damage = Mathf.RoundToInt(damage);
            if (isCrit) {
                LogTools.LogYellow("暴击了,造成伤害:" + damage);
            } else {
                LogTools.Log("没暴击,造成伤害" + damage);
            }

            return (damage, isCrit);
        }


    }

}