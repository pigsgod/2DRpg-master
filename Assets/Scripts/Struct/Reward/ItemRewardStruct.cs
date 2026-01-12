using System;
using UnityEngine.Serialization;

namespace XiaoBei {

    [Serializable]
    public struct ItemRewardStruct {
        /// <summary>
        ///     道具
        /// </summary>
        public BaseInventoryItemSO inventoryItem;

        /// <summary>
        ///     数量
        /// </summary>
        public int count;
    }

}