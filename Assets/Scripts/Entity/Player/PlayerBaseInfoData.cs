using System;
using System.Collections.Generic;
using QFramework;
using TalentTree;
using UniRx;
using UnityEngine.Serialization;
using XiaoBei.TalentTree;
using XiaoBei.Tools;
using Random = UnityEngine.Random;

namespace XiaoBei.Entity.Player {

    [Serializable]
    public class PlayerBaseInfoData {

        /// <summary>
        /// 玩家名称
        /// </summary>
        public string playerName;

        /// <summary>
        /// 模型捏脸Json数据
        /// </summary>
        public string modelJson;
        /// <summary>
        ///     当前等级  默认1级
        /// </summary>
        public ReactiveProperty<int> level = new(1);

        /// <summary>
        ///     当前经验值
        /// </summary>
        public ReactiveProperty<long> currentExp = new();



        /// <summary>
        ///     当前职业
        /// </summary>
        public JobEnum jobEnum = JobEnum.Archer;

        /// <summary>
        ///     玩家所佩戴的所有符文
        /// </summary>
        public InventoryItem[] Runes = new InventoryItem[9];

        /// <summary>
        ///     武器
        /// </summary>
        public InventoryItem Weapon;

        /// <summary>
        ///     头盔
        /// </summary>
        public InventoryItem Helmet;

        /// <summary>
        ///     上衣
        /// </summary>
        public InventoryItem Armor;

        /// <summary>
        ///     手套
        /// </summary>
        public InventoryItem Glove;

        /// <summary>
        ///     戒指
        /// </summary>
        public InventoryItem Ring1;

        public InventoryItem Ring2;

        /// <summary>
        ///     腰带
        /// </summary>
        public InventoryItem Belt;

        /// <summary>
        ///     项链
        /// </summary>
        public InventoryItem Necklace;

        /// <summary>
        ///     鞋
        /// </summary>
        public InventoryItem Shoes;


        /// <summary>
        ///     获取当前部位装备
        /// </summary>
        /// <param name="equipPartTypeEnum"></param>
        /// <returns></returns>
        public InventoryItem GetCurrentEquip(EquipPartTypeEnum equipPartTypeEnum, int index = 0) {
            InventoryItem item = null;
            if (equipPartTypeEnum == EquipPartTypeEnum.Rune) {
                item = Runes[index];
            }

            switch (equipPartTypeEnum) {
                case EquipPartTypeEnum.Weapon:
                    item = Weapon;
                    break;
                case EquipPartTypeEnum.Helmet:
                    item = Helmet;
                    break;
                case EquipPartTypeEnum.Tops:
                    item = Armor;
                    break;
                case EquipPartTypeEnum.Glove:
                    item = Glove;
                    break;
                case EquipPartTypeEnum.Ring1:
                    item = Ring1;
                    break;
                case EquipPartTypeEnum.Ring2:
                    item = Ring2;
                    break;
                case EquipPartTypeEnum.Belt:
                    item = Belt;
                    break;
                case EquipPartTypeEnum.Necklace:
                    item = Necklace;
                    break;
                case EquipPartTypeEnum.Shoes:
                    item = Shoes;
                    break;

            }

            return item;
        }


        /// <summary>
        ///     获取当前穿戴装备 如果当前部位没穿装备 则返回 null
        /// </summary>
        /// <param name="equipPartTypeEnum"></param>
        /// <returns></returns>
        public InventoryItem GetCurrentEquipNotNull(EquipPartTypeEnum equipPartTypeEnum) {
            InventoryItem inventoryItem = GetCurrentEquip(equipPartTypeEnum);
            // if (inventoryItem.IsNull()) {
            //     inventoryItem = new InventoryItem();
            // }
            return inventoryItem;
        }


        /// <summary>
        ///     装备符文
        /// </summary>
        /// <param name="item">要被装备的符文</param>
        /// <param name="index">要被装备的下标</param>
        /// <returns></returns>
        public bool EquipmentRune(InventoryItem item, int index) {
            //从背包移除当前物品
            InventoryManager.Instance.RemoveItem(item, 1);
            //检查当前位置是否有符文
            InventoryItem currentRune = Runes[index];
            //如果有先脱下
            if (currentRune.IsNotNull()) {
                InventoryManager.Instance.AddItem(currentRune, 1);
            }

            //如果没有 则直接更新符文
            Runes[index] = item;
            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            Save();
            return true;
        }

        /// <summary>
        ///     装备
        /// </summary>
        /// <param name="item"></param>
        /// <param name="itemInfoEquipPartTypeEnum"></param>
        /// <param name="isDrag"> 是否是从UI上拖拽到装备栏进行装备的,如果是 则不判断2个戒指,如果不是 则判断戒指有无空位</param>
        public bool Equipment(InventoryItem item, EquipPartTypeEnum equipPartType, bool isDrag = false) {
            //从背包移除当前物品
            InventoryManager.Instance.RemoveItem(item, 1);

            //如果不是拖拽过来的戒指戒指 判断两个戒指中是否有1个戒指为空
            if (!isDrag) {
                if (EquipTools.IsRing(item)) {
                    if (Ring1.IsNull() && Ring2.IsNull()) {
                        equipPartType = EquipPartTypeEnum.Ring1;
                    } else {
                        if (Ring1.IsNull()) {
                            equipPartType = EquipPartTypeEnum.Ring1;
                        }

                        if (Ring2.IsNull()) {
                            equipPartType = EquipPartTypeEnum.Ring2;
                        }
                    }
                }
            }


            //判断当前部位是否有装备
            InventoryItem currentEquip = GetCurrentEquip(equipPartType);
            //如果有先脱下
            if (currentEquip.IsNotNull()) {
                InventoryManager.Instance.AddItem(currentEquip, 1);
            }

            switch (equipPartType) {
                case EquipPartTypeEnum.Weapon:
                    Weapon = item;
                    break;
                case EquipPartTypeEnum.Helmet:
                    Helmet = item;
                    break;
                case EquipPartTypeEnum.Tops:
                    Armor = item;
                    break;
                case EquipPartTypeEnum.Glove:
                    Glove = item;
                    break;
                case EquipPartTypeEnum.Ring1:
                    Ring1 = item;
                    break;
                case EquipPartTypeEnum.Ring2:
                    Ring2 = item;
                    break;
                case EquipPartTypeEnum.Belt:
                    Belt = item;
                    break;
                case EquipPartTypeEnum.Necklace:
                    Necklace = item;
                    break;
                case EquipPartTypeEnum.Shoes:
                    Shoes = item;
                    break;
            }

            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            EnumEventSystem.Global.Send(UIEventEnum.RefreshPlayerEquipUI);
            Save();
            return true;
        }

        /// <summary>
        ///     卸下指定位置装备
        /// </summary>
        /// <param name="itemEquipPartTypeEnum"></param>
        public bool SetEquipmentIsNull(EquipPartTypeEnum itemEquipPartTypeEnum) {
            InventoryItem item = GetCurrentEquip(itemEquipPartTypeEnum);
            if (item.IsNotNull()) {
                if (!InventoryManager.Instance.AddItem(item)) {
                    return false;
                }
            }

            switch (itemEquipPartTypeEnum) {
                case EquipPartTypeEnum.Weapon:
                    Weapon = null;
                    break;
                case EquipPartTypeEnum.Helmet:
                    Helmet = null;
                    break;
                case EquipPartTypeEnum.Tops:
                    Armor = null;
                    break;
                case EquipPartTypeEnum.Glove:
                    Glove = null;
                    break;
                case EquipPartTypeEnum.Ring1:
                    Ring1 = null;
                    break;
                case EquipPartTypeEnum.Ring2:
                    Ring2 = null;
                    break;
                case EquipPartTypeEnum.Belt:
                    Belt = null;
                    break;
                case EquipPartTypeEnum.Necklace:
                    Necklace = null;
                    break;
                case EquipPartTypeEnum.Shoes:
                    Shoes = null;
                    break;
            }

            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            EnumEventSystem.Global.Send(UIEventEnum.RefreshPlayerEquipUI);
            Save();
            return true;
        }


        /// <summary>
        ///     卸下指定位置符文
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public bool SetRuneIsNull(int index) {
            InventoryItem item = GetCurrentEquip(EquipPartTypeEnum.Rune, index);
            if (item.IsNotNull()) {
                if (!InventoryManager.Instance.AddItem(item)) {
                    return false;
                }
            }

            Runes[index] = null;
            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            Save();
            return true;
        }



        /// <summary>
        ///     获取所有装备
        /// </summary>
        /// <returns></returns>
        public List<InventoryItem> GetAllEquip() {
            List<InventoryItem> allEquips = new();
            if (Weapon.IsNotNull()) {
                allEquips.Add(Weapon);
            }

            if (Helmet.IsNotNull()) {
                allEquips.Add(Helmet);
            }

            if (Armor.IsNotNull()) {
                allEquips.Add(Armor);
            }

            if (Glove.IsNotNull()) {
                allEquips.Add(Glove);
            }

            if (Ring1.IsNotNull()) {
                allEquips.Add(Ring1);
            }

            if (Ring2.IsNotNull()) {
                allEquips.Add(Ring2);
            }

            if (Belt.IsNotNull()) {
                allEquips.Add(Belt);
            }

            if (Necklace.IsNotNull()) {
                allEquips.Add(Necklace);
            }

            if (Shoes.IsNotNull()) {
                allEquips.Add(Shoes);
            }

            return allEquips;
        }




        public void Save() {
            LocalSaveManager.Save(GameDataSaveConstant.PlayerBaseInfoData, this,GameDataSaveConstant.PlayerDataSavePath);
        }

    }

}