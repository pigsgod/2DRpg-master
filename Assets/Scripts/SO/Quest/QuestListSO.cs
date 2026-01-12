using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei.Enemy.Config;
using XiaoBei.Tools;

[CreateAssetMenu(fileName = "NewQuestList", menuName = "游戏配置/任务系统/创建任务数据库")]
public class QuestListSO : ScriptableObject {

    /// <summary>
    ///     存储的列表
    /// </summary>
    [PropertyOrder(2)]
    public List<QuestConfigSO> List;


#if UNITY_EDITOR
    [PropertyOrder(1)]
    [Button("注册到列表")]
    public void RegisterSkill() {
        List.Clear();
        List<QuestConfigSO> skills = EditorFileTools.GetEditroAllBaseItem<QuestConfigSO>("Assets/Art/DefaultPackage/Configs/Quest");
        List.AddRange(skills);
        this.Save();
        LogTools.LogGreen("注册到列表成功");
    }
#endif
}