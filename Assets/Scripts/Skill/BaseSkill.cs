using System;
using System.Collections.Generic;
using Enemy;
using QFramework;
using Spine.Unity;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei;
using Event = Spine.Event;

namespace Skill {

    public class BaseSkill : MonoBehaviour, ISkill {

        /// <summary>
        /// 当前技能的计时器
        /// 记录从释放技能到现在的时间
        /// </summary>
        protected float timer;

        [HideInInspector]
        public LayerMask layerMask = 0;

        /// <summary>
        /// 是否初始化 如果初始化了为true 否则为false
        /// </summary>
        protected bool isInit;

        protected SkeletonAnimation skeletonAnimation;
        public Collider2D spineCollider;

        /// <summary>
        /// 是否为自动获取Spine动画组件 如果是 则在Oninit的时候自动获取
        /// 为false的时候需要手动在子类中获取
        /// </summary>
        public bool IsAutoGetSpineAssembly;

        /// <summary>
        /// 是否是持续技能 持续技能每秒进行检测
        /// </summary>
        protected bool IsSustainedSkill;


        /// <summary>
        /// 伤害间隔 如果 IsSustainedSkill 为true 则每 damageInterval 秒造成一次伤害
        /// </summary>
        public float damageInterval = 0.3f;

        /// <summary>
        /// 技能所攻击到的敌人列表
        /// </summary>
        protected List<IEnemy> enemyList = new();

        /// <summary>
        /// 技能的持续时间 如果不为 0 则在技能释放后 skillDuration 秒后销毁
        /// </summary>
        public float skillDuration = 0f;


        public virtual void Awake() {
            LogTools.LogGreen("BaseSkill Awake");
            OnInit();
        }

        public virtual void OnInit() {
            LogTools.LogGreen("BaseSkill OnInit");


            if (IsAutoGetSpineAssembly) {
                skeletonAnimation = GetComponentInChildren<SkeletonAnimation>();
                // spineCollider = GetComponent<Collider2D>();
                SpineTools.RegisterSpineEvent(skeletonAnimation, (e) => { ReceiveSpineEvent(e); });
                SpineTools.RegisterSpineAnimationEndEvent(skeletonAnimation, (e) => { SpineAnimationEndEvent(e); });
            }

            if (isInit) {
                return;
            }

            // spineCollider.OnCollisionEnter2DAsObservable().Subscribe(e=>Enter(e.collider));
            // spineCollider.OnCollisionExit2DAsObservable().Subscribe(e=>Exit(e.collider));
            // spineCollider.OnCollisionStay2DAsObservable().Subscribe(e=>Stay(e.collider));

            if (layerMask.value == 0) {
                layerMask = LayerMask.GetMask("Enemy");
            }
        }

        public virtual void Start() { }

        /// <summary>
        ///  骨骼动画结束事件
        /// </summary>
        /// <param name="o"></param>
        public virtual void SpineAnimationEndEvent(object o) { }


        private void ReceiveSpineEvent(Event eventData) {
            if (string.Equals(eventData.String, "damage")) {
                LogTools.LogGreen($"收到技能攻击事件 : damage");
                SpineDamageEvent();
            }

            if (string.Equals(eventData.String, "sustainedStart")) {
                SpineSustainedStartEvent();
            }

            if (string.Equals(eventData.String, "sustainedEnd")) {
                SpineSustainedEndEvent();
            }

        }

        /// <summary>
        /// Spine技能持续技能结束事件
        /// </summary>
        protected void SpineSustainedEndEvent() {
            IsSustainedSkill = false;
        }

        /// <summary>
        /// Spine技能持续技能开始事件
        /// </summary>
        protected void SpineSustainedStartEvent() {
            IsSustainedSkill = true;
        }


        /// <summary>
        /// 收到damage事件的回调
        /// </summary>
        public virtual void SpineDamageEvent() {
            SetTargetEnemyList();
        }


        public virtual void SetTargetEnemyList() {
            enemyList.Clear();

            //获取到 spineCollider 所碰撞到的所有敌人
            // Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, spineCollider.bounds.extents.x, layerMask);
            List<Collider2D> colliders = new();
            Physics2D.OverlapCollider(spineCollider, new ContactFilter2D(), colliders);

            colliders.ForEach(e => { LogTools.LogGreen(e.name); });


            //获取当前spineCollider 所碰撞到的所有敌人
            foreach (Collider2D collider in colliders) {
                IEnemy enemy = collider.transform.GetComponent<IEnemy>();
                if (enemy != null) {
                    if (!enemyList.Contains(enemy)) {
                        enemyList.Add(enemy);
                    }
                }
            }

        }


        public virtual void Update() {
            if (IsSustainedSkill) {
                // 每 damageInterval 秒造成一次伤害
                timer += Time.deltaTime; // 增加计时器

                if (timer >= damageInterval) {
                    // 重置计时器
                    timer = 0f;
                    ContinuousTriggering();
                }
            }

            if (skillDuration > 0) {
                skillDuration -= Time.deltaTime;
                if (skillDuration <= 0) {
                    SkillDurationEnd();
                }

            }

        }


        /// <summary>
        /// 技能持续时间结束后的方法
        /// </summary>
        public virtual void SkillDurationEnd() {

            SkillRecovery();
        }

        /// <summary>
        /// 技能回收到对象池
        /// </summary>
        public virtual void SkillRecovery() {
            gameObject.DestroySelfGracefully();
        }


        /// <summary>
        /// 持续触发的虚方法 如果是持续技能则每 damageInterval 秒触发一次
        /// </summary>
        public virtual void ContinuousTriggering() {
            SetTargetEnemyList();
        }

        //
        // public SkillAttribute skillAttribute;
        // public virtual void SetSkillAttribute(SkillAttribute _skillAttribute) {
        //     skillAttribute = _skillAttribute;
        // }
        //


        public virtual void OnEnable() {
            timer = 0f;
        }


        public virtual void SkillStart(BaseSkillSO skillSo,Vector2 startPosition) { }
    }

}