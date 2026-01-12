#region

using System;
using System.Collections.Generic;
using Cinemachine;
using QFramework;
using Skill;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei.Entity.Player;
using Random = UnityEngine.Random;

#endregion

namespace XiaoBei {

    public partial class PlayerController {


        public GameObject UseSkill(int skillId, Vector2 startPosition, float scale = 1f, Transform parent = null) {
            BaseSkillSO skill = SkillManager.Instance.GetSkillById(skillId);
            if (skill == null) {
                LogTools.LogError("技能不存在");
                return null;
            }


            int damage = Random.Range(1, 10);
            //多少秒造成一次伤害
            float damageInterval = 0.1f;
            //持续时间
            float duration = 5f;
            scale = 1f;
            GameObject skillGo = skill.skillPrefab.Instantiate();

            skillGo.Show().Self(self => {
                self.GetComponent<ISkill>().SkillStart(skill,GameLayerController.Instance.PlayerController.transform.Position2D());
            });

            return skillGo;
        }
    }

}