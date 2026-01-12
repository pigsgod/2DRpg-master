#region

using System.Collections.Generic;
using Enemy;
using QFramework;
using UnityEngine;
using XiaoBei.Enemy.Config;

#endregion

namespace XiaoBei {

    public class ObjectPoolManager : MonoSingleton<ObjectPoolManager> {

        public List<ObjectPool> objectPools;


        public override void OnSingletonInit() {
            objectPools = new List<ObjectPool>();
            objectPools.Add(new ObjectPool() {
                PrefabName = "DamageTip",
                Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/Prefabs/GameLayer/ObjectPool/DamageTip.prefab")
            });
            // objectPools.Add(new ObjectPool() {
            //     PrefabName = "HealthBar",
            //     Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/Prefabs/GameLayer/ObjectPool/HealthBar.prefab")
            // });
            objectPools.Add(new ObjectPool() {
                PrefabName = "Projectiles",
                Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/Prefabs/GameLayer/ObjectPool/Projectiles/Projectiles.prefab")
            });
            objectPools.Add(new ObjectPool() {
                PrefabName = "DropItem",
                Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/Prefabs/GameLayer/ObjectPool/DropItem.prefab")
            });
            objectPools.Add(new ObjectPool() {
                PrefabName = "PickingGoItem",
                Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/Prefabs/GameLayer/ObjectPool/PickingGoItem.prefab")
            });
            objectPools.Add(new ObjectPool() {
                PrefabName = "Go_Tips",
                Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/UIPrefab/MessageBoxPanel/Go_Tips.prefab")
            });
            objectPools.Add(new ObjectPool() {
                PrefabName = "EmptySlot",
                Prefab = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/Prefabs/Common/EmptySlot.prefab"),
                InitialSize = 80
            });
            Init();
        }

        public void Init() {
            objectPools.ForEach(e => {
                e.SetFatherTransform(new GameObject(e.PrefabName + "_Pool").Parent(transform).transform);
                e.Initialize();
            });
        }

        /// <summary>
        /// 回收所有内容到对象池中
        /// </summary>
        public void RecoveryAll() {
            foreach (var e in objectPools) {
                if (e.PrefabName.Equals("EmptySlot")) {
                    continue;
                }

                e.RecoveryAll();
            }
        }

        public void RecoveryAllByType<T>() where T : MonoBehaviour {
            foreach (ObjectPool objectPool in objectPools)
                if (objectPool.Prefab.TryGetComponent<T>(out T component)) {
                    objectPool.RecoveryAll();
                }
        }


        /// <summary>
        ///     从对象池中获取对象
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public GameObject GetGameObjectByName(string name) {
            ObjectPool pool = objectPools.Find(e => e.PrefabName == name);
            if (pool == null) {
                LogTools.LogGreen(name + " _没有找到对应的对象池");
                return null;
            }

            return pool.GetObject();
        }

        public T GetGameObjectByType<T>() where T : MonoBehaviour {
            // var pool = objectPools.Find(e => e.PrefabName == typeof(T).Name);

            foreach (ObjectPool objectPool in objectPools)
                if (objectPool.Prefab.TryGetComponent<T>(out T component)) {
                    return objectPool.GetObject().GetComponent<T>();
                }

            // if (pool == null) {
            // LogTools.LogGreen(typeof(T).Name + " _没有找到对应的对象池");
            // return null;
            // }
            // return pool.GetObject().GetComponent<T>();
            LogTools.LogGreen(typeof(T).Name + " _没有找到对应的对象池");
            return null;
        }


        /// <summary>
        /// 获取怪物对象池中的对象
        /// 如果没有则创建一个新的对象池
        /// </summary>
        /// <param name="enemyConfigSo"></param>
        /// <returns></returns>
        public GameObject GetEnemyObject(int dungeonLevel, EnemyConfigSO enemyConfigSo, Vector2 initEnemyPosition) {
            //判断是否有对应的对象池
            string prefabName = enemyConfigSo.enemyId + "_" + enemyConfigSo.enemyName;
            ObjectPool pool = objectPools.Find(e => e.PrefabName == prefabName);
            if (pool == null) {
                ObjectPool objectPool = new() {
                    Prefab = enemyConfigSo.enemyPrefab,
                    InitialSize = 1,
                    PrefabName = prefabName
                };
                objectPool.SetFatherTransform(new GameObject($"{prefabName}_Pool").Parent(transform).transform);
                objectPools.Add(objectPool);
                pool = objectPool;
            }

            GameObject enemyPrefab = pool.GetObject();
            BaseEnemy baseEnemy = enemyPrefab.GetComponent<BaseEnemy>();
            baseEnemy.InitEnemy(dungeonLevel, enemyConfigSo, initEnemyPosition);
            return enemyPrefab;
        }
    }

}