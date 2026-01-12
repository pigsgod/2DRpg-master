using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class RunePanelData : UIPanelData { }

    public partial class RunePanel : UIPanel {

        public InventoryPanel InventoryPanel;

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as RunePanelData ?? new RunePanelData();

            Button_Back.onClick.AddListener(() => { CloseSelf(); });
            InventoryPanel.Init();
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() {
            InventoryPanel.RefreshUI();
        }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}