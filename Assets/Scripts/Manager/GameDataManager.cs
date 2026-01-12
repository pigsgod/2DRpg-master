using QFramework;
using UnityEngine.Serialization;
using XiaoBei;
using XiaoBei.Entity.Player;

public class GameDataManager : Singleton<GameDataManager> {


    private GameDataManager() { }

    /// <summary>
    /// 玩家公共数据 所有存档互通 金币 钻石 共享仓库
    /// </summary>
    public PlayerCommonData PlayerCommonData;


    /// <summary>
    ///     玩家基础数据  装备信息
    /// </summary>
    public PlayerBaseInfoData PlayerBaseInfoData;

    /// <summary>
    ///     玩家库存
    /// </summary>
    public PlayerInventoryData PlayerInventoryData;

    /// <summary>
    /// 玩家任务数据
    /// </summary>
    public PlayerQuestData PlayerQuestData;

    /// <summary>
    /// 玩家天赋树数据
    /// </summary>
    public PlayerTalentTreeData PlayerTalentTreeData;

    /// <summary>
    /// 玩家仓库数据
    /// </summary>
    public PlayerWarehouseData PlayerWarehouseData;


    /// <summary>
    /// 玩家属性 , 不存储, 动态根据装备 天赋等计算
    /// </summary>
    public PlayerAttributesData PlayerAttributesData = new();


    public static long Coin(long coin = 0) {
        if (coin != 0) {
            Instance.PlayerCommonData.goldAmount.Value += coin;
            Instance.PlayerCommonData.Save();
        }

        return Instance.PlayerCommonData.goldAmount.Value;
    }


    public static long Gem(long gem = 0) {
        if (gem != 0) {
            Instance.PlayerCommonData.gemAmount.Value += gem;
            Instance.PlayerCommonData.Save();
        }

        return Instance.PlayerCommonData.gemAmount.Value;
    }

    /// <summary>
    /// 操作经验值
    /// </summary>
    /// <param name="exp">对应数值 如果不传 则获取当前值</param>
    /// <returns></returns>
    public static long Exp(int exp = 0) {
        if (exp != 0) {
            Instance.PlayerBaseInfoData.currentExp.Value += exp;
            Instance.PlayerBaseInfoData.Save();
        }

        return Instance.PlayerBaseInfoData.currentExp.Value;
    }

    // public override void OnSingletonInit() {
    // LoadAllData();
    // }

    public void LoadAllData() {
        //先清理数据用于加载
        PlayerBaseInfoData = null;
        PlayerInventoryData = null;
        PlayerQuestData = null;
        PlayerTalentTreeData = null;
        PlayerWarehouseData = null;
        PlayerCommonData = null;


        PlayerCommonData = LocalSaveManager.Load<PlayerCommonData>(GameDataSaveConstant.PlayerCommonData, new PlayerCommonData(), GameDataSaveConstant.CommonSavePath);
        PlayerBaseInfoData = LocalSaveManager.Load<PlayerBaseInfoData>(GameDataSaveConstant.PlayerBaseInfoData, new PlayerBaseInfoData(), GameDataSaveConstant.PlayerDataSavePath);
        PlayerInventoryData = LocalSaveManager.Load<PlayerInventoryData>(GameDataSaveConstant.PlayerInventoryData, new PlayerInventoryData(), GameDataSaveConstant.PlayerDataSavePath);
        PlayerQuestData = LocalSaveManager.Load<PlayerQuestData>(GameDataSaveConstant.PlayerQuestData, new PlayerQuestData(), GameDataSaveConstant.PlayerDataSavePath);
        PlayerTalentTreeData = LocalSaveManager.Load<PlayerTalentTreeData>(GameDataSaveConstant.PlayerTalentTreeData, new PlayerTalentTreeData(), GameDataSaveConstant.PlayerDataSavePath);
        PlayerWarehouseData = LocalSaveManager.Load<PlayerWarehouseData>(GameDataSaveConstant.PlayerWarehouseData, new PlayerWarehouseData(), GameDataSaveConstant.PlayerDataSavePath);



    }


}