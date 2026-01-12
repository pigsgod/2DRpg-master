using System;
using DG.Tweening;
using Dungeon;
using UnityEngine;
using QFramework;
using Sirenix.OdinInspector;
using UniRx;

namespace XiaoBei {

    public partial class Go_FightUI : ViewController {
        [Header("每一个点位的位置")] public Transform[] enemyPoints;

        void Start() { }

        private void OnEnable() {
            Img_Fill.rectTransform.DOSizeDelta(new Vector2(0f, 14f), 0f);
        }


        private DungeonPlayerData dungeonPlayerData;

        public void RefreshFightUI(DungeonPlayerData _dungeonPlayerData) {
            dungeonPlayerData = _dungeonPlayerData;
            this.Show();
            foreach (Transform enemyPoint in enemyPoints) {
                enemyPoint.Hide();
            }

            //获取总波次
            for (var i = 0; i < dungeonPlayerData.maxWave; i++) {
                if (i == 0) {
                    continue;
                }
                enemyPoints[i].Show();
            }
            Text_EnemyCount.text = $"剩余怪物:{dungeonPlayerData.surplusEnemyCount}";
            ActionKit.Delay(0.1f, () => {
                RefreshEnemyProgres(_dungeonPlayerData.currentWave);
            }).Start(this);


        }

        private void RefreshEnemyProgres(int _wave) {
            RectTransform pointRect = null;
            _wave++;
            if (_wave == dungeonPlayerData.maxWave) {
                LogTools.LogGreen($"最后一波敌人 进度条拉满");
                pointRect = Img_EnemyEndPoint.GetComponent<RectTransform>();
            } else {
                pointRect = enemyPoints[_wave].GetComponent<RectTransform>();
            }

            Img_Fill.rectTransform.DOSizeDelta(new Vector2(pointRect.anchoredPosition.x, 14f), 1f);
        }


        /// <summary>
        /// 播放BOSS出现警示动画
        /// </summary>
        public void PlayBossWarningAnimation() {
            //设置 bossWarningCanvasGroup 透明度 闪烁交替
            CanvasGroup bossWarningCanvasGroup = BossWarning.GetComponent<CanvasGroup>();
            bossWarningCanvasGroup.Show();
            bossWarningCanvasGroup.alpha = 0f;
            Sequence fadeSequence = DOTween.Sequence();
            fadeSequence.Append(bossWarningCanvasGroup.DOFade(1f, 1f));
            fadeSequence.Append(bossWarningCanvasGroup.DOFade(0.3f, 0.5f));
            fadeSequence.SetLoops(3, LoopType.Restart);
            fadeSequence.OnComplete(() => {
                bossWarningCanvasGroup.Hide();
            });
        }
    }

}