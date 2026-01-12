using QFramework;
using Spine.Unity;
using UnityEngine;
using XiaoBei;

namespace Skill {

    public class SpineSkill : BaseSkill {



        public override void OnInit() {
            LogTools.LogGreen("SpineSkill OnInit");
            base.OnInit();
        }


        public override void SpineDamageEvent() {
            // LogTools.LogGreen("SpineDamageEvent ");
            base.SpineDamageEvent();
            enemyList.ForEach(e => { e.TakeDamage(Random.Range(1, 10), Random.Range(0, 100) < 30); });
        }

        public override void SpineAnimationEndEvent(object o) {
            LogTools.LogGreen("SpineAnimationEndEvent ");
            SkillRecovery();

        }

        public override void ContinuousTriggering() {
            base.ContinuousTriggering();
            enemyList.ForEach(e => { e.TakeDamage(Random.Range(1, 10), Random.Range(0, 100) < 30); });
            LogTools.LogGreen(" 持续技能 ....");
        }

    }

}