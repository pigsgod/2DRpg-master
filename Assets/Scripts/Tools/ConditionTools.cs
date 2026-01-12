using QFramework;

namespace XiaoBei.Tools {

    /// <summary>
    /// 条件判断类
    /// 用于判断 各种条件
    /// </summary>
    public class ConditionTools {


        /// <summary>
        /// 判断金币是否足够
        /// true 足够 false 不足
        /// </summary>
        /// <param name="coinCount"></param>
        /// <returns></returns>
        public static bool CheckCoinCount(long coinCount) {
            if (GameDataManager.Coin() < coinCount) {
                MessageManager.OpenMessageBox("金币不足!");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 检测金币数量并且扣除
        /// </summary>
        /// <param name="coinCount"></param>
        /// <returns></returns>
        public static bool CheckCoinCountAndRemove(long coinCount) {
            if (!CheckCoinCount(coinCount)) {
                return false;
            }
            GameDataManager.Coin(-coinCount);
            return true;
        }


        /// <summary>
        /// 检查背包中是否有对应道具数量
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="itemCount"></param>
        /// <returns></returns>
        public static bool CheckItemCount(string itemId, int itemCount) {
            BaseInventoryItemSO itemSo = ItemDataBaseManager.Instance.GetItemById(itemId);
            if (itemSo.IsNull()) {
                return false;
            }
            if (InventoryManager.Instance.GetPlayerItemCount(itemId) < itemCount) {
                MessageManager.OpenMessageBox($"[{itemSo.GetItemName()}] 不足!");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 检查背包中是否有对应的道具数量,并且扣除道具
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="itemCount"></param>
        /// <returns></returns>
        public static bool CheckItemCountAndRemove(string itemId, int itemCount) {
            if (!CheckItemCount(itemId,itemCount)) {
                return false;
            }
            InventoryManager.Instance.RemoveItem(itemId, itemCount);
            return true;
        }

    }

}