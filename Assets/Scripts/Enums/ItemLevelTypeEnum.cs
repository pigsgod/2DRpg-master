using Sirenix.OdinInspector;

namespace XiaoBei {

    /// <summary>
    ///     物品等级类型
    /// </summary>
    public enum ItemLevelTypeEnum {
        /// <summary>
        ///     没任何附加等级 普通
        /// </summary>
        [LabelText("普通-白色")]
        General,

        /// <summary>
        ///     绿色 - 精良
        /// </summary>
        [LabelText("良好-绿色")]
        Good,

        /// <summary>
        ///     蓝色 - 卓越
        /// </summary>
        [LabelText("卓越-蓝色")]
        Excellent,

        /// <summary>
        ///     紫色 - 稀有
        /// </summary>
        [LabelText("稀有-紫色")]
        Uncommon,

        /// <summary>
        ///     黄色 - 传奇
        /// </summary>
        [LabelText("传奇-黄色")]
        Tale,

        /// <summary>
        ///     红色 - 史诗
        /// </summary>
        [LabelText("史诗-红色")]
        Epic,

        /// <summary>
        ///     渐变 - 暗金
        /// </summary>
        [LabelText("暗金-渐变")]
        DarkGold
    }

}