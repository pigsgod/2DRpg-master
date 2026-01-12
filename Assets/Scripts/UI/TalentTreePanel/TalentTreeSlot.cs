using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using QFramework;
using Sirenix.OdinInspector;
using TalentTree;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XiaoBei.TalentTree;
using XNode;

namespace XiaoBei {

    public partial class TalentTreeSlot : MyMonoBehaviour {


        public RectTransform Img_Bg;

        public UnityEngine.UI.Image Img_1;

        public UnityEngine.UI.Image Img_2;

        public UnityEngine.UI.Image Img_3;

        public UnityEngine.UI.Image Img_4;

        public UnityEngine.UI.Image Img_Icon;

        public UnityEngine.UI.Image Img_Lock;

        public RectTransform Skill_Level;
        public UnityEngine.UI.Image Img_Line;

        public TMPro.TextMeshProUGUI TMP_Level;

        private TalentTree.TalentItemConfig talentItemConfig;
        private TalentNode talentNode;
        private TalentTreePanel talentTreePanel;


        /// <summary>
        ///  是否创建过连接线
        /// </summary>
        private bool isCreateLine = false;

        public void RefreshUI() {
            SetDrag(false);
            if (talentItemConfig.IsNull()) {
                return;
            }
            //先检查有没有创建过连接线
            if (!isCreateLine) {
                CreateLine();
                isCreateLine = true;
            }



            TMP_Level.Hide();
            Img_Icon.sprite = talentItemConfig.talentIcon;

            int currentLevel = GameDataManager.Instance.PlayerTalentTreeData.GetTalentTreeNodeLevel(talentNode.nodeId);

            // //检查是否学习了天赋
            // int level = TalentTreeManager.Instance.GetTalentTreeLevel(talentItemConfig.talentId);
            if (currentLevel > 0) {
                Img_Lock.Hide();
                TMP_Level.Show();
                TMP_Level.text = $"Lv: " + currentLevel;
                // Lines.ForEach(e => {
                //     e.value = 1f;
                // });

                SetLinesColor(Color.green);
            } else {
                SetLinesColor(Color.gray);
                //没学习技能 判断是否可以解锁
                if (TalentTreeManager.Instance.IsLevelUp(talentNode)) {
                    Img_Lock.Hide();
                } else {
                    Img_Lock.Show();
                }
            }


        }

        /// <summary>
        /// 设置线颜色
        /// </summary>
        /// <param name="targetColor"></param>
        private void SetLinesColor(Color targetColor) {
            foreach (Image line in Img_Lins) {
                line.color = targetColor;
            }
        }


        /// <summary>
        /// 存储节点之间的连接线
        /// </summary>
        private List<Image> Img_Lins = new List<Image>();

        /// <summary>
        /// 创建每个节点的连接线
        /// </summary>
        private void CreateLine() {
            //output 连接点
            List<NodePort> nextNodes = talentNode.GetPort("output").GetConnections();

            Vector3 currentPos = this.transform.localPosition;
            //从自身位置 到 nextNodes的位置 画一条线
            foreach (NodePort nextNode in nextNodes) {
                Img_Line.InstantiateWithParent(talentTreePanel.Lines).Show().Self(self => {
                    RectTransform lineRect = self.rectTransform;
                    self.LocalPosition2D(talentNode.GetPosition());
                    //设置 lineRect的长度为 两个点的距离  长 高
                    lineRect.sizeDelta = new Vector2(Vector2.Distance(talentNode.GetPosition(), nextNode.node.GetPosition()) - 5f, 20f);
                    //计算旋转角度
                    Vector3 direction = nextNode.node.GetPosition() - talentNode.GetPosition();
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    lineRect.rotation = Quaternion.Euler(0, 0, angle);
                    Img_Lins.Add(self);
                });
            }


        }

        void Start() { }


        public void SetData(TalentNode _talentNode, TalentTreePanel _talentTreePanel) {
            talentItemConfig = _talentNode.talentItemConfig;
            talentNode = _talentNode;
            talentTreePanel = _talentTreePanel;
            RefreshUI();
        }
    }

}