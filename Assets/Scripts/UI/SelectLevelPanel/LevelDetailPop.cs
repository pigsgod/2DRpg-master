using DG.Tweening;
using Dungeon;
using UnityEngine;
using QFramework;
using XiaoBei.Tools;

namespace XiaoBei {

    public partial class LevelDetailPop : ViewController {

        private RectTransform rectTransform;

        private int currentLevel;

        private void Start() {
            Button_Close.onClick.AddListener(() => { HidePop(); });
            rectTransform = GetComponent<RectTransform>();

            Button_Play.onClick.AddListener(() => {
                UIKit.ClosePanel<SelectLevelPanel>();
                UIKit.ClosePanel<SelectStagePanel>();
                // DungeonData.Instance.Init(100, DungeonManager.Instance.GetById(currentLevel));
                DungeonData.Instance.Init(GameDataManager.Instance.PlayerBaseInfoData.level.Value);
                SceneTools.ShowFightScene();
            });
        }

        public void ShowPop(int level) {
            this.Show();
            currentLevel = level;
            rectTransform.DOAnchorPosX(0f, 0.5f).SetEase(Ease.InOutBack);
            RefreshUI();
        }

        private void RefreshUI() {
            LogTools.LogGreen("当前选择的是:" + currentLevel);
        }

        public void HidePop() {
            rectTransform.DOAnchorPosX(1000f, 0.5f).SetEase(Ease.InOutBack).OnComplete(() => { this.Hide(); });
        }


    }

}