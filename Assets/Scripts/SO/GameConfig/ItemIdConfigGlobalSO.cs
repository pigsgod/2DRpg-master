using System;
using System.Collections.Generic;
using Enemy;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace XiaoBei.Enemy.Config {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/游戏全局配置/创建游戏道具ID配置表", order = 0)]
    public class ItemIdConfigGlobalSO : ScriptableObject {


        [Header("材料类")]
        [LabelText("经验值")]
        public MaterialInventoryItemSO Exp;


        [LabelText("金币")]
        public MaterialInventoryItemSO Coin;


        [LabelText("钻石")]
        public MaterialInventoryItemSO Gem;


        [LabelText("强化石")]
        public MaterialInventoryItemSO Materials_QiangHuaShi;


        [LabelText("精炼石")]
        public MaterialInventoryItemSO Materials_JingLianShi;

        [Header("分解相关材料")]
        [Space]
        [Space]
        [LabelText("分解 普通 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_PuTong;

        [LabelText("分解 良好 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_Good;

        [LabelText("分解 卓越 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_Excellent;

        [LabelText("分解 稀有 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_Uncommon;

        [LabelText("分解 传奇 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_Tale;

        [LabelText("分解 史诗 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_Epic;

        [LabelText("分解 暗金 装备给予的材料")]
        public MaterialInventoryItemSO Materials_Decomposition_DarkGold;

        [Space]
        [Space]
        [Space]
        [Space]
        [Header("特殊装备类")]
        /// <summary>
        /// 魔戒ID 反射另外一枚戒指
        /// </summary>
        [LabelText("魔戒ID 反射另外一枚戒指")]
        public EquipmentInventoryItemSO Ring_MoJie;

    }


}