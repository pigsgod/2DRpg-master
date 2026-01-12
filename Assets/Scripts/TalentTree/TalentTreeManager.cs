using System.Collections.Generic;
using System.Linq;
using QFramework;
using XiaoBei;
using XiaoBei.Entity.Player;
using XiaoBei.TalentTree;
using XNode;

namespace TalentTree {

    public class TalentTreeManager : Singleton<TalentTreeManager> {

        /// <summary>
        ///     天赋树图
        /// </summary>
        public TalentTreeNodeGraph TalentTreeNodeGraph;

        private List<TalentItemConfig> talentItemConfigs = new();

        private TalentTreeManager() { }

        private PlayerTalentTreeData PlayerTalentTreeData => GameDataManager.Instance.PlayerTalentTreeData;

        public override void OnSingletonInit() {
            TalentTreeNodeGraph = ResManager.LoadAsset<TalentTreeNodeGraph>("Assets/Art/DefaultPackage/Configs/SO/TalentTree/TalentTreeNodeGraph.asset");

            if (talentItemConfigs.IsNullOrEmpty()) {
                TalentListSO talentListSo = ResManager.LoadAsset<TalentListSO>("Assets/Art/DefaultPackage/Configs/SO/List/TalentListSO.asset");
                talentItemConfigs = talentListSo.list;
            }
        }

        /// <summary>
        ///     通过天赋id获取天赋对象
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public TalentItemConfig GetTalentItemById(string id) {
            TalentItemConfig talentItemConfig = talentItemConfigs.LastOrDefault(item => item.talentId.Equals(id));
            if (talentItemConfig.IsNull()) {
                LogTools.LogError($"天赋ID:{id} 不存在");
            }

            return talentItemConfig;
        }

        /// <summary>
        ///     根据节点ID获取天赋节点
        /// </summary>
        /// <param name="nodeId"></param>
        /// <returns></returns>
        public TalentNode GetTalentNodeByNodeId(string nodeId) {
            TalentNode node = TalentTreeNodeGraph.nodes.LastOrDefault(e => (e as TalentNode).nodeId == nodeId) as TalentNode;
            if (node.IsNull()) {
                LogTools.LogError($"没有找到节点 {nodeId}");
            }

            return node;
        }


        /// <summary>
        ///     清空所有天赋
        /// </summary>
        public void ClearAllTalents() {
            int totalTalent = 0;
            foreach (PlayerTalentTreeItem item in PlayerTalentTreeData.talentTreeItems) {
                totalTalent += item.level;
            }

            PlayerTalentTreeData.talentTreeItems.Clear();

            GameDataManager.Instance.PlayerTalentTreeData.telentCount.Value += totalTalent;
            GameDataManager.Instance.PlayerTalentTreeData.Save();
        }

#region 天赋升级

        /// <summary>
        ///     判断是否可以升级天赋
        /// </summary>
        /// <param name="talentNode"></param>
        /// <returns></returns>
        public bool IsLevelUp(TalentNode talentNode) {
            List<TalentNode> resultTalentNodes;
            return IsLevelUp(talentNode, out resultTalentNodes);
        }


        /// <summary>
        ///     判断是否可以升级天赋
        /// </summary>
        /// <param name="talentNode"></param>
        /// <param name="resultTalentNodes"> 如果不满足 则该列表返回不满足的节点 </param>
        /// <returns></returns>
        public bool IsLevelUp(TalentNode talentNode, out List<TalentNode> resultTalentNodes) {
            resultTalentNodes = new List<TalentNode>();
            //前置连接节点
            List<NodePort> prevNodes = talentNode.GetPort("input").GetConnections();
            //后置连接点
            List<NodePort> nextNodes = talentNode.GetPort("output").GetConnections();
            List<NodePort> allNodes = prevNodes.Concat(nextNodes).ToList();
            bool isSatisfy = false;
            string msg = "";
            foreach (NodePort prevNode in allNodes) {
                if (prevNode.node is TalentNode prevTalentNode) {
                    if (PlayerTalentTreeData.GetTalentTreeNodeLevel(prevTalentNode.nodeId) != 0) {
                        isSatisfy = true;
                    } else {
                        resultTalentNodes.Add(prevTalentNode);
                        msg += $" {prevTalentNode.talentItemConfig.talentName} ";
                    }
                }
            }

            if (prevNodes.IsNullOrEmpty()) {
                isSatisfy = true;
            }

            return isSatisfy;
        }


        /// <summary>
        ///     天赋升级
        /// </summary>
        /// <param name="talentNode"></param>
        /// <returns></returns>
        public bool TalentLevelUp(TalentNode talentNode) {
            List<TalentNode> resultTalentNodes;
            if (!IsLevelUp(talentNode, out resultTalentNodes)) {
                string tip = "";
                foreach (TalentNode node in resultTalentNodes) {
                    tip += $"{node.talentItemConfig.talentName} ";
                }

                MessageManager.ShowTips($"必须要先学习 {tip} 节点才可以继续");
                return false;
            }

            if (PlayerTalentTreeData.GetTalentTreeNodeLevel(talentNode.nodeId) >= talentNode.talentItemConfig.maxLevel) {
                MessageManager.ShowTips($"{talentNode.talentItemConfig.talentName} 已经达到最大等级");
                return false;
            }

            // talentNode.currentLevel++;
            GameDataManager.Instance.PlayerTalentTreeData.LvUpTalentTreeItem(talentNode.nodeId, 1);
            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            return true;

        }

#endregion

#region 天赋降级

        /// <summary>
        ///     天赋树的起点ID
        /// </summary>
        public string StartTalentId = "11917f68971846d1a8eaffeabad379f1";

        /// <summary>
        ///     天赋降级
        /// </summary>
        /// <param name="talentNode"></param>
        /// <returns></returns>
        public bool TalentLevelDown(TalentNode talentNode) {
            if (!TalentIsLevelDown(talentNode)) {
                // string tip = "";
                // foreach (TalentNode node in resultTalentNodes) {
                //     tip += $"{node.talentItemConfig.talentName} ";
                // }
                MessageManager.ShowTips($"有节点不满足条件,不能降级");
                return false;
            }


            PlayerTalentTreeData.LvDownTalentTreeItem(talentNode.nodeId);
            GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
            return true;
        }


        /// <summary>
        ///     天赋是否可以降级
        /// </summary>
        /// <param name="talentNode"></param>
        /// <returns></returns>
        public bool TalentIsLevelDown(TalentNode talentNode) {
            int talentLevel = GameDataManager.Instance.PlayerTalentTreeData.GetTalentTreeNodeLevel(talentNode.nodeId);
            if (talentLevel <= 0) {
                return false; // 如果天赋未被学习，则不能放弃
            }

            // 获取当前天赋树的所有已学习节点
            List<TalentNode> learnedNodes = GetLearnedNodes();

            // 移除当前节点，模拟放弃该天赋后的状态
            learnedNodes.Remove(talentNode);

            // 检查剩余的节点是否仍然联通
            return IsTalentTreeConnected(learnedNodes);
        }

        private List<TalentNode> GetLearnedNodes() {
            List<TalentNode> learnedNodes = new();
            // 遍历所有天赋节点，获取已学习的节点
            foreach (PlayerTalentTreeItem item in PlayerTalentTreeData.talentTreeItems) {
                int talentLevel = GameDataManager.Instance.PlayerTalentTreeData.GetTalentTreeNodeLevel(item.nodeId);
                if (talentLevel > 0) {
                    learnedNodes.Add(GetTalentNodeByNodeId(item.nodeId));
                }
            }

            return learnedNodes;
        }


        private bool IsTalentTreeConnected(List<TalentNode> learnedNodes) {
            if (learnedNodes.Count == 0) {
                return true;
            }

            HashSet<TalentNode> visited = new();
            Stack<TalentNode> stack = new();

            // 从起始节点开始进行深度优先搜索 (DFS)
            TalentNode startNode = learnedNodes.LastOrDefault(node => node.nodeId.Equals(StartTalentId)); //传入起点天赋id 假设天赋5的nodeId是"5"
            if (startNode.IsNotNull()) {
                stack.Push(startNode);
            }

            while (stack.Count > 0) {
                TalentNode currentNode = stack.Pop();
                if (!visited.Contains(currentNode)) {
                    visited.Add(currentNode);

                    // 获取当前节点的所有连接节点
                    foreach (NodePort port in currentNode.GetPort("output").GetConnections()) {
                        TalentNode connectedNode = port.node as TalentNode;
                        if (learnedNodes.Contains(connectedNode) && !visited.Contains(connectedNode)) {
                            stack.Push(connectedNode);
                        }
                    }

                    foreach (NodePort port in currentNode.GetPort("input").GetConnections()) {
                        TalentNode connectedNode = port.node as TalentNode;
                        if (learnedNodes.Contains(connectedNode) && !visited.Contains(connectedNode)) {
                            stack.Push(connectedNode);
                        }
                    }
                }
            }

            // 检查所有已学习的节点是否都被访问过
            return visited.Count == learnedNodes.Count;
        }

#endregion

    }

}