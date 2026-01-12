using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MyEditor.Editor {
    public class EditorTools {
     

        public static void SelectFile(string path) {
            Selection.objects = new[] {
                AssetDatabase.LoadAssetAtPath<Object>(path)
            };
        }
        
        [MenuItem("Tools/存档/删除所有存档", priority = 0)]
        public static void RemoveAllSaveData() {
            string folderPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), "SaveDatas");
            // 获取目标文件夹中的所有文件路径
            string[] filePaths = Directory.GetFiles(folderPath);
            // 逐个删除文件
            foreach (string filePath in filePaths) {
                File.Delete(filePath);
            }
            Debug.Log("删除所有存档完成");
        }

    }
}