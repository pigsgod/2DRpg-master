using System.Collections.Generic;
using QFramework;
using UnityEngine;
using XiaoBei;

[MonoSingletonPath("[MonoSingleton]/SkillManager")]
public class SkillManager : Singleton<SkillManager> {

    private SkillManager() { }
    private List<BaseSkillSO> baseSkillSos = new();


    public override void OnSingletonInit() {
        if (baseSkillSos.IsNullOrEmpty()) {
            SkillListSO skillListSo = ResManager.LoadAsset<SkillListSO>("Assets/Art/DefaultPackage/Configs/SO/List/SkillListSO.asset");
            baseSkillSos = skillListSo.list;
        }
    }

    /// <summary>
    ///     从列表中随机获取 skillCount 个技能 并且不会重复
    /// </summary>
    /// <param name="skillCount"></param>
    /// <returns></returns>
    public List<BaseSkillSO> RandomGetSkillList(int skillCount) {
        List<BaseSkillSO> result = new();
        List<BaseSkillSO> temp = new(baseSkillSos);
        for (int i = 0; i < skillCount; i++) {
            int index = Random.Range(0, temp.Count);
            result.Add(temp[index]);
            temp.RemoveAt(index);
        }

        return result;
    }

    /// <summary>
    ///    通过技能id获取技能
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public BaseSkillSO GetSkillById(int id) {
        return baseSkillSos.Find(item => item.skillId == id);
    }
}