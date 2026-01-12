using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei.TalentTree;
using XNode;


[CreateNodeMenu("天赋树/创建天赋树新节点")]
public class TalentNode : Node {

	[Input] public TalentNode input;
	[Output] public TalentNode output;

	[LabelText("节点ID")]
	[InlineButton("GenerateNodeId")]
	public string nodeId;

	// [LabelText("当前等级")]
	// public int currentLevel;

	[LabelText("天赋")]
	public TalentItemConfig talentItemConfig;

	// Use this for initialization
	protected override void Init() {
		base.Init();
		
	}

	// Return the correct value of an output port when requested
	public override object GetValue(NodePort port) {
		return null; // Replace this
	}

	/// <summary>
	/// 生成节点ID
	/// </summary>
	public void GenerateNodeId() {
		nodeId = Guid.NewGuid().ToString();
	}
}