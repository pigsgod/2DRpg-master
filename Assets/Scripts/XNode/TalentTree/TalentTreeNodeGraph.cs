using System;
using System.Collections;
using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XNode;

[CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/天赋树配置/创建天赋树节点图", order = 0)]
public class TalentTreeNodeGraph : NodeGraph {

	[Button]
	public void 给所有没有添加节点ID的节点添加ID() {
		LogTools.LogGreen($"给所有没有添加节点ID的节点添加ID");
		foreach (Node node in nodes) {
			TalentNode talentNode = node as TalentNode;
			if (talentNode.IsNotNull()) {
				if (talentNode.nodeId.IsNullOrEmpty()) {
					talentNode.nodeId = Guid.NewGuid().ToString().Replace("-", "");
				}

			}
		}
	}
}