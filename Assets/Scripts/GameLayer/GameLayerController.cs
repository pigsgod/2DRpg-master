#region

using Enemy;
using QFramework;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei;

#endregion

namespace XiaoBei {

    public partial class GameLayerController : MonoSingleton<GameLayerController> {


        /// <summary>
        ///     血条位置
        /// </summary>
        public Transform HpBarsParent;

        /// <summary>
        /// 世界空间画布
        /// </summary>
        public Canvas WorldCanvas;

        /// <summary>
        /// 世界空间下的 - 掉落物品节点
        /// </summary>
        public RectTransform EnemyDropParent;


        /// <summary>
        ///     玩家属性
        /// </summary>
        public PlayerController PlayerController;


        /// <summary>
        /// 主页城镇层级
        /// </summary>
        public Transform homeLayer;

        /// <summary>
        /// 战斗层级
        /// </summary>
        public FightLayer fightLayer;

        private void Start() {

            // EnemyManager.Instance.CreateScarecrow();

            OnInit();
            //todo test
            // CreateDungeonConfig();
            //先打开背包然后在隐藏  预先初始化背包数据
            // UIKit.OpenPanel<CharacterAttributePanel>();
            // UIKit.HidePanel<CharacterAttributePanel>();

            RegisteredEvents();
        }

        private void OnInit() {

            LogTools.LogGreen($"初始化 Gamelayer ...");
            //刷新当前角色属性
            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            PlayerController.OnInit();
            UIKit.OpenPanel<GameLayerPanel>(UILevel.Bg);


            //
            //初始化调试按钮
            // InitDebugButton();




            // EnumEventSystem.Global.Send(GameEventEnum.RefreshQuestRemind);

            // OnInit = true;

        }

        private void RegisteredEvents() {
            EnumEventSystem.Global.Register(GameEventEnum.EnemyDie, OnEnemyDie)
                           .UnRegisterWhenGameObjectDestroyed(gameObject);
        }


        /// <summary>
        ///     获取距离PlayerController最近的敌人
        /// </summary>
        /// <returns></returns>
        private BaseEnemy GetTheNearestEnemy() {
            BaseEnemy[] enemies = FindObjectsOfType<BaseEnemy>();
            if (enemies.Length > 0) {
                BaseEnemy nearestEnemy = enemies[0];
                float minDistance = Vector3.Distance(nearestEnemy.transform.position, PlayerController.transform.position);
                foreach (BaseEnemy enemy in enemies) {
                    float distance = Vector3.Distance(enemy.transform.position, PlayerController.transform.position);
                    if (distance < minDistance) {
                        minDistance = distance;
                        nearestEnemy = enemy;
                    }
                }

                return nearestEnemy;
            }

            return null;
        }

        public override void OnSingletonInit() {
            LogTools.LogGreen("GameLayerController 初始化完成");
        }
    }

}