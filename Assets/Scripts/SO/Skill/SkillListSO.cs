using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei.Tools;

[CreateAssetMenu(fileName = "NewSkillListSO", menuName = "游戏配置/配置列表/创建技能列表")]
public class SkillListSO : ScriptableObject {

    /// <summary>
    ///     存储所有技能的列表
    /// </summary>
    [PropertyOrder(2)]
    public List<BaseSkillSO> list;


#if UNITY_EDITOR
    [PropertyOrder(1)]
    [Button("注册到列表")]
    public void RegisterSkill() {
        list.Clear();
        List<BaseSkillSO> skills = EditorFileTools.GetEditroAllBaseItem<BaseSkillSO>("Assets/Art/DefaultPackage/Configs/SO/Skill");
        list.AddRange(skills);
        this.Save();
        LogTools.LogGreen("注册到列表成功");
    }
#endif
}