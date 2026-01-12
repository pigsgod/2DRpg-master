#if UNITY_EDITOR

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace XiaoBei.Tools {

    public class EditorFileTools {
        /// <summary>
        ///     所有基础道具数据文件
        /// </summary>
        /// <param name="_path"></param>
        /// <returns></returns>
        public static List<T> GetEditroAllBaseItem<T>(string _path) where T : Object {
            List<T> itemScriptableObjects = new();
            //判断路径是否存在
            if (Directory.Exists(_path)) {
                DirectoryInfo dir = new(_path);
                //获取目标路径下的所有文件与文件夹
                FileSystemInfo[] allFilesAndDir = dir.GetFileSystemInfos("*", SearchOption.AllDirectories);
                foreach (FileSystemInfo item in allFilesAndDir) {
                    //忽略.meta
                    if (item.Name.EndsWith(".meta")) continue;
                    //返回文件绝对路径 等于item.FullName
                    Debug.Log(item);
                    //返回文件带后缀名称
                    Debug.Log(item.Name);
                    //返回相对路径
                    string assetsName = item.FullName;
                    assetsName = assetsName.Substring(assetsName.IndexOf("Assets"));
                    T itemScriptable = AssetDatabase.LoadAssetAtPath<T>(assetsName);
                    if (itemScriptable != null) {
                        itemScriptableObjects.Add(itemScriptable);
                    }
                }
            }

            return itemScriptableObjects;
        }
    }

}

#endif