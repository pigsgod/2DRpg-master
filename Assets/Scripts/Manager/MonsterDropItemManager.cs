using System;
using System.Collections.Generic;
using Enemy;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace XiaoBei {

    public class MonsterDropItemManager : MonoSingleton<MonsterDropItemManager> {

        private Dictionary<string, EnemyDroppedConfig> enemyDroppedConfigDictionary;

        public override void OnSingletonInit() {
            enemyDroppedConfigDictionary = new Dictionary<string, EnemyDroppedConfig>();
        }


        /// <summary>
        /// 加载文本中的爆率 掉落到世界空间
        /// </summary>
        /// <param name="enemy"></param>
        public void LoadingTxtEnemyDropItems(BaseEnemy enemy) {
            string enemyName = string.Empty;
            if (enemy.EnemyConfigSo.IsNotNull()) {
                enemyName = enemy.EnemyConfigSo.enemyName;
            }

            List<EnemyDroppedItemList> enemyDroppedItemList = GetEnemyDroppedItemList(enemyName);
            if (enemyDroppedItemList.IsNullOrEmpty()) {
                return;
            }

            //先获取怪物完整的掉落列表 然后根据权重计算掉落物品
            List<EnemyDroppedItemList> enemyDroppedItemLists = CalculateDropItemList(enemyDroppedItemList);
            //根据掉落物品列表生成掉落物品
            enemyDroppedItemLists.ForEach(e => { DropItems(enemy, e.item, e.amount); });
            // LogTools.LogGreen($"怪物死亡,怪物是: {enemy.name} 准备开始掉落物品");
            // enemyDroppedItemLists.ForEach(e => { LogTools.LogYellow($"掉落的物品是: {e.item.itemName} 数量: {e.amount} 概率: {e.probability}"); });
        }

        /// <summary>
        /// 怪物随机掉落的物品
        /// </summary>
        /// <param name="enemy"></param>
        public void RandomEnemyDropItems(BaseEnemy enemy) {
           int itemCount = Random.Range(0,  2);
           List<BaseInventoryItemSO> items =  ItemDataBaseManager.Instance.GetRandomGlobalDropItems(enemy,itemCount);

           items.ForEach(e => {
               DropItems(enemy, e, 1);
           });

           // 三分之一的几率掉落金币
           if (Random.Range(0, 3) == 1) {
               BaseInventoryItemSO coinSo = ItemDataBaseManager.Instance.GetItemById(GameGlobalConfigManager.ItemIdConfigGlobalSo.Coin.id);
               //根据 enemy.enemyDataStruct.enemyLevel 掉落金币数量
               float coinCount = enemy.enemyDataStruct.enemyLevel * (Random.Range(100f,300f));
               DropItems(enemy,coinSo,(int)coinCount);
           }

        }


        /// <summary>
        /// 掉落物品到世界空间
        /// </summary>
        /// <param name="enemy"> 哪个敌人掉落的</param>
        /// <param name="item"> 物品信息</param>
        /// <param name="count">数量</param>
        private void DropItems(BaseEnemy enemy, BaseInventoryItemSO item, int count) {
            ObjectPoolManager.Instance.GetGameObjectByType<DropItem>()
                             .Parent(GameLayerController.Instance.EnemyDropParent)
                             .Self(self => { self.SetData(item, count, enemy); });
        }


        /// <summary>
        /// 根据权重计算掉落物品
        /// </summary>
        /// <param name="enemyDroppedItemLists"></param>
        /// <returns></returns>
        private static List<EnemyDroppedItemList> CalculateDropItemList(List<EnemyDroppedItemList> enemyDroppedItemLists) {
            List<EnemyDroppedItemList> dropItemList = new();
            foreach (EnemyDroppedItemList enemyDroppedItemList in enemyDroppedItemLists)
                if (Random.Range(0, 100) < enemyDroppedItemList.probability) {
                    dropItemList.Add(enemyDroppedItemList);
                }

            return dropItemList;
        }


        /// <summary>
        /// 敌人死亡具体掉落的物品列表
        /// 没有经过权重计算的 完整的掉落列表
        /// </summary>
        /// <param name="enemyName">敌人名称</param>
        public List<EnemyDroppedItemList> GetEnemyDroppedItemList(string enemyName) {
            if (enemyDroppedConfigDictionary.TryGetValue(enemyName, out EnemyDroppedConfig value)) {
                return value.droppedItemList;
            }

            return LoadEnemyDroppedConfig(ResManager.LoadAsset<TextAsset>($"Assets/Art/DefaultPackage/Configs/EnemyDrop/{enemyName}.txt"), enemyName);
        }


        /// <summary>
        /// 加载单个怪物配置
        /// </summary>
        /// <param name="textAsset"></param>
        /// <returns></returns>
        public List<EnemyDroppedItemList> LoadEnemyDroppedConfig(TextAsset textAsset, string enemyName = null) {
            if (textAsset == null) {
                LogTools.LogWarning(enemyName + "爆率文件为空!");
                return null;
            }

            string[] lines = textAsset.text.Split('\n');
            List<EnemyDroppedItemList> enemyDroppedItemLists = new();
            foreach (string line in lines) {
                if (line.Contains("#")) {
                    continue;
                }

                if (line.Equals("\r") || line.Equals("\n") || line.Equals("\r\n")) {
                    continue;
                }

                string[] values = line.Trim().Split(' ');
                if (values.Length > 2) {
                    string itemName = values[0];
                    int itemAmount = 1;
                    float probability = 0f;
                    string[] percentage = null;

                    if (values.Length == 2) {
                        percentage = values[1].Split("/");
                    }

                    if (values.Length == 3) {
                        percentage = values[2].Split("/");
                        itemAmount = int.Parse(values[1]);
                    }

                    probability = float.Parse(percentage[0]) / float.Parse(percentage[1]) * 100;
                    enemyDroppedItemLists.Add(new EnemyDroppedItemList() {
                        item = ItemDataBaseManager.Instance.GetItemByItemName(itemName),
                        probability = probability,
                        amount = itemAmount
                    });
                }
            }

            enemyDroppedConfigDictionary.Add(enemyName, new EnemyDroppedConfig() {
                enemyName = enemyName,
                droppedItemList = enemyDroppedItemLists
            });
            return enemyDroppedItemLists;
        }



    }


    [Serializable]
    public class EnemyDroppedConfig {

        [LabelText("敌人名称")] public string enemyName;

        [LabelText("掉落的物品列表")] public List<EnemyDroppedItemList> droppedItemList;

    }

    [Serializable]
    public class EnemyDroppedItemList {
        [LabelText("掉落的物品")] public BaseInventoryItemSO item;

        [LabelText("掉落数量")] public int amount;

        [LabelText("掉落概率")] public float probability;
    }

}