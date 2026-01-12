#region

using System;
using System.Collections.Generic;
using QFramework;
using UnityEngine.Serialization;
using XiaoBei.Entity.Player;
using Random = UnityEngine.Random;

#endregion

namespace XiaoBei {

    public partial class PlayerController {

        /// <summary>
        ///     投射物扩散角度
        /// </summary>
        private float projectilesSpreadAngle = 5f;

        private long currentHp;

        private bool isDie;


        // private PlayerBaseInfoData _playerBaseInfoData;
        private PlayerAttributesData PlayerAttributesData => GameDataManager.Instance.PlayerAttributesData;


        public void TakeDamage(long damage) {
            if (isDie) return;
            LogTools.LogBlue($"玩家受到伤害: {damage}");
            currentHp -= damage;
            if (currentHp <= 0) {
                Die();
            }
        }

        public void Die() {

            isDie = true;

            LogTools.LogGreen("玩家死亡");
        }



        /// <summary>
        /// 玩家升级回调
        /// </summary>
        public void OnLevelUp() {
            //添加天赋点数
            GameDataManager.Instance.PlayerTalentTreeData.telentCount.Value++;
            GameDataManager.Instance.PlayerBaseInfoData.Save();
        }
    }

}