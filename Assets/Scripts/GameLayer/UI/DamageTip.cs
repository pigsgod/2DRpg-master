#region

using DG.Tweening;
using QFramework;
using UnityEngine;

#endregion

namespace XiaoBei {

    public partial class DamageTip : ViewController {

        public void ShowDamageTip(int damage, bool isCrit) {
            SetDrag(false);
            Txt_Value.transform.LocalIdentity();
            //显示漂浮文字 修改数值 如果没有产生暴击 则显示为白色 如果产生暴击 则显示为红色
            Txt_Value.text = damage.ToString();
            Txt_Value.color = isCrit ? Color.red : Color.white;
            //漂浮文字上升效果
            // Txt_Value.transform.DOLocalMoveY(1, 1).OnComplete(() => {
            //     Destroy(gameObject);
            // });


            //播放一个放大缩小的效果 并且向上漂浮
            Txt_Value.transform.DOScale(Vector3.one * 1.5f, 0.3f).OnComplete(() => { Txt_Value.transform.DOScale(Vector3.one, 0.3f); });
            Txt_Value.transform.DOLocalMoveY(Random.Range(100, 200), Random.Range(0.5f, 1f)).OnComplete(() => { gameObject.RecycleToPool(); });

        }
    }

}