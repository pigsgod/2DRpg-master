namespace XiaoBei {

    /// <summary>
    ///     数据存储常量
    /// </summary>
    public class GameDataSaveConstant {

        /// <summary>
        /// 玩家公共数据 所有存档互通
        /// </summary>
        public static string PlayerCommonData = $"PlayerCommonData";


        /// <summary>
        /// 存档槽索引  默认从0开始 是第一个角色,保存和读取都是 0
        /// </summary>
        public static int ArchiveSlotIndex;

        /// <summary>
        /// 每个存档槽存档保存的位置
        /// </summary>
        public static string PlayerDataSavePath => $"../SaveDatas/save_data_{ArchiveSlotIndex}.es3";
        /// <summary>
        /// 公共的存档保存位置
        /// </summary>
        public static string CommonSavePath => $"../SaveDatas/save_data_common.es3";

        /// <summary>
        ///     用户背包信息
        /// </summary>
        public static string PlayerInventoryData = $"PlayerInventoryData";

        /// <summary>
        ///     用户属性 装备信息
        /// </summary>
        public static string PlayerBaseInfoData = $"PlayerBaseInfoData";


        /// <summary>
        /// 用户任务数据
        /// </summary>
        public static string PlayerQuestData = $"PlayerQuestData";

        /// <summary>
        /// 天赋树数据
        /// </summary>
        public static string PlayerTalentTreeData = $"PlayerTalentTreeData";

        /// <summary>
        /// 玩家仓库数据
        /// </summary>
        public static string PlayerWarehouseData = $"PlayerWarehouseData";

    }

}