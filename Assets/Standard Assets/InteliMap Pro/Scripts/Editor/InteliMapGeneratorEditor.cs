using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace InteliMapPro
{
    [CustomEditor(typeof(InteliMapGenerator))]
    public class InteliMapGeneratorEditor : Editor
    {
        private InteliMapGenerator mg;

        private void OnEnable()
        {
            mg = (InteliMapGenerator)target;

            EditorApplication.update += () => mg.fillCoroutine?.MoveNext();
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            GUILayout.Space(10.0f);

            if (GUILayout.Button("Clear Bounds"))
            {
                RecordMapUndo();

                mg.ClearBounds();
            }
            if (GUILayout.Button("Generate"))
            {
                RecordMapUndo();

                try
                {
                    mg.StartGeneration();
                }
                catch (System.Exception ex)
                {
                    Debug.LogError(ex.Message);
                }
            }
            if (GUILayout.Button("Clear and Generate"))
            {
                RecordMapUndo();

                mg.ClearBounds();
                try
                {
                    mg.StartGeneration();
                }
                catch (System.Exception ex)
                {
                    Debug.LogError(ex.Message);
                }
            }

            GUILayout.Space(10.0f);

            if (mg.generatorData == null)
            {
                EditorGUILayout.HelpBox($"警告:此生成器没有分配给它的生成器数据。你可以使用InteliMapBuilder组件来构建生成器数据。", MessageType.Warning);
            }
            else
            {
                if (mg.mapToFill == null)
                {
                    EditorGUILayout.HelpBox($"警告:空的mapToFill。生成时必须指定要填充的地图。", MessageType.Warning);
                }
                else if (mg.mapToFill.Count != mg.generatorData.layerCount)
                {
                    EditorGUILayout.HelpBox($"警告:无效的mapToFill。这个生成器是为 {mg.generatorData.layerCount} 图层，但mapToFill包含 {mg.mapToFill.Count} 层.", MessageType.Warning);
                }

                GUILayout.Label($"Generator Info:");
                GUILayout.Label($"      {mg.generatorData.layerCount} layers.");
                GUILayout.Label($"      {mg.NumUniqueTiles()} unique tiles.");
                GUILayout.Label($"      Neighborhood radius of {mg.GetNeighborhoodRadius()}.");
                GUILayout.Label($"      {mg.GetParameterCount()} total parameters.");
                GUILayout.Label($"      {mg.generatorData.weights.epochsTrained} total epochs trained.");
                GUILayout.Label($"      Connectivity: {ConnectivityData.GetConnectivityTypeString(mg.generatorData.connectivityType)}");
                GUILayout.Label($"      Positional Inputs: X: [" + (mg.generatorData.weights.useXPositionAsInput ? "X" : "_") + "] Y: [" + (mg.generatorData.weights.useYPositionAsInput ? "X" : "_") + "]");
                GUILayout.Label($"      Acknowledges bounds: {mg.generatorData.weights.acknowledgeBounds}.");
                GUILayout.Label($"      Enforces border connectivity: {mg.generatorData.borderConnectivity.enforceConnectivity}.");
            }
        }

        private void RecordMapUndo()
        {
            for (int layer = 0; layer < mg.generatorData.layerCount; layer++)
            {
                Undo.RecordObject(mg.mapToFill[layer], mg.mapToFill[layer].name);
            }
        }
    }
}