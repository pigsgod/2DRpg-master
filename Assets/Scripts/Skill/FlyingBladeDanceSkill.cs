using QFramework;
using UnityEngine;
using XiaoBei;

namespace Skill {

    /// <summary>
    /// 飞刃乱舞技能
    /// </summary>
    public class FlyingBladeDanceSkill : SpineSkill {


        public override void SkillStart(BaseSkillSO skillSo,Vector2 startPos) {
            Vector2 direction = GameLayerController.Instance.PlayerController.character.Direction;
            Vector2 playerPosition = GameLayerController.Instance.PlayerController.transform.Position2D();

            if (direction == Vector2.left) {
                //默认是向左的 不做任何处理
                transform.Position2D(playerPosition);
            }

            if (direction == Vector2.right) {
                transform.eulerAngles = new Vector3(0, 0, 180);
                // skillAttribute.startPosition = playerPosition + new Vector2(0.5f, 1.5f);
                transform.Position2D(playerPosition + new Vector2(0.5f, 1.5f));
            }

            if (direction == Vector2.up) {
                transform.eulerAngles = new Vector3(0, 0, -90);
                // skillAttribute.startPosition = playerPosition + new Vector2(-0.5f, 1);
                transform.Position2D(playerPosition + new Vector2(-0.5f, 1));
            }

            if (direction == Vector2.down) {
                transform.eulerAngles = new Vector3(0, 0, 90);
                // skillAttribute.startPosition = playerPosition + new Vector2(0.5f, 0.5f);
                transform.Position2D(playerPosition + new Vector2(0.5f, 0.5f));
            }
            // SetSkillAttribute(skillAttribute);

        }


    }

}