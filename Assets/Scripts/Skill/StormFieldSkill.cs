using QFramework;
using UnityEngine;
using XiaoBei;

namespace Skill {

    /// <summary>
    /// 大招 风暴领域技能
    /// </summary>
    public class StormFieldSkill : SpineSkill {


        public override void SkillStart(BaseSkillSO skillSo, Vector2 startPos) {
            LogTools.LogGreen("StormFieldSkill SkillStart");

            //设置为当前玩家位置
            transform.Position2D(startPos);
        }

    }

}