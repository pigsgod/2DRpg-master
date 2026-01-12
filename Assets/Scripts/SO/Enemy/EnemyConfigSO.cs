using Enemy;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace XiaoBei.Enemy.Config {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/怪物配置/创建基础怪物属性", order = 0)]
    public class EnemyConfigSO : ScriptableObject {
        [Header("怪物ID")]
        [InlineButton("一键初始化")]
        public string enemyId;

        [Header("怪物名称")]
        public string enemyName;

        [Header("是否启用有限状态机")]
        public bool openFSM = true;

        [Header("怪物预制体")]
        public GameObject enemyPrefab;


        [Header("怪物默认动画模式")]
        public EnemyAnimatonMode defaultEnemyAnimatonMode = EnemyAnimatonMode.FantasyAnimation;

        [Header("是否是Boss")]
        public bool isBoss;

        [Header("缩放比例")]
        public Vector3 scale = Vector3.one;


#if UNITY_EDITOR
        public void 一键初始化() {
            // 从 name中 获取出 怪物的数字ID
            string[] split = name.Split('_');
            enemyId = "Enemy_" + split[0];
            enemyName = split[1];
            // 加载 Assets/Art/Prefabs/Enemys/3_灰熊.prefab 

            string prefabPath = "Assets/Art/Prefabs/Enemys/" + name + ".prefab";

            // 使用 AssetDatabase 加载预制体
            GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (enemyPrefab.IsNull()) {
                LogTools.LogError($"没有找到 {prefabPath} 的预制体");

            }

            this.enemyPrefab = enemyPrefab;

        }
#endif
    }

}