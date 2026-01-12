using QFramework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace XiaoBei.Tools {

    public class SceneTools {

        public static void ShowFightScene() {
            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            GameDataManager.Instance.PlayerAttributesData.ClearTempAttributes();
            GameLayerController.Instance.homeLayer.Hide();
            GameLayerController.Instance.fightLayer.Show();
            GameLayerPanel gameLayerPanel = UIKit.GetPanel<GameLayerPanel>();
            gameLayerPanel.homeUI.Hide();
            ObjectPoolManager.Instance.RecoveryAll();
            GameLayerController.Instance.InitFightLayer();
        }

        public static void ShowMainScene() {
            GameDataManager.Instance.PlayerAttributesData.ClearTempAttributes();
            ObjectPoolManager.Instance.RecoveryAll();
            GameLayerController.Instance.fightLayer.HideAllMap();
            GameLayerController.Instance.homeLayer.Show();
            GameLayerController.Instance.EndFight();
            GameLayerPanel gameLayerPanel = UIKit.GetPanel<GameLayerPanel>();
            gameLayerPanel.fightUI.Hide();
            gameLayerPanel.homeUI.RefreshHomeUI();
            EnemyManager.Instance.CreateScarecrow(new Vector2(-9, -6f)).Self(e => { e.transform.Parent(GameLayerController.Instance.homeLayer); });
            EnemyManager.Instance.CreateScarecrow(new Vector2(-5, -6f)).Self(e => { e.transform.Parent(GameLayerController.Instance.homeLayer); });

        }


    }

}