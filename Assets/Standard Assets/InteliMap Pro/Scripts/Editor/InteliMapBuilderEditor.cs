using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;

namespace InteliMapPro
{
    [CustomEditor(typeof(InteliMapBuilder))]
    public class InteliMapBuilderEditor : Editor
    {
        private InteliMapBuilder sb;

        private void OnEnable()
        {
            sb = (InteliMapBuilder)target;
        }

        public override void OnInspectorGUI()
        {
            if (sb.buildResult == GeneratorBuildResult.InProgress)
            {
                if (GUILayout.Button("取消构建"))
                {
                    sb.CancelBuild();
                }
                if (GUILayout.Button("保存并退出构建"))
                {
                    sb.SaveAndQuitBuild();
                }
            }
            else
            {
                if (sb.generator != null &&
                    (sb.neighborhoodRadius != sb.generator.weights.GetNeighborhoodRadius() ||
                    sb.generatorSettings.acknowledgeBounds != sb.generator.weights.acknowledgeBounds ||
                    sb.generatorSettings.useXPositionAsInput != sb.generator.weights.useXPositionAsInput ||
                    sb.generatorSettings.useYPositionAsInput != sb.generator.weights.useYPositionAsInput))
                {
                    EditorGUILayout.HelpBox("请注意，一些设置，如邻域半径、位置输入和确认边界，一旦创建生成器就不能更改。它们将不会在训练生成器时更改。", MessageType.Info);

                    if (GUILayout.Button("恢复发电机设置"))
                    {
                        sb.neighborhoodRadius = sb.generator.weights.GetNeighborhoodRadius();
                        sb.generatorSettings.acknowledgeBounds = sb.generator.weights.acknowledgeBounds;
                        sb.generatorSettings.useXPositionAsInput = sb.generator.weights.useXPositionAsInput;
                        sb.generatorSettings.useYPositionAsInput = sb.generator.weights.useYPositionAsInput;
                    }

                    GUILayout.Space(20.0f);
                }

                base.OnInspectorGUI();

                GUILayout.Space(20.0f);

                if (GUILayout.Button("构建发电机"))
                {
                    sb.Build();
                }

                if (sb.generator != null && GUILayout.Button("创建发电机组件"))
                {
                    InteliMapGenerator gen = sb.gameObject.AddComponent<InteliMapGenerator>();
                    gen.Build(sb.buildMaps[0].mapLayers, sb.generator);
                }

                InteliMapGenerator generator = sb.gameObject.GetComponent<InteliMapGenerator>();

                if (sb.generator != null && generator != null && GUILayout.Button("更换发电机部件"))
                {
                    generator.Build(sb.buildMaps[0].mapLayers, sb.generator);
                }
            }

            switch (sb.buildResult)
            {
                case GeneratorBuildResult.None:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("发电机尚未建成。输入一些构建地图，然后点击“构建生成器”来构建生成器。", MessageType.None);
                    break;
                case GeneratorBuildResult.InProgress:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox(
                        "构建数据:" +
                        "\nBuild in progress. " + sb.epoch + " / " + sb.epochs + " epochs." +
                        "\nTotal Epochs: " + sb.totalEpochs + " epochs." +
                        "\nLast 20 Epoch AVG Loss: " + sb.avgLossLast20Epochs +
                        "\nLast Iteration Loss: " + sb.lossLastIteration +
                        "\nTime Started: " + sb.startTime.ToString("dddd MMMM dd, HH:mm:ss") +
                        "\nTime Elapsed: " + DateTime.Now.Subtract(sb.startTime).ToString("hh\\:mm\\:ss") +
                        "\nCurrent Learning Rate: " + sb.currentLearningRate +
                        "\n\nSettings:" +
                        "\nUnique Tile Count: " + sb.generator.uniqueTiles.Length +
                        "\nConnectivity: " + ConnectivityData.GetConnectivityTypeString(sb.generatorSettings.connectivity) +
                        "\nNeighborhood Radius: " + sb.generator.weights.GetNeighborhoodRadius() + " [" + (sb.generator.weights.GetNeighborhoodRadius() * 2 + 1) + "x" + (sb.generator.weights.GetNeighborhoodRadius() * 2 + 1) + "]" +
                        "\nPositional Inputs: X: [" + (sb.generator.weights.useXPositionAsInput ? "X" : "_") + "] Y: [" + (sb.generator.weights.useYPositionAsInput ? "X" : "_") + "]" +
                        "\nAcknowledge Bounds: " + sb.generator.weights.acknowledgeBounds +
                        "\nEnforce Border Connectivity: " + sb.generator.borderConnectivity.enforceConnectivity, MessageType.None);
                    break;
                case GeneratorBuildResult.Cancelled:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("警告。构建取消。", MessageType.Warning);
                    break;
                case GeneratorBuildResult.Success:
                    if (sb.endTime.Subtract(sb.startTime).Milliseconds > 0)
                    {
                        GUILayout.Space(20.0f);
                        EditorGUILayout.HelpBox("构造完成.\n" +
                            "时间: " + sb.endTime.Subtract(sb.startTime).ToString("hh\\:mm\\:ss") +
                            "\nEpochs trained: " + sb.epoch + " epochs.", MessageType.Info);
                    }
                    break;
                case GeneratorBuildResult.NanError:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("错误。建立终止。内部的学习机制之一遇到了NaN值。这很可能是学习率过高的结果，降低它并重试。", MessageType.Error);
                    break;
                case GeneratorBuildResult.MismatchedLayers:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("错误。并不是所有的构建地图都有相同数量的图层。所有的建造地图必须有相同的层数。", MessageType.Error);
                    break;
                case GeneratorBuildResult.NullMaps:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("错误。build maps中的一些maps是null，这些必须不是null。", MessageType.Error);
                    break;
                case GeneratorBuildResult.ZeroMaps:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("错误。输入零张地图，必须至少有一张地图。", MessageType.Error);
                    break;
                case GeneratorBuildResult.InvalidCommonality:
                    GUILayout.Space(20.0f);
                    EditorGUILayout.HelpBox("错误。一个或多个构建地图具有无效的共性。没有任何共性可以是负面的，至少有一个必须是正面的。", MessageType.Error);
                    break;
            }
        }
    }
}