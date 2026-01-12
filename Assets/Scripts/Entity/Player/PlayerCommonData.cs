using System;
using System.Collections.Generic;
using System.Linq;
using QFramework;
using TalentTree;
using UniRx;
using UnityEngine.Serialization;
using XiaoBei.TalentTree;
using XiaoBei.Tools;
using Random = UnityEngine.Random;

namespace XiaoBei.Entity.Player {

    [Serializable]
    public class PlayerCommonData {

        /// <summary>
        ///     金币数量
        /// </summary>
        public ReactiveProperty<long> goldAmount = new();

        /// <summary>
        ///     钻石数量
        /// </summary>
        public ReactiveProperty<long> gemAmount = new();


        /// <summary>
        ///     账号仓库格子数据  一页 42个格子 目前最多 5页
        /// </summary>
        public List<InventorySlot> AccountWarehouseContainer = Enumerable.Repeat(new InventorySlot(), 42 * 5).ToList();

        public void Save() {
            LocalSaveManager.Save(GameDataSaveConstant.PlayerCommonData, this, GameDataSaveConstant.CommonSavePath);
        }

    }

}