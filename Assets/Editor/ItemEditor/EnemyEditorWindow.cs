using System.Collections.Generic;
using System.IO;
using System.Linq;
using QFramework;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;

namespace MyEditor.Editor {
    public class EnemyEditorWindow : OdinMenuEditorWindow {

        [MenuItem("Tools/怪物编辑器/打开怪物编辑器", priority = 0)]
        private static void Open() {
            EnemyEditorWindow window = GetWindow<EnemyEditorWindow>();
            window.titleContent = new GUIContent("怪物编辑器");
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 500);
        }
        [MenuItem("Tools/怪物编辑器/注册所有怪物到编辑器", priority = 1)]
        public static void RegisterItemsToTheDatabase() {
            //注册数据到数据库

            // EnemyListScriptableConfig enemyListScriptableConfig = AssetDatabase.LoadAssetAtPath<EnemyListScriptableConfig>("Assets/Art/ScriptableObject_Data/Configs/EnemyListConfig.asset");
            // enemyListScriptableConfig.EnemyAttributeStateScriptableConfigs.Clear();
            // List<EnemyAttributeStateScriptableConfig> all = EditorFileTools.GetEditroAllBaseItem<EnemyAttributeStateScriptableConfig>("Assets/Art/ScriptableObject_Data/EnemyConfig");
            // enemyListScriptableConfig.EnemyAttributeStateScriptableConfigs.AddRange(all);
            // enemyListScriptableConfig.Save();
            // Debug.Log("注册所有怪物到编辑器 Success!");
        }


        protected override OdinMenuTree BuildMenuTree() {
            OdinMenuTree tree = new OdinMenuTree(true);
            tree.DefaultMenuStyle.IconSize = 28.00f;
            tree.Config.DrawSearchToolbar = true;
            tree.Config.DrawScrollView = true;

            IEnumerable<OdinMenuItem> odinMenuItems = tree.AddAllAssetsAtPath("", "Assets/Art/ScriptableObject_Data/EnemyConfig/", typeof(ScriptableObject), true);
            List<OdinMenuItem> itemsToRemove = new List<OdinMenuItem>();

            // tree.EnumerateTree(e => {
            //     if (e.Value is BaseItemScriptableObject itemScriptableObject) {
            //         if (!itemScriptableObject.isEnable) { //剔除不可用的物品
            //             itemsToRemove.Add(e);
            //         }
            //     }
            // });

            // foreach (OdinMenuItem itemToRemove in itemsToRemove) {
            // itemToRemove.Parent.ChildMenuItems.Remove(itemToRemove);
            // }

            // foreach (OdinMenuItem odinMenuItem in odinMenuItems) {
            // AddDragHandles(odinMenuItem);
            // }
            // tree.EnumerateTree().AddIcons<BaseItemScriptableObject>(x => x.itemIcon);
            return tree;
        }

        private void AddDragHandles(OdinMenuItem menuItem) {
            menuItem.OnDrawItem += x => DragAndDropUtilities.DragZone(menuItem.Rect, menuItem.Value, false, false);
        }


        protected override void OnBeginDrawEditors() {
            OdinMenuItem selected = this.MenuTree.Selection.FirstOrDefault();
            int toolbarHeight = this.MenuTree.Config.SearchToolbarHeight;

            // 绘制带有当前选定菜单项名称的工具栏。
            SirenixEditorGUI.BeginHorizontalToolbar(toolbarHeight);
            if (selected != null) {
                GUILayout.Label(selected.Name);
            }

            if (SirenixEditorGUI.ToolbarButton(new GUIContent("转到文件"))) {
                //跳转到 当前鼠标所选文件
                Selection.activeObject = (Object)this.MenuTree.Selection.FirstOrDefault()?.Value;
            }

            SirenixEditorGUI.EndHorizontalToolbar();
        }
    }



}