using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class SettingPanelData : UIPanelData { }

    public partial class SettingPanel : UIPanel {
        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as SettingPanelData ?? new SettingPanelData();
        }

        protected override void OnOpen(IUIData uiData = null) {
            Button_Back.onClick.AddListener(() => { CloseSelf(); });
        }


        /// <summary>
        ///  todo: 播放窗口打开动画 
        /// </summary>
        public void PlayWindowOpenAnimation() {
            CanvasGroup canvasGroup = this.GetOrAddComponent<CanvasGroup>();
            canvasGroup.alpha = 0;

            DOTween.To(() => canvasGroup.alpha, x => canvasGroup.alpha = x, 1, 0.3f).OnComplete(() => { });
        }

        protected override void OnShow() {
            PlayWindowOpenAnimation();
        }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}