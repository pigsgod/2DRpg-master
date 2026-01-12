namespace XiaoBei {

    /// <summary>
    /// 游戏日志结构体
    /// </summary>
    public struct GameLogStruct {
        /// <summary>
        /// 消息类型
        /// </summary>
        public TipsType tipsType;

        /// <summary>
        /// 消息值
        /// </summary>
        public string value;

        /// <summary>
        /// 时间戳
        /// </summary>
        public long timestamp;
    }

}