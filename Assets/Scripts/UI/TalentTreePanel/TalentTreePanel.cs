using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TalentTree;
using UniRx;
using XiaoBei.TalentTree;
using XiaoBei.Tools;
using XNode;

namespace XiaoBei {

    public class TalentTreePanelData : UIPanelData { }

    public partial class TalentTreePanel : UIPanel {

        private List<TalentTreeSlot> talentTreeSlots = new List<TalentTreeSlot>();


        public Go_TalentInfoItem TalentInfoItem;

        [Header("保存所有天赋的路线节点")]
        public RectTransform Lines;


        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as TalentTreePanelData ?? new TalentTreePanelData();
            SetDrag(false);
            Btn_Close.onClick.AddListener(CloseSelf);
            Scale_Slider.onValueChanged.AddListener(OnScaleSlider);

            OnInitTalentTreeNodeGraph();

            GameDataManager.Instance.PlayerTalentTreeData.telentCount.Subscribe(e => { RefreshTalentCountText(e); }).AddTo(this);
            RefreshAllNode();
            Btn_ShowTip.onClick.AddListener(() => { ShowAndHideTip(1); });
            Btn_HideTip.onClick.AddListener(() => { ShowAndHideTip(0); });

        }

        private void OnInitTalentTreeNodeGraph() {
            List<Node> nodes = TalentTreeManager.Instance.TalentTreeNodeGraph.nodes;
            TalentTreeSlot talentTreeSlot = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/UIPrefab/TalentTreePanel/TalentTreeSlot.prefab").GetComponent<TalentTreeSlot>();

            foreach (Node node in nodes) {
                if (node is TalentNode talentNode) {
                    talentTreeSlot.InstantiateWithParent(Content).Self(self => {
                        self.LocalIdentity();
                        self.LocalPosition(node.GetPosition());
                        self.name = talentNode.talentItemConfig.talentId + "_" + talentNode.talentItemConfig.talentName;
                        self.SetData(talentNode, this);
                        self.GetOrAddComponent<Button>().onClick.AddListener(() => {
                            ShowTalentInfoItem(talentNode);
                        });
                        talentTreeSlots.Add(self);
                    });
                    LogTools.LogGreen($"talentNode:{talentNode.nodeId}");
                }
            }
        }


        /// <summary>
        /// 显示或者隐藏天赋Tip
        /// </summary>
        /// <param name="type"> 1 显示 0隐藏 </param>
        private void ShowAndHideTip(int type) {
            Btn_ShowTip.Hide();
            Btn_HideTip.Hide();
            if (type == 0) {
                Go_TipContent.DOAnchorPosX(410f, 0.5f);
                Btn_ShowTip.Show();
            }

            if (type == 1) {
                Go_TipContent.DOAnchorPosX(0f, 0.5f);
                Btn_HideTip.Show();
            }
        }

        private void ShowTalentInfoItem(TalentNode talentNode) {
            if (TalentInfoItem.isActiveAndEnabled) {
                return;
            }

            TalentInfoItem.SetData(talentNode, this);
        }

        /// <summary>
        /// 刷新全部节点
        /// </summary>
        public void RefreshAllNode() {
            talentTreeSlots.ForEach(e => { e.RefreshUI(); });
        }

        private void RefreshTalentCountText(int i) {
            Text_TelentCount.text = $"可用天赋点数:{TextTools.TextColorToColor(i.ToString(), Color.cyan)}";
        }

        private void OnScaleSlider(float value) {
            LogTools.LogGreen($"value:" + value);
            Content.LocalScale(value);
        }

        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }

        private void OnGUI() {
            if (GUILayout.Button("清空所有天赋点", (GUIStyle)"button", GUILayout.Width(300), GUILayout.Height(100))) {
                TalentTreeManager.Instance.ClearAllTalents();
                RefreshAllNode();
            }

            if (GUILayout.Button("添加10点天赋", (GUIStyle)"button", GUILayout.Width(300), GUILayout.Height(100))) {
                GameDataManager.Instance.PlayerTalentTreeData.telentCount.Value += 10;
                RefreshAllNode();
            }
        }
    }

}