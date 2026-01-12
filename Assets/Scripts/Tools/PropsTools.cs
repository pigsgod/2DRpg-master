using System.Collections.Generic;
using UnityEngine;

namespace XiaoBei.Tools {

    public class PropsTools {

        /// <summary>
        /// 判断道具是否是 金币或者是钻石
        /// </summary>
        /// <param name="itemId"> 道具id</param>
        /// <returns> true 是  false 不是</returns>
        public static bool IsCoinOrGemOrExp(string itemId) {
            return itemId.Equals(GameGlobalConfigManager.ItemIdConfigGlobalSo.Coin.id)
                   || itemId.Equals(GameGlobalConfigManager.ItemIdConfigGlobalSo.Gem.id)
                   || itemId.Equals(GameGlobalConfigManager.ItemIdConfigGlobalSo.Exp.id)
                ;
        }


    }

}