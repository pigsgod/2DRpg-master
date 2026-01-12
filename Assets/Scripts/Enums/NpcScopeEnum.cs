using Sirenix.OdinInspector;

namespace Enums {

    /// <summary>
    /// NPC 的经营范围
    /// </summary>
    public enum NpcScopeEnum {
        None,

        /// <summary>
        /// 商店
        /// </summary>
        [LabelText("商店")]
        Shop,

        /// <summary>
        /// 角色仓库
        /// </summary>
        [LabelText("角色仓库")]
        CharacterWarehouse,

        /// <summary>
        /// 分解
        /// </summary>
        [LabelText("分解")]
        Decomposition,

        /// <summary>
        /// 锻造
        /// </summary>
        [LabelText("锻造")]
        Forge,

        /// <summary>
        /// 账号仓库
        /// </summary>
        [LabelText("账号仓库")]
        AccountWarehouse,
    }

}