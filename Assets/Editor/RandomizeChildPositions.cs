using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

// [CustomEditor(typeof(Transform))]
public class RandomizeChildPositions : Editor {
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();

        // Transform transform = (Transform)target;

        // // 添加一个按钮，点击后触发随机摆放子节点的函数
        // if (GUILayout.Button("随机放置子节点位置")) {
        //     RandomizeChildren(transform);
        // }

        //
        // EditorGUILayout.Space(); // 添加一些空白行，使界面更清晰
        //
        // Transform transform = (Transform)target;
        //
        // EditorGUILayout.LabelField("Randomize Children Positions", EditorStyles.boldLabel);
        //
        // EditorGUILayout.BeginHorizontal();
        //
        // if (GUILayout.Button("Randomize Positions", GUILayout.ExpandWidth(false)))
        // {
        //     RandomizeChildren(transform);
        // }
        //
        // EditorGUILayout.EndHorizontal();
    }

    [MenuItem("CONTEXT/Transform/随机子节点位置")]
    private static void RandomizeChildrenFromContextMenu(MenuCommand command) {
        Transform transform = (Transform)command.context;
        RandomizeChildren(transform);
    }

    // 随机摆放子节点位置的函数
    private static void RandomizeChildren(Transform parentTransform) {
        // 获取父节点下的所有子节点
        // Transform[] children = parentTransform.GetComponentsInChildren<Transform>();

        // 获取父节点的所有直接子节点
        List<Transform> children = new List<Transform>();
        for (int i = 0; i < parentTransform.childCount; i++) {
            children.Add(parentTransform.GetChild(i));
        }

        children.ForEach(e => {
            Vector3 randomPosition = parentTransform.position + new Vector3(
                Random.Range(-200, 200f),
                Random.Range(-200f, 200f),
                0
                );

            // 设置子节点的位置
            e.position = randomPosition;
        });

        LogTools.LogGreen("子节点数量: " + children);
        // 遍历每个子节点（跳过父节点本身）
        // for (int i = 1; i < children.Length; i++) {
        //     // 生成随机位置
        //     Vector3 randomPosition = parentTransform.position + new Vector3(
        //         Random.Range(-90, 90f),
        //         Random.Range(-80f, 80f),
        //         0
        //         );
        //
        //     // 设置子节点的位置
        //     children[i].position = randomPosition;
        // }
    }
}