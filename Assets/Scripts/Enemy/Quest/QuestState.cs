using Sirenix.OdinInspector;

namespace Enemy.Quest {


    /// <summary>
    /// 任务状态
    /// </summary>
    public enum QuestState {
        [LabelText("等待开始")] WaitingToStart,
        [LabelText("接受")] Active,
        [LabelText("完成")] Successful,
        [LabelText("失败")] Failed,
        [LabelText("放弃")] Abandoned,
        [LabelText("禁用")] Disabled,
        [LabelText("已完结")] TheEnd
    }

}