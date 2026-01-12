#region

using Enemy;
using QFramework;
using UnityEngine;
using XiaoBei.Enemy.Config;

#endregion

namespace XiaoBei {

    public partial class HealthBar : ViewController {


        private BaseEnemy enemy;


        [SerializeField]
        private GameObject enemyGameObject;
        // private EnemyProperty enemyProperty;

        private void LateUpdate() {
            // UpdateHpBarPosition();
        }

        // private EnemyConfigSO enemyConfigSo;

        public void SetData(BaseEnemy _enemy) {
            enemy = _enemy;
            // enemyConfigSo = enemy.enemyDataStruct;
            enemyGameObject = enemy.gameObject;
            UpdateHealthBar();
            // UpdateHpBarPosition();
        }

        public void UpdateHealthBar() {


            //数字缓动效果
            // TweenerCore<int, int, NoOptions> tween = DOTween.To(() => 
            //         int.Parse(Txt_Value.text), 
            //     x => Txt_Value.text = x.ToString(), 
            //     enemyProperty.currentHp, 0.2f);

            Img_Value.fillAmount = (float)enemy.currentHp / enemy.enemyDataStruct.maxHealth;
            Txt_Value.text = enemy.currentHp.ToString();
        }


        private void UpdateHpBarPosition() {

            // 血条跟随目标
            if (enemy != null) {
                if (enemy.IsDie || !enemy.gameObject.activeSelf) {
                    Recovery();
                }
                // 获取目标的世界坐标和旋转
                // Vector3 targetPosition = enemy.transform.position;
                // Quaternion targetRotation = enemy.transform.rotation;
                // 设置血条的位置和旋转
                // transform.SetPositionAndRotation(enemy.transform.position + new Vector3(0, 2.5f, 0), targetRotation);
                transform.Position2D(enemy.transform.position + new Vector3(0, 2.5f, 0));
            }
        }


        public void Recovery() {
            //回收到对象池中
            // Destroy(gameObject);
            gameObject.RecycleToPool();
        }
    }

}