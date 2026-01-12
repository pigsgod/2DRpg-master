using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class DebugPanelData : UIPanelData { }

    public partial class DebugPanel : UIPanel {

        private void InitBtnEvents() {
            Btn_获取所有物品到背包.onClick.AddListener(() => {
                List<InventorySlot> equipContainer = GameDataManager.Instance.PlayerInventoryData.EquipContainer;

                for (int i = 0; i < equipContainer.Count; i++) {
                    equipContainer[i] = new InventorySlot();
                }

                ItemDataBaseManager.Instance.inventoryDatabaseAllSo.list.ForEach(e => { InventoryManager.Instance.AddItem(new InventoryItem(e,Random.Range(1,10))); });
            });
        }

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as DebugPanelData ?? new DebugPanelData();

            Btn_Close.onClick.AddListener(() => { CloseSelf(); });
            InitBtnEvents();
        }


        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}