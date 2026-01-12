using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using QFramework;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEngine;
using XiaoBei;
using XiaoBei.Tools;
using OdinMenuEditorWindow = Sirenix.OdinInspector.Editor.OdinMenuEditorWindow;

namespace MyEditor.Editor {
    public class ItemsEditorWindow : OdinMenuEditorWindow {

        [MenuItem("Tools/物品编辑器/打开物品编辑器", priority = 0)]
        private static void Open() {
            ItemsEditorWindow window = GetWindow<ItemsEditorWindow>();
            window.titleContent = new GUIContent("物品编辑器");
            window.position = GUIHelper.GetEditorWindowRect().AlignCenter(800, 500);
        }


        protected override OdinMenuTree BuildMenuTree() {
            OdinMenuTree tree = new OdinMenuTree(true);
            tree.DefaultMenuStyle.IconSize = 28.00f;
            tree.Config.DrawSearchToolbar = true;
            tree.Config.DrawScrollView = true;

            IEnumerable<OdinMenuItem> odinMenuItems = tree.AddAllAssetsAtPath("", "Assets/Art/DefaultPackage/Configs/SO/Inventory/", typeof(ScriptableObject), true);
            List<OdinMenuItem> itemsToRemove = new List<OdinMenuItem>();

            tree.EnumerateTree(e => {
                if (e.Value is BaseInventoryItemSO itemScriptableObject) {
                    if (!itemScriptableObject.isEnable) { //剔除不可用的物品
                        itemsToRemove.Add(e);
                    }
                }
            });

            // itemsToRemove 按照 id 排序 从小到大

            foreach (OdinMenuItem itemToRemove in itemsToRemove) {
                itemToRemove.Parent.ChildMenuItems.Remove(itemToRemove);
                // LogTools.LogGreen(itemToRemove.Parent.ChildMenuItems);
            }
            // LogTools.LogGreen(itemsToRemove);


            foreach (OdinMenuItem itemToRemove in odinMenuItems) {
                // LogTools.LogGreen(itemToRemove);
                itemToRemove.ChildMenuItems.ForEach(e => {
                    e.ChildMenuItems.Sort((x, y) => ExtractId(x.Name).CompareTo(ExtractId(y.Name)));
                });
                AddDragHandles(itemToRemove);
                // itemToRemove.Parent.ChildMenuItems.Sort((x, y) => ExtractId(x.Name).CompareTo(ExtractId(y.Name)));
            }
            tree.EnumerateTree().AddIcons<BaseInventoryItemSO>(x => x.itemIcon);
            return tree;
        }

        private void AddDragHandles(OdinMenuItem menuItem) {
            menuItem.OnDrawItem += x => DragAndDropUtilities.DragZone(menuItem.Rect, menuItem.Value, false, false);
        }

        /// <summary>
        /// 提取物品名称中的ID
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        int ExtractId(string name) {
            string idString = Regex.Match(name, @"\d+").Value;
            if (idString.IsNullOrEmpty()) {
                return 0;
            }
            return int.Parse(idString);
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

        [MenuItem("Tools/物品编辑器/转到物品数据库列表", priority = 1)]
        public static void RegisterItemsToTheDatabase() {
           EditorTools.SelectFile("Assets/Art/DefaultPackage/Configs/SO/List/InventoryDataBaseSO.asset");
        }
        
       

        // [MenuItem("Tools/物品编辑器/所有物品重新生成ID 并且注册到数据库", priority = 2)]
        // public static void RecreateItemID() {
        //     List<BaseItemScriptableObject> all = EditorFileTools.GetEditroAllBaseItem<BaseItemScriptableObject>("Assets/Art/ScriptableObject_Data/Inventory");
        //     foreach (BaseItemScriptableObject item in all) {
        //         if (item.isEnable) {
        //             item.GenerateRandomID();
        //             item.Save();
        //         }
        //
        //     }
        //     RegisterItemsToTheDatabase();
        //
        //     Debug.Log("全部生成随机ID完成");
        // }

    }



}