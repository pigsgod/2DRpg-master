using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei.Tools;

namespace XiaoBei {

    [CreateAssetMenu(fileName = "NewItem", menuName = "游戏配置/装备特殊词缀系统/创建列表")]
    public class SpecialAttributeListSO : ScriptableObject {

        /// <summary>
        ///   存储所有词缀的列表
        /// </summary>
        [PropertyOrder(2)]
        public List<SpecialAttributeSO> list;


        // #if UNITY_EDITOR
        //         [PropertyOrder(1)]
        //         [Button("注册到列表")]
        //         public void RegisterSkill() {
        //             list =  EditorFileTools.GetEditroAllBaseItem<SpecialAttributeSO>("Assets/Art/DefaultPackage/Configs/SO/SpecialAttribute");
        //             this.Save();
        //             LogTools.LogGreen("注册到列表成功");
        //         }
        // #endif

    }

}