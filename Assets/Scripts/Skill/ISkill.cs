using UnityEngine;

namespace Skill {

    public interface ISkill {

        /// <summary>
        /// 技能开始
        /// </summary>
        /// <param name="skillSo"></param>
        public abstract void SkillStart(BaseSkillSO skillSo,Vector2 startPos);


    }

}