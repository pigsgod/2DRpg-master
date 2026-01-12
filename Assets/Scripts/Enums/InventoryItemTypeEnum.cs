using Sirenix.OdinInspector;

namespace XiaoBei {

    /// <summary>
    ///     物品类型
    /// </summary>
    public enum InventoryItemTypeEnum {
        /// <summary>
        ///     装备
        /// </summary>
        [LabelText("装备")]
        Equip,

        /// <summary>
        ///     消耗品
        /// </summary>
        [LabelText("消耗品")]
        Consumables,

        /// <summary>
        ///     材料
        /// </summary>
        [LabelText("材料")]
        Materials,

        /// <summary>
        ///     任务物品
        /// </summary>
        [LabelText("任务")]
        Quest,

        /// <summary>
        ///     符文
        /// </summary>
        [LabelText("符文")]
        Rune
    }

}