using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;

namespace XiaoBei {

    public class MessageBoxPanelData : UIPanelData {
        public string textContent;
        public Action onBtn1Call;
        public Action onBtn2Call;
        public string btn1Text;
        public string btn2Text;
    }

    public partial class MessageBoxPanel : UIPanel {
        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as MessageBoxPanelData ?? new MessageBoxPanelData();
            SetDrag(false);
            Btn_Green.Hide();
            Btn_Gray.Hide();
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() {
            if (mData.btn1Text.IsNotNullAndEmpty()) {
                Btn_Green.Show();
                Btn_Green.transform.Find("Text_Value").GetComponent<TMP_Text>().text = mData.btn1Text;
                Btn_Green.onClick.AddListener(() => {
                    mData?.onBtn1Call?.Invoke();
                    CloseSelf();
                });
            }

            if (mData.btn2Text.IsNotNullAndEmpty()) {
                Btn_Gray.Show();
                Btn_Gray.transform.Find("Text_Value").GetComponent<TMP_Text>().text = mData.btn2Text;
                Btn_Gray.onClick.AddListener(() => {
                    mData?.onBtn2Call?.Invoke();
                    CloseSelf();
                });
            }

            Text_Content.text = mData.textContent;
        }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}