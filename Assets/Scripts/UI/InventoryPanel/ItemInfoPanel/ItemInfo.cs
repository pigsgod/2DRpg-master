using System;
using System.Collections.Generic;
using LitJson;
using QFramework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XiaoBei.Tools;

namespace XiaoBei {

    public partial class ItemInfo : ViewController {
        private EmptySlot emptySlot;

        private InventoryItem itemInfo;
        private ItemInfoPanel itemInfoPanel;

        //是否是暗金物品 如果是暗金物品则进行名称渐变
        private bool isDarkGold;

        private CharacterEquipUIItem characterEquipUIItem;

        public void SetData(InventoryItem _itemInfo, EmptySlot _emptySlot, ItemInfoPanel _itemInfoPanel, CharacterEquipUIItem _characterEquipUIItem) {
            Go_RefineStar.Hide();
            characterEquipUIItem = _characterEquipUIItem;
            itemInfo = _itemInfo;
            itemInfoPanel = _itemInfoPanel;
            emptySlot = _emptySlot;
            Debug.Log(JsonMapper.ToJson(_itemInfo));
            RegisterButtonEvent();
            bool isLine1 = false;
            bool isLine2 = false;
            bool isLine3 = false;
            bool isLine4 = false;
            BasicAttribute_Ponsition.Hide();
            AdditionAttribute_Ponsition.Hide();
            SpecialAttribute_Ponsition.Hide();

            if (_itemInfo.levelTypeEnum == ItemLevelTypeEnum.DarkGold) {
                isDarkGold = true;
            }

            //处理装备强化等级
            int intensificationLevel = _itemInfo.intensificationLevel;
            if (intensificationLevel > 0) {
                Text_ItemName.text = $"{TextTools.TextColorToColor("+" + intensificationLevel, Color.cyan)} {_itemInfo.GetItemName()}";
            } else {
                Text_ItemName.text = $"{_itemInfo.GetItemName()}";
            }

            //处理装备精炼
            int refiningLevel = _itemInfo.refiningLevel;
            if (refiningLevel > 0) {
                for (int i = 1; i <= refiningLevel; i++) Go_RefineStar.Find($"Star_{i}").Find("Img_Star_Light").Show();
            }


            //设置 emptySlot 大小为 200 x 200
            emptySlot.InstantiateWithParent(ItemPrefabPosition).Self((self) => {
                RectTransform rectTransform = self.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.anchoredPosition = Vector2.zero;
                rectTransform.sizeDelta = Vector2.zero;
                self.SetData(new InventorySlot(itemInfo));
                self.Dragable = false;
            });
            BaseInventoryItemSO itemSo = ItemDataBaseManager.Instance.GetItemById(_itemInfo.id);

            Text_ItemUseLevel.text = $"Lv: {itemInfo.useLevel}";
            Text_ItemType.text = ItemParameterTools.GetItemTypeName(itemSo.inventoryItemTypeEnum);

            //如果是装备
            if (_itemInfo.inventoryItemTypeEnum == InventoryItemTypeEnum.Equip) {
                Go_RefineStar.Show();
                EquipmentInventoryItemSO equipmentInventoryItemSo = itemSo as EquipmentInventoryItemSO;
                Text_ItemType.text = ItemParameterTools.GetEquipPartName(equipmentInventoryItemSo.equipPartTypeEnum);
                //基础属性
                List<AdditionalAttributeStruct> basicAttributes = itemInfo.basicAttributes;
                if (basicAttributes.IsNotNullAndEmpty()) {
                    BasicAttribute_Ponsition.Show();
                    isLine1 = true;
                    basicAttributes.ForEach(e => {
                        AttributeInfo.InstantiateWithParent(BasicAttribute_Ponsition).Show().Self((self) => {
                            string value = e.value.ToString();
                            int attributes = EquipTools.ComputationEquipIntensificationAttributes(e, intensificationLevel);
                            if (attributes > 0) {
                                //附加强化属性
                                value = value + $"{TextTools.TextColorToColor($"(+{attributes})", Color.cyan)}";
                            }

                            self.SetData(e, ItemParameterTools.GetAdditionalAttributesName(e.valueEnum), value);
                        });
                    });
                }

                //附加词条属性
                List<AdditionalAttributeStruct> additionalAttributes = _itemInfo.extraAttributes;
                if (additionalAttributes.IsNotNullAndEmpty()) {
                    AdditionAttribute_Ponsition.Show();
                    isLine2 = true;
                    additionalAttributes.ForEach(e => {
                        AttributeInfo.InstantiateWithParent(AdditionAttribute_Ponsition).Show().Self((self) => {
                            string value = e.value.ToString();
                            int attributes = EquipTools.ComputationEquipIntensificationAttributes(e, refiningLevel);
                            if (attributes > 0) {
                                //附加精炼
                                value = value + $"{TextTools.TextColorToColor($"(+{attributes})", Color.yellow)}";
                            }

                            self.SetData(e, ItemParameterTools.GetAdditionalAttributesName(e.valueEnum), value);
                            self.SetColor(Color.green, Color.green);
                        });
                    });
                }

                // 特殊装备词条
                List<SpecialAttributeStruct> specialAttributes = equipmentInventoryItemSo.specialAttributes;
                if (specialAttributes.IsNotNullAndEmpty()) {
                    SpecialAttribute_Ponsition.Show();
                    isLine3 = true;
                    specialAttributes.ForEach(e => {
                        SpecialAttribute.InstantiateWithParent(SpecialAttribute_Ponsition).Show().Self(self => {
                            SpecialAttributeSO specialAttribute = GameGlobalConfigManager.Instance.GetSpecialAttribute(e.valueEnum);
                            string value = EquipTools.SpecialAttributeFormatString(specialAttribute.desc, e.specialAttributeParameters);
                            TMP_Text Text_SpecialAttribute = self.transform.Find("Text_SpecialAttribute").GetComponent<TMP_Text>();
                            Text_SpecialAttribute.text = value;
                            Text_SpecialAttribute.color = specialAttribute.descColor;
                        });
                    });
                }


            }

            //如果是符文
            if (_itemInfo.inventoryItemTypeEnum == InventoryItemTypeEnum.Rune) {
                RuneInventoryItemSO runeInventoryItemSo = itemSo as RuneInventoryItemSO;
                //基础属性
                runeInventoryItemSo.basicAttributes.ForEach(e => {
                    BasicAttribute_Ponsition.Show();
                    isLine1 = true;
                    AttributeInfo.InstantiateWithParent(BasicAttribute_Ponsition).Show().Self((self) => {
                        string value = e.value.ToString();
                        self.SetData(e, ItemParameterTools.GetAdditionalAttributesName(e.valueEnum), value);
                    });
                });
            }

            if (itemSo.itemDesc.IsNotNullAndEmpty()) {
                Go_ItemDesc.Show();
                Text_DescValue.text = itemSo.itemDesc.ToString();
                Text_DescValue.Show();
                isLine4 = true;
            }

            if (_itemInfo.inventoryItemTypeEnum == InventoryItemTypeEnum.Quest || _itemInfo.inventoryItemTypeEnum == InventoryItemTypeEnum.Materials) {
                Text_ItemUseLevel.Hide();
            }

            Line_1.gameObject.SetActive(isLine1);
            Line_2.gameObject.SetActive(isLine2);
            Line_3.gameObject.SetActive(isLine3);
            Line_4.gameObject.SetActive(isLine4);

            if (_itemInfo.useLevel == 0) {
                Text_ItemUseLevel.text = "无级别限制";
            }

        }

        private void RegisterButtonEvent() {
            Btn_Equip.Hide();
            Btn_TakeDown.Hide();

            if (itemInfo.inventoryItemTypeEnum != InventoryItemTypeEnum.Equip) {
                Btns.Hide();
            }

            if (emptySlot.SlotPositionEnum == SlotPositionEnum.Backpack) {
                Btn_Equip.Show();
                Btn_Equip.onClick.AddListener(() => { EquipmentItem(); });
            }
            if (emptySlot.SlotPositionEnum == SlotPositionEnum.Equipment) {
                Btn_TakeDown.Show();
                Btn_TakeDown.onClick.AddListener(() => { TakeDownItem(); });
            }


            // Btn_Equip.Show();
            // Btn_Equip.onClick.AddListener(() => { EquipmentItem(); });
            //
            // Btn_TakeDown.Show();
            // Btn_TakeDown.onClick.AddListener(() => { TakeDownItem(); });


        }

        /// <summary>
        ///     装备物品
        /// </summary>
        private void EquipmentItem() {
            Debug.Log("装备物品" + JsonMapper.ToJson(itemInfo));

            GameDataManager.Instance.PlayerBaseInfoData.Equipment(itemInfo, itemInfo.equipPartTypeEnum);
            itemInfoPanel.Close();
        }

        /// <summary>
        ///     取下装备
        /// </summary>
        private void TakeDownItem() {
            Debug.Log("取下装备" + JsonMapper.ToJson(itemInfo));
            GameDataManager.Instance.PlayerBaseInfoData.SetEquipmentIsNull(characterEquipUIItem.equipPartTypeEnum);
            itemInfoPanel.Close();
        }

        /// <summary>
        ///     设置为佩戴预览
        /// </summary>
        public void SetToWearPreview() {
            Btns.Hide();
            Go_SetToWearPreview.Show();
        }


        private Color startColor = new(0, 1, 0, 1);
        private Color targetColor = new(1, 0, 0.7960784f, 1);
        private float duration = 2f;

        private void Update() {
            //如果是暗金装备 开启装备变色
            if (isDarkGold) {
                float t = Mathf.PingPong(Time.time / duration, 1f);
                Text_ItemName.color = Color.Lerp(startColor, targetColor, t);
            }
        }

    }

}