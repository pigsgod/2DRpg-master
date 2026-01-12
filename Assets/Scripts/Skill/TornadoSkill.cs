using DG.Tweening;
using QFramework;
using UnityEngine;
using XiaoBei;

namespace Skill {

    /// <summary>
    /// 龙卷风技能
    /// </summary>
    public class TornadoSkill : SpineSkill {


        public override void SkillStart(BaseSkillSO skillSo, Vector2 startPos) {
            SpineSustainedStartEvent();
            Vector2 direction = GameLayerController.Instance.PlayerController.character.Direction;
            this.transform.Position2D(startPos);
            if (direction == Vector2.left) {
                this.transform.DOMoveX(startPos.x - 8f, 1f);
            }

            if (direction == Vector2.right) {
                this.transform.DOMoveX(startPos.x + 8f, 1f);
            }

            if (direction == Vector2.up) {
                this.transform.DOMoveY(startPos.y + 8f, 1f);
            }

            if (direction == Vector2.down) {
                this.transform.DOMoveY(startPos.y - 8f, 1f);
            }

        }


    }

}