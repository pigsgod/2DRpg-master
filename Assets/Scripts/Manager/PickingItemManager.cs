using System.Collections.Generic;
using QFramework;

namespace XiaoBei {

    public class PickingItemManager : Singleton<PickingItemManager> {

        private PickingItemManager() { }

        private List<DropItem> _dropItems = new();

        public List<DropItem> DropItems => _dropItems;


        public void AddPickingUI(DropItem dropItem) {
            _dropItems.Add(dropItem);

            if (_dropItems.IsNotNullAndEmpty()) {
                UIKit.OpenPanel<PickingItemPanel>().RefreshUI();
            }


            // EnumEventSystem.Global.Send(UIEventEnum.AddPickingUI, dropItem);
        }

        // public void RefreshPickingUI() {
        //     _dropItems.ForEach(e => {
        //         PickingGoItem pickingGoItem = ObjectPoolManager.Instance.GetGameObjectByType<PickingGoItem>();
        //         pickingGoItem.transform.SetParent(Content);
        //     });
        // }

        public void RemovePickingUI(DropItem dropItem) {
            _dropItems.Remove(dropItem);

            //如果为空 则隐藏面板
            if (_dropItems.IsNullOrEmpty()) {
                UIKit.HidePanel<PickingItemPanel>();
                return;
            }

            UIKit.GetPanel<PickingItemPanel>().RefreshUI();
        }

    }

}