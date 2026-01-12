using UnityEngine;

namespace XiaoBei {

    public struct EnemyDataStruct {


        [Header("怪物等级")] public int enemyLevel;

        [Header("怪物最大血量")] public long maxHealth;

        [Header("移动速度 闲置状态下的")] public float moveSpeed; // 移动速度

        [Header("跑步速度 找到目标后的速度")] public float runSpeed; // 跑步速度

        [Header("攻击伤害")] public long attackDamage; // 攻击伤害

        [Header("攻击间隔")] public float attackInterval; // 攻击间隔

        [Header("死亡后增加的Exp")] public int deadExp;

        private const float BASE_MOVE_SPEED = 1f; // 基础移动速度
        private const float BASE_RUN_SPEED = 1.5f; // 基础跑步速度
        private const float BASE_ATTACK_INTERVAL = 1f; // 基础攻击间隔
        private const long BASE_MAX_HEALTH = 100; // 基础最大血量
        private const long BASE_ATTACK_DAMAGE = 10; // 基础攻击伤害
        private const int BASE_DEAD_EXP = 50; // 基础死亡经验值

        // 增长比率
        private const float MAX_HEALTH_INCREASE_RATIO = 1.35f; // 最大血量增长比率
        private const float ATTACK_DAMAGE_INCREASE_RATIO = 1.25f; // 攻击伤害增长比率
        private const int DEAD_EXP_INCREASE_PER_LEVEL = 100; // 每级死亡经验值增加量

        public EnemyDataStruct(int enemyLevel) : this() {
            this.enemyLevel = enemyLevel;
            CalculateEnemyData();
        }

        public void CalculateEnemyData() {
            // 根据敌人等级计算最大血量
            maxHealth = (long)(BASE_MAX_HEALTH * (enemyLevel + Random.Range(1f, 5f)) * (3 + Random.Range(1f, 2f)));

            //todo 未完成
            // 根据敌人等级计算攻击伤害
            attackDamage = (long)(BASE_ATTACK_DAMAGE * Mathf.Pow(ATTACK_DAMAGE_INCREASE_RATIO, enemyLevel));
            // 根据敌人等级计算死亡经验值
            deadExp = BASE_DEAD_EXP + DEAD_EXP_INCREASE_PER_LEVEL * enemyLevel;

            // 移动速度和攻击间隔保持不变
            moveSpeed = BASE_MOVE_SPEED;
            runSpeed = BASE_RUN_SPEED;
            attackInterval = BASE_ATTACK_INTERVAL;
        }



    }

}