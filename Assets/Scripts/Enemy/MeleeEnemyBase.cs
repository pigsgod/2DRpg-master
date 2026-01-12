using System;
using System.Collections;
using System.Threading;
using Assets.FantasyMonsters.Scripts;
using Cysharp.Threading.Tasks;
using Enemy;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Xiaobei.EnemyEnum;
using XiaoBei.Enemy.Config;

namespace XiaoBei.Enemy {


    /// <summary>
    /// 近战敌人基类
    /// </summary>
    public class MeleeEnemyBase : BaseEnemy {

        public override void Start() {
            base.Start();
        }

        // [Button]
        // public void 设置死亡() {
        //     // monster.Die();
        //     monster.Spring();
        // }
        //
        // [Button]
        // public void 设置动画(MonsterState monsterState) {
        //     monster.SetState(monsterState);
        // }

        public override void PlayIdleAnimation() {
            // base.PlayIdleAnimation();
            LogTools.LogGreen(name + "___播放待机动画");
            // if (EnemyAttributeStateScriptableConfig.defaultEnemyAnimatonMode == EnemyAnimatonMode.ShadowAnimation) {
            //     animator.SetBool("isMoving", false);
            // }
            //动画初始化
            if (EnemyConfigSo.defaultEnemyAnimatonMode == EnemyAnimatonMode.FantasyAnimation) {
                monster.SetState(MonsterState.Idle);
                monster.SetHead(0);
                // animator.SetInteger("State", 2);
            }
        }


        public override void PlayMoveAnimation() {
            // LogTools.LogGreen( "播放移动动画");
            // if (EnemyAttributeStateScriptableConfig.defaultEnemyAnimatonMode == EnemyAnimatonMode.ShadowAnimation) {
            // animator.SetBool("isMoving", true);
            // }
            if (EnemyConfigSo.defaultEnemyAnimatonMode == EnemyAnimatonMode.FantasyAnimation) {
                // animator.SetInteger("State", 3);
                monster.SetState(MonsterState.Run);
            }
        }


        public override void PlayAttackAnimation() {
            // LogTools.LogGreen( "播放攻击动画");
            // if (EnemyAttributeStateScriptableConfig.defaultEnemyAnimatonMode == EnemyAnimatonMode.ShadowAnimation) {
            // animator.SetBool("isMoving", false);
            // animator.SetTrigger("attack");
            // OnAttack();
            // }
            if (EnemyConfigSo.defaultEnemyAnimatonMode == EnemyAnimatonMode.FantasyAnimation) {
                monster.SetHead(1);
                monster.Attack();
                // animator.SetTrigger("Attack");
                // animator.SetInteger("State", 1);
            }

            OnShowAttackBox();
        }

        public override void PlayDeadAnimation() {
            // LogTools.LogGreen( "播放死亡动画");
            // if (EnemyAttributeStateScriptableConfig.defaultEnemyAnimatonMode == EnemyAnimatonMode.ShadowAnimation) {
            // animator.SetBool("isMoving", false);
            // }
            base.PlayDeadAnimation();
            if (EnemyConfigSo.defaultEnemyAnimatonMode == EnemyAnimatonMode.FantasyAnimation) {
                // animator.SetInteger("State", 9);
                monster.Die();
            }
        }

        public override void OnMonsterAnimationEvent(string eventName) {
            base.OnMonsterAnimationEvent(eventName);
            // if (eventName == "Attack") {
            //     OnShowAttackBox();
            // }
        }


        //
        // private void FixedUpdate() {
        //     //输出 当前和 player的距离
        //     float distance = Vector3.Distance(transform.position, GameLayerController.Instance.PlayerController.transform.position);
        //
        //     LogTools.LogGreen("当前和 player的距离" + distance);
        // }


    }

}