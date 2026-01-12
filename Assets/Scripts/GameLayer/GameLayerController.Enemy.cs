using System.Collections.Generic;
using System.Linq;
using Enemy;
using Enemy.Quest;
using QFramework;
using UnityEngine;
using XiaoBei;


namespace XiaoBei {

    public partial class GameLayerController {


        private void OnEnemyDie(int arg1, object[] arg2) {
            BaseEnemy enemy = arg2[0] as BaseEnemy;
            //如果杀的是木桩 则不需要向下执行
            if (enemy.EnemyConfigSo.enemyId.Equals("Enemy_0")) {
                return;
            }

            LogTools.LogGreen("怪物死亡,怪物是: " + enemy.name);
            MonsterDropItemManager.Instance.RandomEnemyDropItems(enemy);
            dungeonPlayerData.surplusEnemyCount--;
            CheckNextWaveEnemys();
            UIKit.GetPanel<GameLayerPanel>().fightUI.RefreshFightUI(dungeonPlayerData);
            //添加经验值
            GameDataManager.Exp(enemy.enemyDataStruct.deadExp);
        }
    }

}