using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei.Tools;

namespace XiaoBei {

    [CreateAssetMenu(fileName = "InventoryDataBaseSO", menuName = "游戏配置/库存系统/创建数据库")]
    public class InventoryDatabaseSO : ScriptableObject {

        /// <summary>
        ///     存储所有的列表
        /// </summary>
        [PropertyOrder(2)]
        public List<BaseInventoryItemSO> list;

#if UNITY_EDITOR
        [PropertyOrder(1)]
        [Button("注册到列表")]
        public void RegisterSkill() {
            this.list.Clear();
            List<BaseInventoryItemSO> list = EditorFileTools.GetEditroAllBaseItem<BaseInventoryItemSO>("Assets/Art/DefaultPackage/Configs/SO/Inventory/");

            //剔除 list 不可用的
            for (int i = list.Count - 1; i >= 0; i--) {
                if (!list[i].isEnable) {
                    list.RemoveAt(i);
                }
            }

            this.list.AddRange(list);
            this.Save();
            LogTools.LogGreen("注册到列表成功" + name);
        }
#endif

    }

}