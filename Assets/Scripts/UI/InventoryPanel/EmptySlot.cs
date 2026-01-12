using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using QFramework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace XiaoBei {

    public partial class EmptySlot : ViewController, IPointerDownHandler, IDragHandler, IPointerUpHandler,IPointerClickHandler {

        public RectTransform Go_Item;

        public Image Img_General;

        public Image Img_Good;

        public Image Img_Excellent;

        public Image Img_Uncommon;

        public Image Img_Tale;

        public Image Img_Epic;

        public Image Img_DarkGold;

        public Image Img_Item_Icon;

        public Image Img_Select;

        public TMP_Text Text_Amount;

        private Image currentTypeLevelBg;

        private ItemLevelTypeEnum _itemLevelTypeEnum = ItemLevelTypeEnum.General;

        public SlotPositionEnum SlotPositionEnum = SlotPositionEnum.Backpack;

        public InventorySlot InventorySlot = new InventorySlot();

        //如果格子内容发生变化则调用
        public event Action OnItemChange;

        /// <summary>
        /// 当前格子的位置
        /// </summary>
        public int index;


        public void SetData(InventorySlot _inventorySlot) {
            InventorySlot = _inventorySlot;
            OnItemChange?.Invoke();
            RefreshUI();
        }

        public void SetSelect(bool isSelect) {
            Img_Select.gameObject.SetActive(isSelect);
        }

        public void RefreshUI() {
            if (InventorySlot.IsNull()) {
                return;
            }

            Img_General.Hide();
            Img_Good.Hide();
            Img_Excellent.Hide();
            Img_Uncommon.Hide();
            Img_Tale.Hide();
            Img_Epic.Hide();
            Img_DarkGold.Hide();

            BaseInventoryItemSO inventoryItemSo = ItemDataBaseManager.Instance.GetItemById(InventorySlot.id);
            int amount = InventorySlot.amount;
            _itemLevelTypeEnum = InventorySlot.item.levelTypeEnum;
            currentTypeLevelBg = GetBgByItemLevelType();
            currentTypeLevelBg.Show();
            Img_Item_Icon.Parent(currentTypeLevelBg);
            Img_Item_Icon.sprite = inventoryItemSo.itemIcon;
            Img_Item_Icon.Show();
            Text_Amount.text = InventorySlot.amount.ToString();
            if (InventorySlot.amount <= 1) {
                Text_Amount.Hide();
            } else {
                Text_Amount.Show();
            }

        }

        public void Clear() {
            InventorySlot = new InventorySlot();
            currentTypeLevelBg?.Hide();
            Img_Item_Icon?.Hide();
            Text_Amount?.Hide();
            OnItemChange?.Invoke();
        }

        public Image GetBgByItemLevelType() {
            if (_itemLevelTypeEnum == ItemLevelTypeEnum.General) {
                return Img_General;
            }

            if (_itemLevelTypeEnum == ItemLevelTypeEnum.Good) {
                return Img_Good;
            }

            if (_itemLevelTypeEnum == ItemLevelTypeEnum.Excellent) {
                return Img_Excellent;
            }

            if (_itemLevelTypeEnum == ItemLevelTypeEnum.Uncommon) {
                return Img_Uncommon;
            }

            if (_itemLevelTypeEnum == ItemLevelTypeEnum.Tale) {
                return Img_Tale;
            }

            if (_itemLevelTypeEnum == ItemLevelTypeEnum.Epic) {
                return Img_Epic;
            }

            if (_itemLevelTypeEnum == ItemLevelTypeEnum.DarkGold) {
                return Img_DarkGold;
            }

            return Img_General;
        }


        /// <summary>
        /// 是否可拖动,false则不可拖动
        /// </summary>
        public bool Dragable = true;

        private bool isDragging = false;
        private Transform oldParent;

        private float clickDuration = 0f;



        public override void OnPointerDown(PointerEventData eventData) {

            if (!Dragable) {
                return;
            }

            if (!InventorySlot.IsNull()) {
                oldParent = Go_Item.parent;
                Go_Item.Parent(UIRoot.Instance.transform);
                isDragging = true;
                LogTools.LogGreen($"OnPointerDown");
            }


        }

        public override void OnDrag(PointerEventData eventData) {
            if (!Dragable) {
                return;
            }

            if (isDragging) {
                Go_Item.anchoredPosition += eventData.delta / UIRoot.Instance.Canvas.scaleFactor; // 根据鼠标移动更新图标位置
            }

        }

        public override void OnPointerUp(PointerEventData eventData) {
            if (!Dragable) {
                return;
            }

            if (isDragging) {
                GameObject obj = eventData.pointerCurrentRaycast.gameObject; //获取到鼠标终点位置下的物体
                bool isDragSuccess = false;
                if (obj.IsNotNull()) {
                    if (obj.TryGetComponent(out EmptySlot targetSlot)) {

                        //如果是 背包到仓库 仓库到背包 或者仓库到仓库
                        if (
                            SlotPositionEnum == SlotPositionEnum.Backpack && targetSlot.SlotPositionEnum == SlotPositionEnum.Warehouse
                            || SlotPositionEnum == SlotPositionEnum.Warehouse && targetSlot.SlotPositionEnum == SlotPositionEnum.Backpack
                            || SlotPositionEnum == SlotPositionEnum.Warehouse && targetSlot.SlotPositionEnum == SlotPositionEnum.Warehouse
                        ) {
                            //拖拽到仓库格子
                            isDragSuccess = WarehouseManager.Instance.DragAndDrop(this, targetSlot);
                            if (isDragSuccess) {
                                EnumEventSystem.Global.Send(UIEventEnum.RefreshWarehouseUI);
                            }

                        } else {
                            isDragSuccess = InventoryManager.Instance.DragToTargetSlot(this, targetSlot);
                        }

                    }
                }

                Go_Item.Parent(oldParent).anchoredPosition = Vector2.zero;
                isDragging = false;
                LogTools.LogGreen($"OnPointerUp");

            }
        }


        public void OnPointerClick(PointerEventData eventData) {
            if (InventorySlot.IsNull()) {
                return;
            }
            UIKit.OpenPanel<ItemInfoPanel>(new ItemInfoPanelData() {
                inventoryItem = InventorySlot.item,
                emptySlot = this,
                characterEquipUIItem = transform.parent.GetComponent<CharacterEquipUIItem>()
            });
        }
    }

}