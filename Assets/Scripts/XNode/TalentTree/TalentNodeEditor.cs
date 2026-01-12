using QFramework;
using XiaoBei.TalentTree;

namespace XNode.TalentTree {

    using UnityEditor;
    using UnityEngine;
    using XNode;
    using XNodeEditor;

    [CustomNodeEditor(typeof(TalentNode))]
    public class TalentNodeEditor : NodeEditor {

        TalentNode node => target as TalentNode;
        TalentItemConfig talentItemConfig => node.talentItemConfig;

        public override void OnBodyGUI() {
            // base.OnBodyGUI();
            if (talentItemConfig.IsNotNull()) {
                //绘制icon
                GUILayout.Label(talentItemConfig?.talentIcon.texture, GUILayout.Width(64), GUILayout.Height(64));

            }
            serializedObject.Update();


            // 获取节点的输入和输出端口
            NodePort inputPort = node.GetInputPort("input");
            NodePort outputPort = node.GetOutputPort("output");

            // 绘制输入端口
            NodeEditorGUILayout.PortField(GUIContent.none, inputPort, GUILayout.MinWidth(0));
            // 绘制输出端口
            NodeEditorGUILayout.PortField(GUIContent.none, outputPort, GUILayout.MinWidth(0));


            EditorGUILayout.PropertyField(serializedObject.FindProperty("nodeId"));
            // EditorGUILayout.PropertyField(serializedObject.FindProperty("currentLevel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("talentItemConfig"));




            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// 重写头部UI
        /// </summary>
        public override void OnHeaderGUI() {
            // base.OnHeaderGUI();

            // 设置节点标题
            // GUILayout.Label($"{talentItemConfig.talentName}", NodeEditorResources.styles.tooltip);

            if (talentItemConfig.IsNull()) {
                return;
            }

            //设置标题颜色为红色
            GUIStyle style = new GUIStyle(NodeEditorResources.styles.nodeHeader);
            style.normal.textColor = Color.cyan;
            style.fontSize = 20;
            GUILayout.Label(talentItemConfig.talentName, style, GUILayout.Height(30));
            // GUILayout.Label(talentItemConfig.talentName, NodeEditorResources.styles.nodeHeader, GUILayout.Height(30));
        }


    }

}