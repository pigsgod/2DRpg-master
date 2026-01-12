#region

using System.ComponentModel;
using Sirenix.OdinInspector;

#endregion

namespace XiaoBei {

    /// <summary>
    ///     特殊附加装备属性
    /// </summary>
    public enum SpecialAttributeTermsEnum {

        [LabelText("攻击时，有{0}的几率使敌人直接减少{1}的当前生命值。")]
        SpecialId_1,

        [LabelText("攻击时，有{0}的几率释放连锁闪电，对最多{1}个敌人造成{2}的魔法伤害。")]
        SpecialId_2,

        [LabelText("赋予你额外你 {0} 攻击速度,移动速度")]
        SpecialId_3,

        [LabelText("对生命等于或少于 {0} 的敌人造成伤害时,敌人将直接死亡")]
        SpecialId_4,

        [LabelText("每击败一名敌人获得{0}点生命")]
        SpecialId_5,

        [LabelText("每击败一名敌人获得{0}点魔力")]
        SpecialId_6,

    }

}