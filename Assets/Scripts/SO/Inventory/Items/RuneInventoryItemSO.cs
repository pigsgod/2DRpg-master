using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace XiaoBei {

    /// <summary>
    ///     符文
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "游戏配置/库存系统/创建物品/符文")]
    public class RuneInventoryItemSO : BaseInventoryItemSO {


        [BoxGroup(基础属性)]
        [LabelText("基础属性")]
        public List<AdditionalAttributeStruct> basicAttributes = new();


        protected override void Awake() {
            base.Awake();
            inventoryItemTypeEnum = InventoryItemTypeEnum.Rune;
        }
    }

}