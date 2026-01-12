using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace XiaoBei {

    public class PickingItemPanelData : UIPanelData { }

    public partial class PickingItemPanel : UIPanel {


        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as PickingItemPanelData ?? new PickingItemPanelData();
            SetDragRectTransform(transform.Find("Popup_Frame").GetComponent<RectTransform>());
        }


        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }

        private List<PickingGoItem> _pickingGoItems = new();

        public void RefreshUI() {
            _pickingGoItems.ForEach(e => { e.gameObject.RecycleToPool(); });
            PickingItemManager.Instance.DropItems.ForEach(e => {
                PickingGoItem pickingGoItem = ObjectPoolManager.Instance.GetGameObjectByType<PickingGoItem>();
                pickingGoItem.transform.SetParent(Content);
                pickingGoItem.LocalIdentity();
                pickingGoItem.SetData(e);
                _pickingGoItems.Add(pickingGoItem);
            });

        }
    }

}