using System.Collections.Generic;
using DG.Tweening;
using Enemy;
using QFramework;
using Spine.Unity;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using XiaoBei;

namespace Skill {

    /// <summary>
    /// 黑洞技能
    /// </summary>
    public class BlackHoleSkill : SpineSkill {


        private List<SkeletonAnimation> blackHoleList = new();

        public SkeletonAnimation blackHolePrefab;

        //定义旋转速度
        public float rotateSpeed = 100f;

        public override void OnInit() {
            IsAutoGetSpineAssembly = false;
            base.OnInit();

            if (blackHolePrefab.IsNull()) {
                LogTools.LogError("黑洞技能的预制体为空");
            }

        }

        public override void SkillStart(BaseSkillSO skillSo,Vector2 startPosition) {
            blackHoleList.Clear();
            //黑洞技能的持续时间
            skillDuration = 5f;
            //黑洞球的数量
            int blackHoleCount = 6;
            // 黑洞技能的半径
            float radius = 4f;
            // Vector2 playerPosition = GameLayerController.Instance.PlayerController.Position2D();

            float angleIncrement = 360f / blackHoleCount; // 计算每个技能之间的角度增量
            for (int i = 0; i < blackHoleCount; i++) {
                SkeletonAnimation blackSkeletonAnimation = blackHolePrefab.InstantiateWithParent(this).Show();
                blackHoleList.Add(blackSkeletonAnimation);

                float angle = i * angleIncrement; // 计算当前火球技能的角度
                float x = radius * Mathf.Cos(angle * Mathf.Deg2Rad); // 计算火球技能在x轴上的位置
                float y = radius * Mathf.Sin(angle * Mathf.Deg2Rad); // 计算火球技能在y轴上的位置

                blackSkeletonAnimation.transform.Position2D(new Vector2(x, y));
                //注册每一个碰撞体的事件
                blackSkeletonAnimation.OnTriggerEnter2DAsObservable().Subscribe(e => { SkillDamage(e); }).AddTo(this);
            }

            transform.Position2D(startPosition);
            transform.LocalScale(Vector3.zero);
            transform.DOScale(1f, 0.5f);


        }

        private void SkillDamage(Collider2D other) {
            if (other.IsEnemyByTag()) {
                other.GetComponent<IEnemy>().TakeDamage(Random.Range(1, 10), Random.Range(0, 100) < 30);
            }
        }

        public override void Update() {
            //始终跟随玩家移动

            base.Update();
            transform.Position2D(GameLayerController.Instance.PlayerController.Position2D());
            //当前物体 按照Z轴旋转
            transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);
        }

        public override void SkillDurationEnd() {
            transform.DOScale(0f, 0.5f).OnComplete(base.SkillDurationEnd);
        }
    }

}