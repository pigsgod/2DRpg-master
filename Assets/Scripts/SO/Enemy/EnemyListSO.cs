using System.Collections.Generic;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei.Tools;

namespace XiaoBei.Enemy.Config {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/怪物配置/创建怪物列表", order = 0)]
    public class EnemyListSO : ScriptableObject {

        /// <summary>
        ///     存储所有怪物的列表
        /// </summary>
        [PropertyOrder(2)]
        public List<EnemyConfigSO> list;


#if UNITY_EDITOR
        [PropertyOrder(1)]
        [Button("注册到列表")]
        public void RegisterSkill() {
            list = EditorFileTools.GetEditroAllBaseItem<EnemyConfigSO>("Assets/Art/DefaultPackage/Configs/SO/Enemys");

            //剔除 名字为 模板的 元素
            for (int i = list.Count - 1; i >= 0; i--)
                if (list[i].enemyName.Equals("模板")) {
                    list.RemoveAt(i);
                }


            this.Save();
            LogTools.LogGreen("注册到列表成功");
        }
#endif

    }

}