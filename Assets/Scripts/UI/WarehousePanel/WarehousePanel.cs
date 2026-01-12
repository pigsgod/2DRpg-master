using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class WarehousePanelData : UIPanelData {
        public int warehouseType = 0;
    }

    public partial class WarehousePanel : UIPanel {

        [SerializeField] private List<EmptySlot> AllSlots = new();

        /// <summary>
        /// 仓库页码 默认从1开始 最高5页
        /// </summary>
        private int currentTabIndex = 0;



        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as WarehousePanelData ?? new WarehousePanelData();

            WarehouseManager.Instance.SetWarehouseType(mData.warehouseType);

            Btn_Close.onClick.AddListener(CloseSelf);

            Btn_Tab_1.onClick.AddListener((() => {
                SwitchTab(1); // 切换到1页
            }));
            Btn_Tab_2.onClick.AddListener((() => {
                SwitchTab(2); // 切换到2页
            }));
            Btn_Tab_3.onClick.AddListener((() => {
                SwitchTab(3); // 切换到3页
            }));
            Btn_Tab_4.onClick.AddListener((() => {
                SwitchTab(4); // 切换到4页
            }));
            Btn_Tab_5.onClick.AddListener((() => {
                SwitchTab(5); // 切换到5页
            }));

            InitUI();
            SwitchTab(1);

            EnumEventSystem.Global.Register(UIEventEnum.RefreshWarehouseUI, OnRefreshWarehouseUI)
                           .UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        private void OnRefreshWarehouseUI(int arg1, object[] arg2) {
            RefreshWarehousePage(currentTabIndex);
        }

        /// <summary>
        /// 初始化格子
        /// </summary>
        private void InitUI() {
            for (var i = 0; i < WarehouseManager.Instance.MaximumNumberOfSquaresPerPage; i++) {
                ObjectPoolManager.Instance.GetGameObjectByType<EmptySlot>().Parent(Go_Content).Show().LocalScaleIdentity().Self(self => {
                    self.SlotPositionEnum = SlotPositionEnum.Warehouse;
                    self.name = "Slot_" + i;
                    self.index = i;
                    AllSlots.Add(self);
                });
            }
        }


        private void SwitchTab(int tabIndex) {
            if (currentTabIndex == tabIndex) {
                return;
            }

            currentTabIndex = tabIndex;
            // 隐藏所有选项卡的焦点线和内容
            Btn_Tab_1.transform.Find("LineFocus").Hide();
            Btn_Tab_2.transform.Find("LineFocus").Hide();
            Btn_Tab_3.transform.Find("LineFocus").Hide();
            Btn_Tab_4.transform.Find("LineFocus").Hide();
            Btn_Tab_5.transform.Find("LineFocus").Hide();
            Button btnTab = null;
            switch (tabIndex) {
                case 1:
                    btnTab = Btn_Tab_1;
                    break;
                case 2:
                    btnTab = Btn_Tab_2;
                    break;
                case 3:
                    btnTab = Btn_Tab_3;
                    break;
                case 4:
                    btnTab = Btn_Tab_4;
                    break;
                default:
                    btnTab = Btn_Tab_5;
                    break;
            }

            if (btnTab.IsNotNull()) {
                btnTab.transform.Find("LineFocus").Show();
                RefreshWarehousePage(tabIndex);
            }

        }

        /// <summary>
        /// 打开仓库页面
        /// </summary>
        /// <param name="tabIndex">仓库的第几页下标</param>
        private void RefreshWarehousePage(int tabIndex) {
            List<InventorySlot> inventorySlots = WarehouseManager.Instance.GetWarehouseContainerData(tabIndex);
            if (inventorySlots.IsNullOrEmpty()) {
                return;
            }

            for (int i = 0; i < AllSlots.Count; i++) {
                EmptySlot e = AllSlots[i];
                e.Clear();
                //根据 tabIndex 填充 下标
                e.index = (tabIndex - 1) * 42 + i;
            }


            for (int i = 0; i < inventorySlots.Count; i++) {
                InventorySlot slot = inventorySlots[i];
                if (slot.IsNull()) {
                    continue;
                }

                EmptySlot emptySlot = AllSlots[i];
                emptySlot.SetData(slot);
            }


        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() {
            //打开背包
            UIKit.OpenPanel<InventoryPanel>();
        }

        protected override void OnHide() { }

        protected override void OnClose() {
            //页面关闭时候 回收所有格子
            foreach (EmptySlot emptySlot in AllSlots) {
                emptySlot.gameObject.RecycleToPool();
            }
        }
    }

}