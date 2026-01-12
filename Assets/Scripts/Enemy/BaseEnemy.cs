using System;
using Assets.FantasyMonsters.Scripts;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Enemy.Quest;
using QFramework;
using UniRx;
using UnityEngine;
using XiaoBei;
using Xiaobei.EnemyEnum;
using XiaoBei.Enemy.Config;
using Action = System.Action;


namespace Enemy {

    public class BaseEnemy : MonoBehaviour, IEnemy {

        [Header("青蓝色 探测寻路范围 距离玩家多远开始寻路 ")] public float detectionRange = 5f; // 检测范围
        [Header("红色 攻击范围 距离玩家多远开始攻击  ")] public float attackRange = 1f; // 攻击范围
        [Header("蓝色 Idle状态下随机移动的范围  ")] public Vector3 IdleMoveRange = new Vector2(3, 3);
        [Header("寻路 攻击 范围偏移量")] public Vector3 rangeOffset = Vector2.zero;
        [Header("是否在Idle状态下随机移动")] public bool IsIdleRadomMove = true;

        /// <summary>
        /// 怪物属性
        /// </summary>
        private EnemyConfigSO enemyConfigSo;

        public EnemyConfigSO EnemyConfigSo => enemyConfigSo;

        /// <summary>
        /// 有限状态机
        /// </summary>
        protected FSM<EnemyStateEnum> fsm = new();

        /// <summary>
        /// 怪物动画
        /// </summary>
        protected Animator animator;

        /// <summary>
        /// 初始位置
        /// </summary>
        protected Vector3 initialPosition;

        /// <summary>
        /// 当前是否在随机移动中
        /// </summary>
        protected bool isRandomMoveing = false;

        /// <summary>
        /// 随机移动的目标点
        /// </summary>
        protected Vector2 targetMovePosition;

        /// <summary>
        /// 攻击计时器
        /// </summary>
        protected float attackTimer;

        /// <summary>
        /// 怪物模型和脚本
        /// </summary>
        protected Monster monster;

        [Header("怪物模型")] protected GameObject Model;

        [Header("攻击Box")] protected Transform meleeAttackAreaTransform;

        protected Collider2D collider2D => transform.GetComponent<Collider2D>();

        /// <summary>
        /// 敌人中心点
        /// </summary>
        [HideInInspector]
        public GameObject centre;

        /// <summary>
        /// 血条
        /// </summary>
        private HealthBar HealthBar;

        /// <summary>
        /// 当前血量
        /// </summary>
        public long currentHp;

        /// <summary>
        ///     敌人是否死亡 死亡为true 未死亡为false
        /// </summary>
        private bool isDie;

        public bool IsDie => isDie;

        /// <summary>
        /// 存储了所有的SpriteRenderer
        /// </summary>
        private SpriteRenderer[] enemySpriteRenderers;


        /// <summary>
        /// 怪物初始化,只能初始化一次
        /// </summary>
        private bool isInit;


        public EnemyDataStruct enemyDataStruct;

        /// <summary>
        /// 初始化怪物
        /// </summary>
        public virtual void InitEnemy(int enemyLevel, EnemyConfigSO enemyConfigSo, Vector2 initEnemyPosition) {
            this.enemyConfigSo = enemyConfigSo;
            this.transform.localScale = this.enemyConfigSo.scale;
            CreateEnemyData(enemyLevel);
            if (isInit) {
                SetEnemySpritesAlpha(0f, 0f);
                ResetEnemy();
                return;
            }

            isInit = true;
            Model = transform.Find("Model").gameObject;
            animator = Model.GetComponent<Animator>();
            monster = Model.GetComponent<Monster>();
            centre = transform.Find("Centre").gameObject;
            enemySpriteRenderers = Model.GetComponentsInChildren<SpriteRenderer>();
            //每一帧执行
            Observable.EveryUpdate().Subscribe(_ => { UniRxUpdate(); }).AddTo(this);
            if (animator.IsNull()) {
                Debug.LogError($"{name} animator is null");
            }

            if (monster != null) {
                monster.OnEvent += OnMonsterAnimationEvent;
            }

            initialPosition = initEnemyPosition;

            if (enemyConfigSo.openFSM) {
                InitFSM();
            }

            ResetEnemy();
            InitAttackBox();

        }


        /// <summary>
        /// 创建敌人数据
        /// </summary>
        /// <param name="enemyLevel"></param>
        private void CreateEnemyData(int enemyLevel) {
            //如果是训练木桩 则设置固定的血量
            if (this.enemyConfigSo.enemyId.Equals("Enemy_0")) {
                enemyDataStruct = new EnemyDataStruct() {
                    maxHealth = 9999999999
                };
                return;
            }

            enemyDataStruct = new EnemyDataStruct(enemyLevel);

        }

        /// <summary>
        /// Unirx的Update方法
        /// 不管怪物是显示还是隐藏 都会执行
        /// </summary>
        private void UniRxUpdate() {
            return;
            // LogTools.LogGreen($"{this.name} UniRxUpdate  ..");
            if (isDie) {
                return;
            }

            //判断和玩家的距离
            float distance = Vector2.Distance(transform.position, GameLayerController.Instance.PlayerController.transform.position);
            //如果和玩家的距离大于30 则隐藏怪物 优化性能
            if (distance > 30f) {
                EnemyShowAndHide(1);
            } else {
                EnemyShowAndHide(0);
            }

        }

        /// <summary>
        /// 怪物显示和隐藏
        /// </summary>
        /// <param name="val"> 0 显示 1 隐藏</param>
        private void EnemyShowAndHide(int val) {
            if (val == 0) {
                gameObject.Show();
                HealthBar.Show();
            }

            if (val == 1) {
                gameObject.Hide();
                HealthBar.Hide();
            }
        }

        public virtual void Awake() {
            if (HealthBar.IsNull()) {
                HealthBar = transform.Find("EnemyCanvas").GetComponentInChildren<HealthBar>();
            }
        }

        public virtual void Start() { }

        public virtual void Update() {
            fsm.Update();
        }


        public virtual void OnMonsterAnimationEvent(string eventName) {
            LogTools.LogGreen($"{name} 收到动画事件 {eventName}");
        }


        /// <summary>
        /// 攻击计时器
        /// </summary>
        public virtual void AttackTiming() {
            attackTimer += Time.deltaTime;
            if (attackTimer > enemyDataStruct.attackInterval) {
                //时间间隔
                attackTimer = 0;
                PlayAttackAnimation();
                // OnAttack();
                return;
            }
        }


        /// <summary>
        /// idle状态下的随机移动
        /// </summary>
        /// <param name="arrivingAtTheDestinationCallback"> 到达目的地之后的回调</param>
        public virtual void IdleRandomMove(Action arrivingAtTheDestinationCallback = null) {
            //随机移动  移动范围不超过 IdleMoveRange
            if (!IsIdleRadomMove) {
                return;
            }

            if (!isRandomMoveing) {
                isRandomMoveing = true;
                float x = UnityEngine.Random.Range(-IdleMoveRange.x, IdleMoveRange.x);
                float y = UnityEngine.Random.Range(-IdleMoveRange.y, IdleMoveRange.y);
                Vector2 randomPosition = initialPosition + new Vector3(x, y);
                targetMovePosition = randomPosition;
            }

            if (targetMovePosition != Vector2.zero) {
                MoveTowardsTarget(targetMovePosition, false);
            }

            if (Vector2.Distance(transform.position, targetMovePosition) < 0.1f) {
                isRandomMoveing = false;
                arrivingAtTheDestinationCallback?.Invoke();
            }
        }

        /// <summary>
        /// 获取当前位置加上偏移量之后的位置
        /// </summary>
        /// <returns></returns>
        public Vector2 GetPositionAddOffset() {
            return transform.position + rangeOffset;
        }

        /// <summary>
        /// 自身朝着目标前进
        /// </summary>
        /// <param name="targetPosition"></param>
        protected void MoveTowardsTarget(Vector3 targetPosition, bool isRun = false) {
            //控制方向 面向 player
            Vector3 direction = targetPosition - transform.position;
            if (direction.x < 0) {
                //修改Rotation
                Model.transform.rotation = Quaternion.Euler(0, 0, 0);
            } else {
                Model.transform.rotation = Quaternion.Euler(0, 180, 0);
            }

            float moveSpeed;
            if (isRun) {
                moveSpeed = enemyDataStruct.runSpeed;
            } else {
                moveSpeed = enemyDataStruct.moveSpeed;
            }

            //移动
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }

        /// <summary>
        /// 两个目标点是否在攻击范围内
        /// </summary>
        /// <param name="position1"> 起始点 </param>
        /// <param name="position2"> 目标点 </param>
        /// <param name="range"> 范围 </param>
        /// <returns></returns>
        private bool IsPositionInRange(Vector2 position1, Vector2 position2, float range) {
            float distance = Vector3.Distance(position1, position2);
            return distance <= range;
        }

        public virtual void PlayMoveAnimation() { }

        public virtual void PlayIdleAnimation() { }

        public virtual void PlayAttackAnimation() { }

        public virtual void PlayDeadAnimation() { }

        /// <summary>
        /// 初始化攻击盒子
        /// </summary>
        public virtual void InitAttackBox() {
            if (meleeAttackAreaTransform == null || meleeAttackAreaTransform.IsNull()) {
                meleeAttackAreaTransform = transform.Find("MeleeAttackArea");
            }

            meleeAttackAreaTransform.OnTriggerEnter2DEvent(e => {
                if (e.IsPlayerByTag()) {
                    // enemyConfigSo.attackDamage 伤害浮动 在 0.8 - 1.2 之间
                    long damage = (long)(enemyDataStruct.attackDamage * UnityEngine.Random.Range(0.8f, 1.2f));

                    GameLayerController.Instance.PlayerController.TakeDamage(damage);
                }
            });
        }


        /// <summary>
        /// 普通攻击
        /// </summary>
        public void OrdinaryAttack() {
            LogTools.LogCyan(name + " :  普通打到玩家 伤害: " + enemyDataStruct.attackDamage);
        }


        /// <summary>
        /// 开启攻击盒子 3帧后关闭
        /// </summary>
        public virtual async void OnShowAttackBox() {
            if (meleeAttackAreaTransform.IsNull()) {
                Debug.LogError("meleeAttackAreaTransform is null");
                return;
            }

            meleeAttackAreaTransform.Show();
            // LogTools.LogGreen("开启攻击盒子");
            await UniTask.DelayFrame(3);
            meleeAttackAreaTransform.Hide();
            // LogTools.LogGreen("关闭攻击盒子");
        }


        /// <summary>
        ///     敌人受到伤害
        /// </summary>
        /// <param name="damage"></param>
        public virtual void TakeDamage(int damage, bool isCrit = false) {
            if (isDie) return;
            currentHp -= damage;
            DamageFeedbackManager.Instance.ShowDamageTip(damage, isCrit, centre.transform.position);
            HealthBar.UpdateHealthBar();
            monster.Spring();
            if (currentHp <= 0) {
                Die();
            }
        }

        /// <summary>
        ///     初始化血条
        /// </summary>
        private void InitHealtBar() {
            HealthBar.Show();
            HealthBar.SetData(this);
        }


        /// <summary>
        ///     敌人被攻击
        /// </summary>
        /// <param name="collider"></param>
        protected virtual void EnemyHit(Collider2D collider) {
            // LogTools.LogGreen("碰撞到了:" + this.name);
        }

        /// <summary>
        ///     敌人死亡
        /// </summary>
        public virtual void Die() {
            HealthBar.Hide();
            isDie = true;
            HealthBar.Recovery();
            fsm.ChangeState(EnemyStateEnum.Dead);
            collider2D.Enable(false);
            // hitBox.Hide();
            PlayDieDisappearAnimation();

            //发送死亡事件
            EnumEventSystem.Global.Send(GameEventEnum.EnemyDie, this);
            //发送任务事件
            EnumEventSystem.Global.Send(GameEventEnum.QuestCountChanges, QuestType.KillMonster, enemyConfigSo.enemyName);
        }

        Sequence dieSeq;
        /// <summary>
        /// 播放怪物死亡后消失动画
        /// </summary>
        private void PlayDieDisappearAnimation() {
            dieSeq = DOTween.Sequence();
            float duration = 0.5f;
            dieSeq.AppendInterval(1f);
            dieSeq.AppendCallback(() => { SetEnemySpritesAlpha(0, duration); });
            dieSeq.AppendInterval(duration);
            dieSeq.AppendCallback(() => { gameObject.RecycleToPool(); });
        }

        /// <summary>
        ///   设置怪物的透明度
        /// </summary>
        /// <param name="endValue"> 透明度 </param>
        /// <param name="duration"> 过渡时间 </param>
        public void SetEnemySpritesAlpha(float endValue, float duration) {
            enemySpriteRenderers.ForEach(e => { e.DOFade(endValue, duration); });
        }

        public virtual void OnEnable() {
            HealthBar?.Show();
        }

        private void OnDisable() {
            dieSeq.Kill();
            Transform[] bodys = Model.transform.GetComponentsInChildren<Transform>();
            bodys.ForEach(e => { e.LocalRotationIdentity(); });
            HealthBar?.Hide();
        }



        public virtual void OnDrawGizmosSelected() {
            // 绘制检测范围
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + rangeOffset, detectionRange);

            // 绘制攻击范围
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + rangeOffset, attackRange);

            // 绘制随机活动范围 IdleMoveRange
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position + rangeOffset, IdleMoveRange);

        }

        /// <summary>
        /// 重置怪物
        /// </summary>
        public void ResetEnemy() {
            transform.position = initialPosition;
            fsm.ChangeState(EnemyStateEnum.Idle);
            currentHp = enemyDataStruct.maxHealth;
            isDie = false;
            //如果已经初始化过了 则直接重置数据
            monster.SetState(MonsterState.Idle);
            collider2D.Enable(true);
            // hitBox.Show();
            LogTools.LogGreen($" --- 初始化 {name} idle 动画");
            SetEnemySpritesAlpha(1, 1.5f);
            InitHealtBar();
        }


#region FSM状态机部分

        /// <summary>
        ///  敌人的idle状态计时器 如果达到一定时间则进入巡逻状态
        /// </summary>
        private float idleTimer;

        /// <summary>
        /// 巡逻时间,如果巡逻时间到了则进入Idle状态
        /// 防止目标点无法到达怪物一直卡在巡逻状态
        /// </summary>
        private float patrolTimer = 5f;

        /// <summary>
        /// 初始化状态机
        /// </summary>
        public virtual void InitFSM() {
            FSM_Idle();
            FSM_Patrol();
            FSM_Walk();
            FSM_Attack();
            FSM_Dead();
            fsm.StartState(EnemyStateEnum.Idle); // 将初始状态设置为Idle状态
        }


        /// <summary>
        /// 空闲状态
        /// </summary>
        private void FSM_Idle() {
            // 定义Idle状态
            fsm.State(EnemyStateEnum.Idle)
               .OnEnter(() => {
                   // LogTools.LogBlue(this.name + "  进入Idle状态  ");
                   PlayIdleAnimation();
               })
               .OnUpdate(() => {
                   idleTimer += Time.deltaTime;
                   if (idleTimer > 2) {
                       //2秒后进入巡逻状态 互相切换
                       idleTimer = 0;
                       fsm.ChangeState(EnemyStateEnum.Patrol);
                   }

                   // 每帧检测是否有玩家在检测范围内
                   if (IsPositionInRange(GetPositionAddOffset(), GameLayerController.Instance.PlayerController.transform.position, detectionRange)) {
                       fsm.ChangeState(EnemyStateEnum.Walk);
                   }

               });
        }

        /// <summary>
        /// 巡逻状态
        /// </summary>
        private void FSM_Patrol() {
            fsm.State(EnemyStateEnum.Patrol).OnEnter(() => { PlayMoveAnimation(); }).OnUpdate(() => {
                patrolTimer += Time.deltaTime;
                if (patrolTimer > 5) {
                    patrolTimer = 0;
                    fsm.ChangeState(EnemyStateEnum.Idle);
                }

                // 每帧检测是否有玩家在检测范围内
                if (IsPositionInRange(GetPositionAddOffset(), GameLayerController.Instance.PlayerController.transform.position, detectionRange)) {
                    fsm.ChangeState(EnemyStateEnum.Walk);
                } else {
                    //如果在巡逻状态 移动到了目标点 则进入Idle状态
                    IdleRandomMove(() => { fsm.ChangeState(EnemyStateEnum.Idle); });
                }
            }).OnExit(() => {
                patrolTimer = 0f;
                isRandomMoveing = false;
            });
        }

        /// <summary>
        /// 移动状态
        /// </summary>
        private void FSM_Walk() {
            // 定义Walk状态
            fsm.State(EnemyStateEnum.Walk)
               .OnEnter(() => {
                   PlayMoveAnimation();
                   // LogTools.LogBlue(this.name + "  进入Walk状态  ");
               })
               .OnUpdate(() => {
                   // 如果是在walk状态,每帧向 player 移动
                   MoveTowardsTarget(GameLayerController.Instance.PlayerController.transform.position, true);
                   //如果距离小于攻击范围,则进入Attack状态
                   if (IsPositionInRange(GetPositionAddOffset(), GameLayerController.Instance.PlayerController.transform.position, attackRange)) {
                       fsm.ChangeState(EnemyStateEnum.Attack);
                   }

                   //如果距离大于检测范围,则进入Idle状态
                   if (!IsPositionInRange(GetPositionAddOffset(), GameLayerController.Instance.PlayerController.transform.position, detectionRange)) {
                       fsm.ChangeState(EnemyStateEnum.Idle);
                   }
               });
        }

        /// <summary>
        /// 攻击状态
        /// </summary>
        private void FSM_Attack() {
            // 定义Attack状态
            fsm.State(EnemyStateEnum.Attack)
               .OnEnter(() => {
                   PlayAttackAnimation();
                   // OnAttack();
                   Debug.Log("进入Attack状态");
               })
               .OnUpdate(() => {
                   // 检测是否超出攻击范围
                   AttackTiming();
                   if (!IsPositionInRange(GetPositionAddOffset(), GameLayerController.Instance.PlayerController.transform.position, attackRange)) {
                       fsm.ChangeState(EnemyStateEnum.Walk);
                   }
               })
               .OnExit(() => {
                   Debug.Log("退出 attack状态 停止攻击");
                   attackTimer = 0;
               });
        }

        /// <summary>
        /// 死亡状态
        /// </summary>
        private void FSM_Dead() {

            fsm.State(EnemyStateEnum.Dead)
               .OnEnter(() => { PlayDeadAnimation(); });
        }

#endregion

    }


    /// <summary>
    /// 怪物动画模式
    /// </summary>
    public enum EnemyAnimatonMode {
        /// <summary>
        /// 没有默认动画自己实现
        /// </summary>
        None,

        /// <summary>
        /// 暗影动画
        /// </summary>
        ShadowAnimation,

        /// <summary>
        /// 幻想动画
        /// </summary>
        FantasyAnimation
    }

}