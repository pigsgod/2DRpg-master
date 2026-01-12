using UnityEngine;

namespace XiaoBei {

    /// <summary>
    ///     消耗品
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "游戏配置/库存系统/创建物品/消耗品")]
    public class ConsumableInventoryItemSO : BaseInventoryItemSO {


        [Header("使用后可以恢复N点HP")]
        public int restoreHP;

        [Header("使用后可以恢复N点MP")]
        public int restoreMP;


        protected override void Awake() {
            base.Awake();
            inventoryItemTypeEnum = InventoryItemTypeEnum.Consumables;
        }
    }

}