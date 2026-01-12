using System;
using UnityEngine;
using QFramework;
using XiaoBei.Enemy.Config;
using XiaoBei.Tools;
using Random = UnityEngine.Random;

namespace XiaoBei {

    public partial class ForgingPanel : ViewController {

        /// <summary>
        /// 强化概率
        /// </summary>
        private ForgingProbability probability;

        /// <summary>
        /// 当前装备的强化等级
        /// </summary>
        private int intensificationLevel;

        /// <summary>
        /// 当前装备的精炼等级
        /// </summary>
        private int refiningLevel;

        /// <summary>
        ///  1 装备强化 2装备精炼
        /// </summary>
        private int currentTabIndex = 1;

        private void Start() {

            Btn_Tab_1.onClick.AddListener(() => {
                SwitchTab(1); // 切换到强化装备选项卡
            });

            Btn_Tab_2.onClick.AddListener(() => {
                SwitchTab(2); // 切换到精炼装备选项卡
            });
            Go_Condition.Hide();
            Btn_Affirm.Hide();
            //监听  EmptySlot  如果有内容 则调用
            EmptySlot.OnItemChange += RefreshConditionUI;
            Btn_Affirm.onClick.AddListener(OnAffirm);

            //打开背包
            UIKit.OpenPanel<InventoryPanel>();
        }


        /// <summary>
        /// 刷新条件UI
        /// </summary>
        private void RefreshConditionUI() {
            if (EmptySlot.InventorySlot.IsNull()) {
                Go_Condition.Hide();
                Btn_Affirm.Hide();
                Text_Forging_Tip.text = "请把要加工的装备拖拽至此";
                return;
            }
            //判断装备是否可以进行加工

            intensificationLevel = EmptySlot.InventorySlot.item.intensificationLevel;
            refiningLevel = EmptySlot.InventorySlot.item.refiningLevel;
            if (currentTabIndex == 1) {
                if (intensificationLevel >= 20) {
                    Text_Forging_Tip.text = $"{TextTools.TextColorToColor("强化等级已达到上限", Color.red)}";
                    return;
                }
            }

            if (currentTabIndex == 2) {
                if (refiningLevel >= 6) {
                    Text_Forging_Tip.text = $"{TextTools.TextColorToColor("精炼等级已达到上限", Color.red)}";
                    return;
                }
            }

            Go_Condition.Show();
            Btn_Affirm.Show();
            if (currentTabIndex == 1) {
                probability = GameGlobalConfigManager.Instance.GetForgingProbability(intensificationLevel + 1, currentTabIndex);
                Text_Forging_Tip.text = $"当前装备强化成功率为: {TextTools.TextColorToColor(probability.probability + "%", Color.red)}";
            }

            if (currentTabIndex == 2) {
                probability = GameGlobalConfigManager.Instance.GetForgingProbability(refiningLevel + 1, currentTabIndex);
                Text_Forging_Tip.text = $"当前装备精炼成功率为: {TextTools.TextColorToColor(probability.probability + "%", Color.red)}";
            }

            Go_Materials_QiangHuaShi.Hide();
            Go_Materials_JingLianShi.Hide();
            switch (currentTabIndex) {
                case 1:
                    // 强化
                    Go_Materials_QiangHuaShi.Show();
                    break;
                case 2:
                    // 精炼
                    Go_Materials_JingLianShi.Show();
                    break;
            }

            LogTools.LogGreen($"刷新条件UI");


        }

        private void SwitchTab(int tabIndex) {
            if (currentTabIndex == tabIndex) {
                return;
            }

            currentTabIndex = tabIndex;
            // 隐藏所有选项卡的焦点线和内容
            Btn_Tab_1.transform.Find("LineFocus").Hide();
            Btn_Tab_2.transform.Find("LineFocus").Hide();

            // 根据传入的选项卡索引显示对应的焦点线和内容
            if (tabIndex == 1) {
                Btn_Tab_1.transform.Find("LineFocus").Show();
                LogTools.LogGreen($"切换到装备强化");
            }

            if (tabIndex == 2) {
                Btn_Tab_2.transform.Find("LineFocus").Show();
                LogTools.LogGreen($"切换到装备精炼");
            }

            RefreshConditionUI();

        }


        /// <summary>
        /// 确认强化
        /// </summary>
        private void OnAffirm() {
            LogTools.LogGreen($"确认强化 {EmptySlot?.InventorySlot?.item?.itemName}");

            if (EmptySlot.IsNull()) {
                return;
            }

            if (intensificationLevel >= 20 || refiningLevel >= 6) {
                LogTools.LogGreen($"满级无法强化");
                return;
            }

            int coinCount = 5000;
            int itemCount = 5;
            //检测玩家金币
            if (!ConditionTools.CheckCoinCount(coinCount)) {
                return;
            }

            //检测玩家背包是否有足够的物品
            if (currentTabIndex == 1) {
                if (!ConditionTools.CheckItemCountAndRemove(GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_QiangHuaShi.id, itemCount)) {
                    return;
                }
            }

            if (currentTabIndex == 2) {
                if (!ConditionTools.CheckItemCountAndRemove(GameGlobalConfigManager.ItemIdConfigGlobalSo.Materials_JingLianShi.id, itemCount)) {
                    return;
                }
            }

            GameDataManager.Coin(-coinCount);

            // bool isOpenMessgaeBox = false;
            // if (refiningLevel >=3) {
            //     isOpenMessgaeBox = true;
            //     MessageManager.OpenMessageBox("精炼失败装备等级会回退,请三思!", () => {
            //         AffirmForging();
            //     },null);
            // }

            //todo 扣除材料
            // if (!isOpenMessgaeBox) {
            AffirmForging();
            // }

        }

        /// <summary>
        /// 确认锻造
        /// </summary>
        private void AffirmForging() {
            InventoryItem item = EmptySlot.InventorySlot.item;
            //计算强化概率
            if (Random.Range(0f, 100f) > probability.probability) {
                string tip = string.Empty;
                if (currentTabIndex == 1) {
                    item.intensificationLevel--;
                    tip = $"强化 [{item.GetItemName()}] 失败,强化等级-1,当前强化等级:{item.intensificationLevel}";
                }

                if (currentTabIndex == 2) {
                    item.refiningLevel--;
                    tip = $"精炼 [{item.GetItemName()}] 失败,精炼等级-1,当前精炼等级:{item.refiningLevel}";
                }

                MessageManager.ShowTips(tip, true, TipsType.Red);
                RefreshConditionUI();
                return;
            }

            if (currentTabIndex == 1) {
                //强化等级 +1
                item.intensificationLevel++;
                MessageManager.ShowTips($"强化 [{item.GetItemName()}] 成功 当前强化等级: {item.intensificationLevel}", true, TipsType.Default);
            }

            if (currentTabIndex == 2) {
                item.refiningLevel++;
                MessageManager.ShowTips($"精炼 [{item.GetItemName()}] 成功 当前精炼等级: {item.refiningLevel}", true, TipsType.Default);
            }

            RefreshConditionUI();
        }


        private void OnDestroy() {
            //如果关闭页面 此时格子不为空 则返回到玩家背包中
            if (EmptySlot.IsNotNull() && EmptySlot.InventorySlot.IsNotNull()) {
                InventoryManager.Instance.AddItem(EmptySlot.InventorySlot.item);
                EmptySlot.Clear();
            }

            LogTools.Log($"页面关闭销毁");
        }
    }

}