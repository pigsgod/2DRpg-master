using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class SelectLevelPanelData : UIPanelData { }

    public partial class SelectLevelPanel : UIPanel {

        public LevelDetailPop levelDetailPop;

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as SelectLevelPanelData ?? new SelectLevelPanelData();
            Button_Back.onClick.AddListener(() => { CloseSelf(); });
        }

        protected override void OnOpen(IUIData uiData = null) {
            Btn_Stage_1.onClick.AddListener(() => { levelDetailPop.ShowPop(1); });
            Btn_Stage_2.onClick.AddListener(() => { levelDetailPop.ShowPop(2); });

        }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}