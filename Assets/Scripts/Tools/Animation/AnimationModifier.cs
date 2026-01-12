#region

using UnityEngine;

#endregion

public class AnimationModifier : StateMachineBehaviour {

    public float AnimationSpeed = 1f;

    protected bool _enteredState = false;
    protected float _initialSpeed;

    /// <summary>
    ///     进入状态时，我们修改速度和起始位置
    /// </summary>
    /// <param name=“animator”></param>
    /// <param name=“stateInfo”></param>
    /// <param name=“layerIndex”></param>
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        _initialSpeed = animator.speed;
        animator.speed = AnimationSpeed;

        if (!_enteredState) {
            animator.Play(stateInfo.fullPathHash, layerIndex);
        }

        _enteredState = !_enteredState;
    }

    /// <summary>
    ///     在状态退出时，恢复速度
    /// </summary>
    /// <param name=“animator”></param>
    /// <param name=“stateInfo”></param>
    /// <param name=“layerIndex”></param>
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
        base.OnStateExit(animator, stateInfo, layerIndex);
        animator.speed = _initialSpeed;
    }
}