using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using XiaoBei;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;

namespace XiaoBei {

    public class InventoryPanelData : UIPanelData { }

    public partial class InventoryPanel : UIPanel {



        /// <summary>
        ///     当前选择栏目的容器
        /// </summary>
        private List<InventorySlot> currentContainer;

        public InventoryItemTypeEnum currentInventoryUITypeEnum = InventoryItemTypeEnum.Equip;

        private PlayerInventoryData playerInventoryData => GameDataManager.Instance.PlayerInventoryData;

        // private EmptySlot emptySlotPrefab;

        public Button[] tabs;


        public List<InventoryItemTypeEnum> showInventoryItemTypeEnums = new();


        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as InventoryPanelData ?? new InventoryPanelData();
            LogTools.LogGreen(name + " OnInit");

            // _playerInventoryData = GameDataManager.Instance.PlayerInventoryData;
            // emptySlotPrefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/UIPrefab/InventoryPanel/EmptySlot.prefab").GetComponent<EmptySlot>();
            CreateEmptySlot();

            RegisterTabsOnClickEvent();
            ShowTabs();
            RegisterUIEvent();
            Btn_Close.onClick.AddListener(CloseSelf);
            // Btn_Close.onClick.AddListener(CloseSelf);


            Btn_Neaten.onClick.AddListener(() => { OnNeateClick(); });

            Btn_Dilatation.onClick.AddListener(() => { OnDilatationClick(); });
            RefreshUI();
        }

        /// <summary>
        /// 点击背包扩容
        /// </summary>
        private void OnDilatationClick() {
            LogTools.LogGreen("点击背包扩容");
        }

        private void ShowTabs() {
            tabs.ForEach(e => e.Hide());
            showInventoryItemTypeEnums.ForEach(e => { tabs.ToList().Find(t => { return t.name.Equals($"{e.ToString()}_Tab"); }).Show(); });
        }


        /// <summary>
        ///  整理背包
        /// </summary>
        private void OnNeateClick() {
            // //对于 currentContainer 按照 item.levelType 进行排序 从大到小
            // playerDataInventory.GetContainerByItemType(currentInventoryUITypeEnum);
            // // currentContainer = currentContainer.OrderByDescending(e => e.item.levelTypeEnum).ToArray();
            // currentContainer = currentContainer.OrderByDescending(e => {
            //     if (e.IsNotNull()) {
            //         return e.item.levelTypeEnum;
            //     }
            //     return InventoryItemLevelTypeEnum.General;
            // }).ToArray();
            // RefreshUI();
            // LogTools.LogGreen("整理背包");

            InventoryManager.Instance.NeatenInventory(playerInventoryData.GetContainerByItemType(currentInventoryUITypeEnum));
            RefreshUI();

        }

        private void RegisterUIEvent() {
            EnumEventSystem.Global.Register(UIEventEnum.RefreshInventUIPanel, OnRefreshInventUIPanel)
                           .UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        private void OnRefreshInventUIPanel(int arg1, object[] arg2) {
            bool isRefresh = true;
            if (arg2.IsNotNullAndEmpty()) {
                BaseInventoryItemSO baseItem = arg2[0] as BaseInventoryItemSO;
                if (baseItem.IsNotNull()) {
                    if (PropsTools.IsCoinOrGemOrExp(baseItem.id)) {
                        isRefresh = false;
                    }
                }
            }

            if (isRefresh) {
                RefreshUI();
            }
        }


        /// <summary>
        /// 注册选项卡点击事件
        /// </summary>
        private void RegisterTabsOnClickEvent() {
            foreach (Button button in tabs)
                switch (button.name) {
                    case "Equip_Tab":
                        button.onClick.AddListener(() => {
                            currentInventoryUITypeEnum = InventoryItemTypeEnum.Equip;
                            RefreshUI();
                        });
                        break;
                    case "Consumables_Tab":
                        button.onClick.AddListener(() => {
                            currentInventoryUITypeEnum = InventoryItemTypeEnum.Consumables;
                            RefreshUI();
                        });
                        break;
                    case "Materials_Tab":
                        button.onClick.AddListener(() => {
                            currentInventoryUITypeEnum = InventoryItemTypeEnum.Materials;
                            RefreshUI();
                        });
                        break;
                    case "Quest_Tab":
                        button.onClick.AddListener(() => {
                            currentInventoryUITypeEnum = InventoryItemTypeEnum.Quest;
                            RefreshUI();
                        });
                        break;

                    case "Rune_Tab":
                        button.onClick.AddListener(() => {
                            currentInventoryUITypeEnum = InventoryItemTypeEnum.Rune;
                            RefreshUI();
                        });
                        break;
                }
        }

        /// <summary>
        ///    创建空格子
        /// </summary>
        private void CreateEmptySlot() {
            // 创建空格子
            for (int i = 0; i < InventoryManager.EachMaxCount; i++) {
                ObjectPoolManager.Instance.GetGameObjectByType<EmptySlot>().Parent(Pos_Inventory_Contents).Show().LocalScaleIdentity().Self(self => {
                    self.name = "Slot_" + i;
                    self.index = i;
                    self.SlotPositionEnum = SlotPositionEnum.Backpack;
                    InventoryManager.Instance.InventoryAllSlots.Add(self);
                });
            }
        }

        protected override void OnOpen(IUIData uiData = null) {
            LogTools.LogGreen(name + " OnOpen");
        }

        protected override void OnShow() {
            LogTools.LogGreen(name + " OnShow");

            // RefreshUI();
        }

        protected override void OnHide() {
            LogTools.LogGreen(name + " OnHide");
        }

        protected override void OnClose() {
            LogTools.LogGreen(name + " OnClose");


            foreach (EmptySlot e in InventoryManager.Instance.InventoryAllSlots) {
                e.gameObject.RecycleToPool();
            }
            InventoryManager.Instance.InventoryAllSlots.Clear();
        }

        /// <summary>
        ///   刷新UI
        /// </summary>
        public void RefreshUI() {
            SetSelectedTab();
            InventoryManager.Instance.SetInventoryAllSelect(false);
            LogTools.LogGreen($"刷新背包UI 当前背包类型为： {currentInventoryUITypeEnum}");


            foreach (EmptySlot slot in InventoryManager.Instance.InventoryAllSlots) {
                slot.Clear();
            }

            currentContainer = playerInventoryData.GetContainerByItemType(currentInventoryUITypeEnum);

            int inventorIndex = 0;
            //更新内容
            for (int i = 0; i < currentContainer.Count; i++) {
                InventorySlot inventorySlot = currentContainer[i];
                if (inventorySlot.IsNotNull()) {
                    InventoryManager.Instance.InventoryAllSlots[inventorIndex].SetData(inventorySlot);
                }

                inventorIndex++;
                // AllSlots[i].Show();
            }

            //AllSlots 隐藏空格子
            // for (var i = inventorIndex; i < AllSlots.Count; i++) {
            // AllSlots[i].Hide();
            // }


            //更新背包容量
            Text_InventoryValue.text = $"{GetOccupancySlotCount()}/{InventoryManager.EachMaxCount}";

            //刷新金币和钻石数量
        }

        /// <summary>
        /// 获取已占用的格子数量
        /// </summary>
        /// <returns></returns>
        private int GetOccupancySlotCount() {
            return currentContainer.Where(e => e.IsNotNull()).ToArray().Length;
        }

        /// <summary>
        ///    设置选中的Tab
        /// </summary>
        private void SetSelectedTab() {
            tabs.ForEach(e => { e.transform.Find("TabFocus").Hide(); });
            tabs.ToList().Find(e => { return e.transform.name.Equals($"{currentInventoryUITypeEnum.ToString()}_Tab"); }).transform.Find("TabFocus").Show();
        }
    }

}