using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class SelectStagePanelData : UIPanelData { }

    public partial class SelectStagePanel : UIPanel {
        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as SelectStagePanelData ?? new SelectStagePanelData();
            Button_Back.onClick.AddListener(() => { CloseSelf(); });

            Btn_Stage_1.onClick.AddListener(() => {
                LogTools.LogGreen("点击了第一关");
                UIKit.OpenPanel<SelectLevelPanel>();
            });
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}