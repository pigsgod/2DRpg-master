using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class GameLogPanelData : UIPanelData { }

    public partial class GameLogPanel : UIPanel {

        private List<GameLogStruct> gameLogStructs => MessageManager.gameLogStructs;

        protected override void OnInit(IUIData uiData = null) {
            SetDrag(false);
            mData = uiData as GameLogPanelData ?? new GameLogPanelData();

            Btn_Close.onClick.AddListener(CloseSelf);
            Btn_Mask.onClick.AddListener(CloseSelf);

            //初始化滚动视图
            ScrollView.Init(ScrollRectCallBack);
            ScrollView.ShowList(gameLogStructs.Count);
            ScrollView.SetInitialIndex(gameLogStructs.Count);

        }

        private void ScrollRectCallBack(GameObject cell, int index) {
            GameLogStruct logStruct = gameLogStructs[index - 1];
            cell.GetComponent<Go_LogCell>().SetData(logStruct);
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}