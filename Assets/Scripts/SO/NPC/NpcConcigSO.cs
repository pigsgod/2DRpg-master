using System.Collections.Generic;
using Enemy;
using Enums;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace XiaoBei.Enemy.Config {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/NPC配置/创建NPC配置", order = 0)]
    public class NpcConcigSO : ScriptableObject {


        [Header("NPCID")] public string npcId;
        [Header("NPC名称")] public string npcName;
        [Header("NPC名称颜色")] public Color nameColor = Color.green;
        [Header("NPC描述")] public string npcDesc;
        [Header("NPC描述颜色")] public Color descColor = Color.green;

        [Header("NPC模型JSON")] [TextArea(3, 5)] public string npcModelJson;


        [Header("NPC的经营范围")] public List<NpcScopeEnum> NpcScopeEnums;

        [Header("NPC默认对话文本")] [TextArea(3, 5)] public string npcDefaultDialogueText;

        [Header("允许发布的任务")] public List<QuestConfigSO> questConfigSos;


    }

}