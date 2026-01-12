using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Dungeon;
using Enemy;
using Enemy.Quest;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei;
using XiaoBei.Enemy.Config;


namespace XiaoBei {

    public partial class GameLayerController {


        DungeonPlayerData dungeonPlayerData;

        /// <summary>
        /// 初始化战斗层场景
        /// </summary>
        public void InitFightLayer() {
            dungeonPlayerData = DungeonData.Instance.dungeonPlayerData;
            fightLayer.ShowRandomMap();

            PlayerController.Position2D(new Vector2(-15, -3));
            ShowCreateFightEnemyTips(dungeonPlayerData.currentWave);
            UIKit.GetPanel<GameLayerPanel>().fightUI.RefreshFightUI(dungeonPlayerData);
        }

        Sequence createEnemySeq;
        private void ShowCreateFightEnemyTips(int wave) {
            int countdownTime = 3;
            createEnemySeq = DOTween.Sequence();
            if (wave + 1 == dungeonPlayerData.maxWave) {
                //最后一波
                createEnemySeq.AppendCallback(() => {
                    UIKit.GetPanel<GameLayerPanel>().fightUI.PlayBossWarningAnimation();
                });
                createEnemySeq.AppendInterval(3f);
            } else {
                for (var i = countdownTime; i > 0; i--) {
                    int currentCountdown = i;
                    createEnemySeq.AppendCallback(() => {
                        MessageManager.ShowTips($"第{wave + 1}波怪物即将出现,还有{currentCountdown}秒,请做好准备!");
                    });
                    createEnemySeq.AppendInterval(1f);
                }
            }
            createEnemySeq.AppendCallback(() => { CreateFightEnemys(wave); });
        }

        /// <summary>
        /// 创建怪物
        /// </summary>
        /// <param name="dungeonConfigSo"> 关卡配置 </param>
        /// <param name="wave"> 波次</param>
        private void CreateFightEnemys(int wave) {
            LogTools.LogGreen($"创建第 :{wave} 波 敌人");
            // y  2.5  -8
            // x  -18   18

            int totalEnemyCount = Random.Range(4, 8 + 1);
            bool isLastWave = wave == dungeonPlayerData.maxWave - 1;
            bool isCreateBoss = false;
            if (isLastWave) {
                totalEnemyCount = 1;
                isCreateBoss = true;
                // MessageManager.ShowTips(false, $"BOSS出现,请小心应付!", TipsType.Red);
            } else {
                MessageManager.ShowTips($"第{wave + 1}波怪物出现");
            }


            for (var i = 0; i < totalEnemyCount; i++) {
                //随机获取 y 坐标
                float y = Random.Range(-8f, 2.5f);
                //随机获取 x 坐标
                float x = Random.Range(-18f, 18f);
                Vector2 enemyPos = new Vector2(x, y);

                if (isCreateBoss) {
                    EnemyManager.Instance.RandomCreateBossEnemy(dungeonPlayerData.dungeonLevel, enemyPos);
                } else {
                    EnemyManager.Instance.RandomCreateNormalEnemy(dungeonPlayerData.dungeonLevel, enemyPos);
                }

            }

            dungeonPlayerData.surplusEnemyCount += totalEnemyCount;
            UIKit.GetPanel<GameLayerPanel>().fightUI.RefreshFightUI(dungeonPlayerData);
        }


        /// <summary>
        /// 检查是否应该创建下一波怪物
        /// </summary>
        public void CheckNextWaveEnemys() {
            if (dungeonPlayerData.surplusEnemyCount <= 0) {
                if (dungeonPlayerData.currentWave >= dungeonPlayerData.maxWave - 1) {
                    LogTools.LogGreen($" 当前关卡 通关");
                    return;
                }

                dungeonPlayerData.currentWave++;
                ShowCreateFightEnemyTips(dungeonPlayerData.currentWave);
            }
        }


        /// <summary>
        /// 结束战斗后调用
        /// </summary>
        public void EndFight() {
            createEnemySeq.Kill();
        }
    }

}