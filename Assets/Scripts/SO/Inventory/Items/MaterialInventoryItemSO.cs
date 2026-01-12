using UnityEngine;

namespace XiaoBei {

    /// <summary>
    ///     材料
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "游戏配置/库存系统/创建物品/材料")]
    public class MaterialInventoryItemSO : BaseInventoryItemSO {


        protected override void Awake() {
            base.Awake();
            // inventoryItemTypeEnum = InventoryItemTypeEnum.Materials;
        }
    }

}