namespace Enemy {

    public interface IEnemy {


        /// <summary>
        ///     敌人受到伤害
        /// </summary>
        /// <param name="damage"></param>
        void TakeDamage(int damage, bool isCrit = false);

        /// <summary>
        /// 普通攻击
        /// </summary>
        void OrdinaryAttack();
    }

}