using QFramework;
using UnityEngine;
using XiaoBei;

namespace Skill {

    /// <summary>
    /// 圣光爆炸技能
    /// </summary>
    public class HolyLightExplosionSkill : SpineSkill {
        public override void SkillStart(BaseSkillSO skillSo,Vector2 startPos) {
            LogTools.LogGreen("HolyLightExplosionSkill SkillStart");

            //设置技能大小
            AdditionalAttributeStruct additionalAttributeStruct = GameDataManager.Instance.PlayerAttributesData.GetPlayerAttribute(AttributeTermsEnum.HolyLightExplosionSkillRange);
            transform.localScale = Vector3.one + Vector3.one * (additionalAttributeStruct.value / 100f);


            //设置为当前玩家位置
            transform.Position2D(GameLayerController.Instance.PlayerController.transform.Position2D());
        }
    }

}