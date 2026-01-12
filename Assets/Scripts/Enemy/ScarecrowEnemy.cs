#region

using QFramework;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using XiaoBei.Tools;

#endregion

namespace Enemy {

    public class ScarecrowEnemy : BaseEnemy {

        public override void Start() {
            base.Start();

            // hitBox.OnPointerClickEvent(e => {
            //     LogTools.LogGreen("点击到了" + this.name);
            // });

            // hitBox.OnMouseDownAsObservable().Subscribe(_ => {
            //     if (UITools.IsClickUI()) { return; }
            //     LogTools.LogGreen("点击到了" + name);
            //     //切换目标
            //     GameLayerController.Instance.TargetEnemy = this;
            //
            //
            // });
            // hitBox.OnPointerClickEvent(e => {
            //     LogTools.LogGreen("点击到了" + name);
            // });

        }

        protected override void EnemyHit(Collider2D collider) {
            base.EnemyHit(collider);
            // LogTools.LogGreen("碰撞到了稻草人");
        }
    }

}