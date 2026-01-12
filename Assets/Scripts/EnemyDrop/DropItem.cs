using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Enemy;
using UnityEngine;
using QFramework;
using UnityEngine.EventSystems;
using XiaoBei.Tools;
using Random = UnityEngine.Random;

namespace XiaoBei {

    public partial class DropItem : ViewController, IPointerClickHandler {

        /// <summary>
        /// 启用状态 如果没被回收 为true 否则为false
        /// </summary>
        public bool enableState = false;

        /// <summary>
        /// 数据库中的 数据原副本
        /// </summary>
        public BaseInventoryItemSO databaseItem;

        /// <summary>
        /// 如果是装备类型 则创建一个装备实例
        /// </summary>
        public InventoryItem equipItem;

        /// <summary>
        /// 数量
        /// </summary>
        public int amount;

        /// <summary>
        /// 来源敌人
        /// </summary>
        public BaseEnemy sourceEnemy;

        /// <summary>
        /// 是否是装备 true是装备 false是其他道具
        /// </summary>
        public bool isEquip;

        /// <summary>
        /// 怪物详细数据
        /// </summary>
        public EnemyDataStruct enemyDataStruct;

        private void Awake() {
            SetDrag(false);
            Collision_Item.OnTriggerEnter2DEvent(e => {
                if (!enableState) {
                    return;
                }

                if (e.IsPlayerByTag()) {
                    LogTools.LogGreen($"玩家碰到了掉落物品 {databaseItem.itemName} 数量 {amount}");
                    if (PropsTools.IsCoinOrGemOrExp(databaseItem.id)) {
                        //是金币或者钻石 直接回收
                        // PickUp();
                        InventoryManager.Instance.AddItem(databaseItem, amount);
                        Recycling();
                        return;
                    } else {
                        PickingItemManager.Instance.AddPickingUI(this);
                    }

                }
            });

            Collision_Item.OnTriggerExit2DEvent(e => {
                if (!enableState) {
                    return;
                }

                if (e.IsPlayerByTag()) {
                    LogTools.LogGreen($"玩家离开了掉落物品 {databaseItem.itemName} 数量 {amount}");
                    PickingItemManager.Instance.RemovePickingUI(this);
                }
            });
        }


        /// <summary>
        /// 设置掉落物品数据
        /// </summary>
        /// <param name="_item">掉落的具体道具</param>
        /// <param name="_amout">数量</param>
        /// <param name="_sourceEnemy">来源敌人</param>
        public async void SetData(BaseInventoryItemSO _item, int _amout, BaseEnemy _sourceEnemy) {
            databaseItem = _item;
            amount = _amout;
            sourceEnemy = _sourceEnemy;
            enableState = true;
            enemyDataStruct = _sourceEnemy.enemyDataStruct;
            this.Hide();
            RefreshUI();
            await UniTask.DelayFrame(3);
            this.Show();
        }


        private void RefreshUI() {
            if (databaseItem.IsNull()) {
                LogTools.LogError($" item 为空");
            }

            Text_ItemName.text = databaseItem.itemName;
            Img_ItemIcon.sprite = databaseItem.itemIcon;
            isEquip = EquipTools.IsEquip(databaseItem.inventoryItemTypeEnum);
            if (isEquip) {
                int equipLevel = enemyDataStruct.enemyLevel;
                // equipLevel 随机浮动 -2 ~ 2
                equipLevel += Random.Range(-2, 2);
                equipLevel = Mathf.Max(equipLevel, 0);
                equipItem = EquipTools.CreateInventoryItem(databaseItem, equipLevel);
            }

            //判断是否显示红光
            bool isShowRedLight = false;
            if (equipItem != null && equipItem.id.IsNotNullAndEmpty()) {
                //判断装备等级 设置对应的颜色
                Text_ItemName.color = ItemParameterTools.GetItemNameColor(equipItem.levelTypeEnum);
                if (equipItem.levelTypeEnum == ItemLevelTypeEnum.Epic) {
                    isShowRedLight = true;
                }
            } else {
                Text_ItemName.color = ItemParameterTools.GetItemNameColor(databaseItem.levelTypeEnum);
                if (databaseItem.levelTypeEnum == ItemLevelTypeEnum.Epic) {
                    isShowRedLight = true;
                }
            }

            if (amount > 1) {
                Text_ItemName.text = $"{Text_ItemName.text} ({amount})";
            }

            BasicZoneRed.gameObject.SetActive(isShowRedLight);
            PlayAppearAnimation();
        }


        private void PlayAppearAnimation() {
            // this.transform.position = sourceEnemy.transform.position;
            //随机在圆圈内生成物品
            float radius = 1;
            float angle = Random.Range(0, 360);
            float x = radius * Mathf.Cos(angle);
            float y = radius * Mathf.Sin(angle);
            transform.position = sourceEnemy.transform.position + new Vector3(x, y, 0);
            GameLayerController.Instance.RearrangeTheDropLevelUI();
        }

        public void OnPointerClick(PointerEventData eventData) {
            LogTools.LogCyan($"点击了掉落物品 {databaseItem.itemName} 数量 {amount}");

        }


        public void Recycling() {
            databaseItem = null;
            equipItem = null;
            amount = 0;
            enableState = false;
            gameObject.RecycleToPool();
        }

    }

}