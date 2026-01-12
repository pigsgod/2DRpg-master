using UnityEngine;

namespace XiaoBei {

    /// <summary>
    ///     任务
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "游戏配置/库存系统/创建物品/任务")]
    public class TaskInventoryItemSO : BaseInventoryItemSO {


        protected override void Awake() {
            base.Awake();
            inventoryItemTypeEnum = InventoryItemTypeEnum.Quest;
        }
    }

}