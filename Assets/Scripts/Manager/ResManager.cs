using System;
using QFramework;
using YooAsset;
using Object = UnityEngine.Object;

namespace XiaoBei {

    public static class ResManager {


        public static T LoadAsset<T>(string assetName) where T : Object {
            return LoadAsset<T>(YooAssetsConstant.DefaultPackage, assetName);
        }

        /// <summary>
        ///     同步加载资源
        /// </summary>
        /// <param name="assetName"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static T LoadAsset<T>(string packageName, string assetName) where T : Object {
            ResourcePackage resourcePackage = YooAssets.GetPackage(packageName);
            if (resourcePackage.IsNull()) {
                LogTools.LogError($"资源包{packageName}不存在");
                return null;
            }

            if (resourcePackage.InitializeStatus != EOperationStatus.Succeed) {
                LogTools.LogError($"资源包{packageName}未初始化成功");
                return null;
            }

            if (!resourcePackage.CheckLocationValid(assetName)) {
                // LogTools.LogError($"资源包{packageName}中不存在{assetName}");
                return null;
            }

            LogTools.LogCyan($"资源 => 从资源包 {packageName} 中加载  {assetName}  ");
            return resourcePackage.LoadAssetSync<T>(assetName).AssetObject as T;
        }

    }

}