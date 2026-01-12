using System;
using LitJson;
using QFramework;
using UnityEngine;
using YooAsset;

namespace FrameworkExten {

    public class YooAssetsPanelLoaderPool : AbstractPanelLoaderPool {
        public class ResKitPanelLoader : IPanelLoader {

            public GameObject LoadPanelPrefab(PanelSearchKeys panelSearchKeys) {
                if (!CheckYooAssetPackageState(panelSearchKeys, out ResourcePackage resourcePackage)) return null;
                GameObject assetObject = resourcePackage.LoadAssetSync<GameObject>(panelSearchKeys.AssetBundleLoadPath).AssetObject as GameObject;
                if (assetObject.IsNull()) {
                    LogTools.LogError($" Pannel => 加载失败: 从资源包{panelSearchKeys.AssetBundleName}中加载{panelSearchKeys.PanelType.Name}");
                } else {
                    LogTools.LogGreen($" Pannel => 加载成功: 从资源包{panelSearchKeys.AssetBundleName}中加载{panelSearchKeys.PanelType.Name}");
                }

                return assetObject;
            }


            public void LoadPanelPrefabAsync(PanelSearchKeys panelSearchKeys, Action<GameObject> onLoad) {
                if (!CheckYooAssetPackageState(panelSearchKeys, out ResourcePackage resourcePackage)) return;
                resourcePackage.LoadAssetAsync<GameObject>(panelSearchKeys.AssetBundleLoadPath).Completed += (res) => {
                    if (res.Status == EOperationStatus.Succeed) {
                        onLoad(res.AssetObject as GameObject);
                    }
                };
            }

            public void Unload() { }


            /// <summary>
            /// 检查资源包状态 true 可以使用 false 不可使用
            /// </summary>
            /// <param name="panelSearchKeys"></param>
            /// <param name="resourcePackage"></param>
            /// <returns></returns>
            private bool CheckYooAssetPackageState(PanelSearchKeys panelSearchKeys, out ResourcePackage resourcePackage) {
                resourcePackage = YooAssets.GetPackage(panelSearchKeys.AssetBundleName);
                if (resourcePackage == null) {
                    LogTools.LogError($"资源包{panelSearchKeys.AssetBundleName}不存在");
                    return false;
                }

                if (resourcePackage.InitializeStatus != EOperationStatus.Succeed) {
                    LogTools.LogError($"资源包{panelSearchKeys.AssetBundleName}未初始化成功");
                    return false;
                }

                if (!resourcePackage.CheckLocationValid(panelSearchKeys.AssetBundleLoadPath)) {
                    LogTools.LogError($"资源包{panelSearchKeys.AssetBundleName}中不存在{panelSearchKeys.PanelType.Name}");
                    return false;
                }

                return true;
            }

        }

        protected override IPanelLoader CreatePanelLoader() {
            return new ResKitPanelLoader();
        }
    }

}