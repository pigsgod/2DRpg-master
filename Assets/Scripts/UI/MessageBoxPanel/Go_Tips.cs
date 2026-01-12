using DG.Tweening;
using UnityEngine;
using QFramework;
using TMPro;

namespace XiaoBei {

    public enum TipsType {
        Default,
        Red,
        Error,
        Yellow

    }

    public partial class Go_Tips : ViewController {

        private CanvasGroup canvasGroup => Go_Tips_Parent.GetComponent<CanvasGroup>();

        public void SetData(string tips, TipsType tipsType, float time = 2f) {
            HideAll();
            Transform tipsGo = null;
            switch (tipsType) {
                case TipsType.Default:
                    tipsGo = Tips_Default;
                    break;
                case TipsType.Red:
                    tipsGo = Tips_Red;
                    break;
                case TipsType.Error:
                    tipsGo = Tips_Error;
                    break;
                case TipsType.Yellow:
                    tipsGo = Tips_Yellow;
                    break;
            }

            if (tipsGo.IsNull()) {
                return;
            }

            tipsGo.Show();
            TMP_Text tmpText = tipsGo.Find("Text_Value").GetComponent<TMP_Text>();
            tmpText.text = tips;
            ShowTipsAnimation(time);

        }

        private Sequence seq;

        private void ShowTipsAnimation(float time) {
            seq.Kill();

            seq = DOTween.Sequence();
            seq.AppendCallback(() => {
                Go_Tips_Parent.transform.DOLocalMoveY(300f, 0.3f);
                canvasGroup.DOFade(1f, 0.3f);
            });
            seq.AppendInterval(0.3f);
            seq.AppendInterval(time);
            seq.AppendCallback(() => {
                Go_Tips_Parent.transform.DOLocalMoveY(450f, 0.3f);
                canvasGroup.DOFade(0f, 0.3f);
            });
            seq.AppendInterval(0.5f);
            seq.OnComplete(() => {
                Go_Tips_Parent.transform.DOLocalMoveY(0f, 0f);
                gameObject.RecycleToPool();
            });
        }

        private void HideAll() {
            canvasGroup.alpha = 0;
            Go_Tips_Parent.LocalPosition2D();
            Tips_Default.Hide();
            Tips_Red.Hide();
            Tips_Error.Hide();
            Tips_Yellow.Hide();
        }


    }

}