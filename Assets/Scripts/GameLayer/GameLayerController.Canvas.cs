using System;
using System.Collections.Generic;
using System.Linq;
using Enemy;
using Enemy.Quest;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei;


namespace XiaoBei {

    public partial class GameLayerController {




        /// <summary>
        /// 重新排列世界画布中的掉落物品层级关系
        /// </summary>
        public void RearrangeTheDropLevelUI() {
            DropItem[] dropItems = EnemyDropParent.GetComponentsInChildren<DropItem>();
            Array.Sort(dropItems, (x, y) => y.GetComponent<RectTransform>().anchoredPosition.y.CompareTo(x.GetComponent<RectTransform>().anchoredPosition.y));
            for (int i = 0; i < dropItems.Length; i++) {
                DropItem dropItem = dropItems[i];
                dropItem.Hide();
                dropItem.Show();
                dropItem.GetComponent<RectTransform>().SetSiblingIndex(i);
            }

        }

    }

}