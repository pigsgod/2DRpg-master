using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XiaoBei {

    public enum UIEventEnum {


        Start = 0,

        /// <summary>
        /// 刷新背包UI
        /// </summary>
        RefreshInventUIPanel,

        /// <summary>
        ///  刷新玩家装备UI
        /// </summary>
        RefreshPlayerEquipUI,

        /// <summary>
        /// 刷新玩家属性
        /// </summary>
        RefreshPlayerAttributes,

        /// <summary>
        /// 刷新仓库UI
        /// </summary>
        RefreshWarehouseUI,


        End = 1000
    }

}