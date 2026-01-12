using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei.Tools;

namespace XiaoBei.TalentTree {


    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/天赋树配置/创建天赋树集合列表", order = 0)]
    public class TalentListSO : ScriptableObject {

        /// <summary>
        ///     存储的列表
        /// </summary>
        [PropertyOrder(2)]
        public List<TalentItemConfig> list;


#if UNITY_EDITOR
        [PropertyOrder(1)]
        [Button("注册到列表")]
        public void RegisterSkill() {
            list.Clear();
            List<TalentItemConfig> skills = EditorFileTools.GetEditroAllBaseItem<TalentItemConfig>("Assets/Art/DefaultPackage/Configs/SO/TalentTree");
            list.AddRange(skills);
            this.Save();
            LogTools.LogGreen("注册到列表成功");
        }
#endif
    }

}