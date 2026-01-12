using System.Collections.Generic;
using System.Linq;
using QFramework;

namespace XiaoBei.Entity.Player {

    public class PlayerWarehouseData {

        /// <summary>
        ///     仓库容器数据  一页 42个格子 目前最多 5页
        /// </summary>
        public List<InventorySlot> CharacterWarehouseContainer = Enumerable.Repeat(new InventorySlot(), 42 * 5).ToList();


        public void Save() {
            LocalSaveManager.Save(GameDataSaveConstant.PlayerWarehouseData, this, GameDataSaveConstant.PlayerDataSavePath);
        }

    }

}