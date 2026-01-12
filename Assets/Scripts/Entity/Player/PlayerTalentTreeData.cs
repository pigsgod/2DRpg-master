using System;
using System.Collections.Generic;
using UniRx;

namespace XiaoBei.Entity.Player {

    [Serializable]
    public class PlayerTalentTreeData {

        /// <summary>
        /// 玩家所拥有的天赋点数
        /// </summary>
        public ReactiveProperty<int> telentCount = new(1);

        /// <summary>
        /// 玩家所学习到的天赋树数据
        /// </summary>
        public List<PlayerTalentTreeItem> talentTreeItems = new();

        public void Save() {
            LocalSaveManager.Save(GameDataSaveConstant.PlayerTalentTreeData, this, GameDataSaveConstant.PlayerDataSavePath);
        }


        /// <summary>
        /// 添加玩家天赋树数据
        /// </summary>
        /// <param name="talentNodeNodeId"></param>
        /// <param name="level"></param>
        public void LvUpTalentTreeItem(string talentNodeNodeId, int level) {
            PlayerTalentTreeItem playerTalentTreeItem = talentTreeItems.Find(item => item.nodeId.Equals(talentNodeNodeId));
            if (playerTalentTreeItem == null) {
                playerTalentTreeItem = new PlayerTalentTreeItem() {
                    nodeId = talentNodeNodeId,
                    level = level
                };
                talentTreeItems.Add(playerTalentTreeItem);
            } else {
                playerTalentTreeItem.level += level;
            }

            Save();
        }

        /// <summary>
        /// 获取天赋树节点等级
        /// </summary>
        /// <param name="nodeId"></param>
        /// <returns></returns>
        public int GetTalentTreeNodeLevel(string nodeId) {
            PlayerTalentTreeItem playerTalentTreeItem = talentTreeItems.Find(item => item.nodeId.Equals(nodeId));
            if (playerTalentTreeItem == null) {
                return 0;
            }

            return playerTalentTreeItem.level;
        }

        /// <summary>
        /// 天赋树节点等级减一
        /// </summary>
        /// <param name="nodeId"></param>
        public void LvDownTalentTreeItem(string nodeId) {
             PlayerTalentTreeItem playerTalentTreeItem = talentTreeItems.Find(item => item.nodeId.Equals(nodeId));
             if (playerTalentTreeItem != null) {
                playerTalentTreeItem.level--;
                if (playerTalentTreeItem.level <= 0) {
                    talentTreeItems.Remove(playerTalentTreeItem);
                }
            }
             Save();
        }
    }

    public class PlayerTalentTreeItem {

        /// <summary>
        /// 天赋树节点ID
        /// </summary>
        public string nodeId;

        /// <summary>
        /// 技能等级
        /// </summary>
        public int level;

    }

}