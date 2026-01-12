using UnityEngine;
using UnityEngine.UI;
using QFramework;
using UnityEngine.SceneManagement;
using XiaoBei.Tools;

namespace XiaoBei {

    public class MainPanelData : UIPanelData { }

    public partial class MainPanel : UIPanel {
        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as MainPanelData ?? new MainPanelData();


            Btn_Play.onClick.AddListener(() => { UIKit.OpenPanel<SelectStagePanel>(); });

            Button_Top_Setting.onClick.AddListener(() => { UIKit.OpenPanel<SettingPanel>(); });

            Btn_Rune.onClick.AddListener(() => { UIKit.OpenPanel<RunePanel>(); });
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}