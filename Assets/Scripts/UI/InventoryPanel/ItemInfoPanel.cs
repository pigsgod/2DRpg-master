using Cysharp.Threading.Tasks;
using QFramework;
using UnityEngine;
using XiaoBei.Entity.Player;

namespace XiaoBei {

    public class ItemInfoPanelData : UIPanelData {
        public EmptySlot emptySlot;
        public InventoryItem inventoryItem;
        public CharacterEquipUIItem characterEquipUIItem;

    }

    public partial class ItemInfoPanel : UIPanel {

        public ItemInfo itemInfo_1;
        public ItemInfo itemInfo_2;

        protected override async void OnInit(IUIData uiData = null) {

            SetDrag(false);

            itemInfo_1.SetDrag(true);
            itemInfo_2.SetDrag(true);

            mData = uiData as ItemInfoPanelData ?? new ItemInfoPanelData();
            PlayerBaseInfoData playerBaseInfoData = GameDataManager.Instance.PlayerBaseInfoData;
            InventoryItem inventoryItem = mData.inventoryItem;

            Mask.onClick.AddListener(() => { CloseSelf(); });
            CanvasGroup canvasGroup = gameObject.AddComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            itemInfo_1.Hide();


            // if (inventoryItem.inventoryItemTypeEnum == InventoryItemTypeEnum.Equip) {
            //     InventoryItem currentEquip = playerCharacterProperty.GetCurrentEquip(inventoryItem.equipPartTypeEnum);
            //     if (currentEquip.IsNotNull()) {
            //         if (currentEquip != inventoryItem) {
            //             itemInfo_1.SetData(currentEquip, mData.emptySlot, this);
            //             itemInfo_1.SetToWearPreview();
            //             itemInfo_1.Show();
            //         }
            //     }
            // }

            //如果当前是装备加工界面
            // if (UIKit.GetPanel<EquipmentProcessingPanel>() != null) {
            //     itemInfo_1.Hide();
            // }


            itemInfo_2.SetData(inventoryItem, mData.emptySlot, this, mData.characterEquipUIItem);
            //这里因为自动布局的问题 目前只能这样处理 以后再想办法 有点蠢
            await UniTask.DelayFrame(1);
            gameObject.Hide();
            await UniTask.DelayFrame(1);
            gameObject.Show();
            await UniTask.DelayFrame(1);
            gameObject.Hide();
            await UniTask.DelayFrame(1);
            gameObject.Show();
            // UpdatePosition();
            canvasGroup.alpha = 1;
        }

        private void UpdatePosition() {
            Vector3 currentMousePosition = Input.mousePosition;
            RectTransform item2Rect = itemInfo_2.GetComponent<RectTransform>();

            Vector3[] corners = new Vector3[4];
            item2Rect.GetLocalCorners(corners);
            float width = corners[3].x - corners[0].x;
            float height = corners[1].y - corners[0].y;

            Vector2 mouseToCanvasPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                UIRoot.Instance.GetComponent<RectTransform>(),
                currentMousePosition,
                UIRoot.Instance.GetComponent<Canvas>().worldCamera,
                out mouseToCanvasPosition);

            //默认设置锚点为左上角
            item2Rect.pivot = new Vector2(0, 1);

            // 获取屏幕的宽高
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            //如果item2的超出了右边界
            LogTools.LogBlue($"{currentMousePosition.x + width}  : {screenWidth}");
            //超出右边界
            bool BeyondTheRightBoundary = false;
            //超出左边界
            bool BeyondTheLeftBoundary = false;
            //超出上边界
            bool BeyondTheTopBoundary = false;
            //超出下边界
            bool BeyondTheBottomBoundary = false;

            // 如果超出了右边界
            if (currentMousePosition.x + width > screenWidth) {
                LogTools.LogYellow($"超出了右边界");
                BeyondTheRightBoundary = true;
                //设置锚点为右边界
                item2Rect.pivot = new Vector2(1, 0);
            }

            // 如果超出了左边界
            if (currentMousePosition.x - width < 0) {
                LogTools.LogYellow($"超出了左边界");
                BeyondTheLeftBoundary = true;
                //设置锚点为左边界
                item2Rect.pivot = new Vector2(0, 0);
            }

            // // 如果超出了上边界
            if (currentMousePosition.y + height > screenHeight) {
                LogTools.LogYellow($"超出了上边界");
                //设置锚点为上边界
                item2Rect.pivot = new Vector2(0.5f, 1);
                BeyondTheTopBoundary = true;
            }

            // 如果超出了下边界
            if (currentMousePosition.y - height < 0) {
                LogTools.LogYellow($"超出了下边界");
                //设置锚点为下边界
                item2Rect.pivot = new Vector2(0.5f, 0);
                BeyondTheBottomBoundary = true;
            }

            if (BeyondTheTopBoundary && BeyondTheBottomBoundary) {
                item2Rect.pivot = new Vector2(0, 0.5f);
                mouseToCanvasPosition.y = 0f;
            }

            if (BeyondTheTopBoundary && BeyondTheRightBoundary && BeyondTheBottomBoundary) {
                item2Rect.pivot = new Vector2(1, 0.5f);
                mouseToCanvasPosition.y = 0f;
            }

            if (BeyondTheLeftBoundary && BeyondTheTopBoundary && BeyondTheBottomBoundary) {
                item2Rect.pivot = new Vector2(0, 0.5f);
                mouseToCanvasPosition.y = 0f;
            }

            if (BeyondTheLeftBoundary && BeyondTheTopBoundary) {
                item2Rect.pivot = new Vector2(0, 0.5f);
                mouseToCanvasPosition.y = 0f;
            }

            if (BeyondTheRightBoundary && BeyondTheTopBoundary) {
                item2Rect.pivot = new Vector2(1, 0.5f);
                mouseToCanvasPosition.y = 0f;
            }

            if (BeyondTheLeftBoundary && BeyondTheBottomBoundary) {
                item2Rect.pivot = new Vector2(0, 0.5f);
                mouseToCanvasPosition.y = 0f;
            }


            // 最后设置 item2 的位置
            item2Rect.localPosition = mouseToCanvasPosition;
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }

        public void Close() {
            CloseSelf();
        }
    }

}