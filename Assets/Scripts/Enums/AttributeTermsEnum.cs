#region

using System.ComponentModel;
using Sirenix.OdinInspector;

#endregion

namespace XiaoBei {

    /// <summary>
    ///     附加装备属性
    /// </summary>
    public enum AttributeTermsEnum {
        [Description("生命值上限")]
        [LabelText("生命值上限")]
        /// <summary>
        /// 生命值上限
        /// </summary>
        MaxHp,

        [Description("每秒生命值回复")]
        [LabelText("每秒生命值回复")]
        /// <summary>
        /// 每秒生命值回复
        /// </summary>
        HpRegenPerSecond,

        [Description("力量")]
        [LabelText("力量")]
        /// <summary>
        /// 力量
        /// </summary>
        Strength,

        [Description("敏捷")]
        [LabelText("敏捷")]
        /// <summary>
        /// 敏捷
        /// </summary>
        Agility,

        [Description("智力")]
        [LabelText("智力")]
        /// <summary>
        /// 智力
        /// </summary>
        Intelligence,

        [Description("魔力值上限")]
        [LabelText("魔力值上限")]
        /// <summary>
        /// 魔力值上限
        /// </summary>
        MaxMp,

        [Description("每秒魔力值回复")]
        [LabelText("每秒魔力值回复")]
        /// <summary>
        /// 每秒魔力值回复
        /// </summary>
        MpRegenPerSecond,

        [Description("物理攻击力")]
        [LabelText("物理攻击力")]
        /// <summary>
        /// 物理攻击力
        /// </summary>
        PhysicalAttack,

        [Description("法术攻击力")]
        [LabelText("法术攻击力")]
        /// <summary>
        /// 法术攻击力
        /// </summary>
        MagicAttack,

        [Description("物理吸血")]
        [LabelText("物理吸血")]
        /// <summary>
        /// 物理吸血
        /// </summary>
        PhysicalVamp,

        [Description("法术吸血")]
        [LabelText("法术吸血")]
        /// <summary>
        /// 法术吸血
        /// </summary>
        MagicVamp,

        [Description("防御力")]
        [LabelText("防御力")]
        /// <summary>
        /// 防御力
        /// </summary>
        Defense,

        [Description("物理暴击几率")]
        [LabelText("物理暴击几率")]
        /// <summary>
        /// 物理暴击几率
        /// </summary>
        PhysicalCritChance,

        [Description("物理暴击伤害")]
        [LabelText("物理暴击伤害")]
        /// <summary>
        /// 物理暴击伤害
        /// </summary>
        PhysicalCritDamage,

        [Description("魔法暴击几率")]
        [LabelText("魔法暴击几率")]
        /// <summary>
        /// 魔法暴击几率
        /// </summary>
        MagicCritChance,

        [Description("魔法暴击伤害")]
        [LabelText("魔法暴击伤害")]
        /// <summary>
        /// 魔法暴击伤害
        /// </summary>
        MagicCritDamage,

        [Description("攻击速度")]
        [LabelText("攻击速度")]
        /// <summary>
        /// 攻击速度
        /// </summary>
        AttackSpeed,

        [Description("移动速度")]
        [LabelText("移动速度")]
        /// <summary>
        /// 移动速度
        /// </summary>
        MoveSpeed,

        [Description("投射物数量增加")]
        [LabelText("投射物数量增加")]
        /// <summary>
        /// 投射物数量
        /// </summary>
        ProjectilesNumber,

        [Description("投射物穿透次数")]
        [LabelText("投射物穿透次数")]
        /// <summary>
        /// 投射物穿透次数
        /// </summary>
        ProjectilesPenetrationCount,

        [LabelText("圣光爆炸技能伤害提升")]
        HolyLightExplosionSkillDamage,

        [LabelText("圣光爆炸技能范围提升")]
        HolyLightExplosionSkillRange,

        [LabelText("圣光爆炸技能冷却时间减少")]
        HolyLightExplosionSkillCoolDown,

        [LabelText("飞刃乱舞技能伤害提升")]
        FlyingBladeDanceSkillDamage,

        [LabelText("飞刃乱舞技能冷却时间减少")]
        FlyingBladeDanceSkillCoolDown,

        [LabelText("飞刃乱舞技能范围提升")]
        FlyingBladeDanceSkillRange,

        [LabelText("黑洞技能伤害提升")]
        BlackHoleSkillDamage,

        [LabelText("黑洞技能冷却时间减少")]
        BlackHoleSkillCoolDown,

        [LabelText("黑洞技能范围提升")]
        BlackHoleSkillRange,

        [LabelText("黑洞技能持续时间提升")]
        BlackHoleSkillDuration,

        [LabelText("风暴领域技能伤害提升")]
        StormFieldSkillDamage,

        [LabelText("风暴领域技能冷却时间减少")]
        StormFieldSkillCoolDown,

        [LabelText("风暴领域技能范围提升")]
        StormFieldSkillRange,

        [LabelText("金币获取量")]
        GoldGet,

        [LabelText("经验获取量")]
        ExpGet,

        [LabelText("击中恢复生命")]
        LifeOnHit,

        [LabelText("击中恢复魔力")]
        ManaOnHit,

        [LabelText("荆棘")]
        Thorns,

        [LabelText("伤害加深")]
        AmplifyDamage


    }

}