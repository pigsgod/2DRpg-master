using Sirenix.OdinInspector;

namespace Enemy.Quest {

    /// <summary>
    /// 任务类型
    /// </summary>
    public enum QuestType {
        [LabelText("无类型")] None,
        [LabelText("和NPC对话")] Dialogue,
        [LabelText("杀怪")] KillMonster,
        [LabelText("收集物品")] Collect
    }

}