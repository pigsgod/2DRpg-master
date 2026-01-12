#region

using QFramework;
using UnityEngine;
using XiaoBei;

#endregion

public class DamageFeedbackManager : MonoSingleton<DamageFeedbackManager> {


    /// <summary>
    ///     显示伤害反馈漂浮文字
    /// </summary>
    /// <param name="damage"></param>
    /// <param name="isCrit"></param>
    /// <param name="position"></param>
    public void ShowDamageTip(int damage, bool isCrit, Vector3 position) {
        ObjectPoolManager.Instance.GetGameObjectByType<DamageTip>().Parent(transform)
                         .Show()
                         .LocalIdentity()
                         .Position(position + new Vector3(0, 1f))
                         .Self(damageTip => { damageTip.GetComponent<DamageTip>().ShowDamageTip(damage, isCrit); });
    }
}