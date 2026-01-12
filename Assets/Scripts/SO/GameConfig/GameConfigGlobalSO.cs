using System;
using System.Collections.Generic;
using Enemy;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace XiaoBei.Enemy.Config {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/游戏全局配置/创建游戏基础全局配置", order = 0)]
    public class GameConfigGlobalSO : ScriptableObject {
        [Header("强化精炼相关")]
        /// <summary>
        ///强化概率
        /// </summary>
        [LabelText("强化概率")]
        public List<ForgingProbability> Intensifications;

        /// <summary>
        ///精炼概率
        /// </summary>
        [LabelText("精炼概率")]
        public List<ForgingProbability> Refines;

        /// <summary>
        ///特殊属性描述词条
        /// </summary>
        [LabelText("特殊属性描述词条")]
        public SpecialAttributeListSO SpecialAttributeListSo;

        [Header("升级等级相关")]
        /// <summary>
        /// 等级配置
        /// </summary>
        [LabelText("等级配置")]
        [InlineButton("一键生成级别配置")]
        public List<LevelConfigItem> LevelConfigItems;


        [Header("随机可以出现的额外附加词条(绿字)")]
        [LabelText("随机可以出现的额外附加词条")]
        [InlineButton("一键添加所有到列表")]
        public List<AttributeTermsEnum> RandomAllShowAttribute;

        [Header("装备基础附加的词条范围(白字)")]
        [LabelText("法杖允许出现的词条")]
        public List<AttributeTermsEnum> StaffOfDharmaShowAttribute;

        [LabelText("弓箭允许出现的词条")]
        public List<AttributeTermsEnum> BowShowAttribute;

        [LabelText("巨剑允许出现的词条")]
        public List<AttributeTermsEnum> GreatSwordShowAttribute;
        [LabelText("枪支允许出现的词条")]
        public List<AttributeTermsEnum> GunsShowAttribute;
        [Space(10)]
        [LabelText("头盔允许出现的词条")]
        public List<AttributeTermsEnum> HelmetShowAttribute;
        [LabelText("上衣允许出现的词条")]
        public List<AttributeTermsEnum> TopsShowAttribute;
        [LabelText("手套允许出现的词条")]
        public List<AttributeTermsEnum> GloveShowAttribute;
        [LabelText("腰带允许出现的词条")]
        public List<AttributeTermsEnum> BeltShowAttribute;
        [LabelText("项链允许出现的词条")]
        public List<AttributeTermsEnum> NecklaceShowAttribute;
        [LabelText("戒指允许出现的词条")]
        public List<AttributeTermsEnum> RingShowAttribute;
        [LabelText("鞋允许出现的词条")]
        public List<AttributeTermsEnum> ShoesShowAttribute;
        [LabelText("符文允许出现的词条")]
        public List<AttributeTermsEnum> RuneShowAttribute;



#region 编辑器相关快捷功能

#if UNITY_EDITOR
        public void 一键生成级别配置() {
            int maxLevel = 200;
            int cardinality = 2000;
            LevelConfigItems = new List<LevelConfigItem>();
            for (int i = 1; i <= maxLevel; i++) {
                LevelConfigItems.Add(new LevelConfigItem() {
                    level = i,
                    needExp = (i * i * cardinality) / 2
                });
            }

            this.Save();
            LogTools.LogGreen("生成成功");
        }

        public void 一键添加所有到列表() {
            RandomAllShowAttribute = new List<AttributeTermsEnum>();
            foreach (var attributeTermsEnum in Enum.GetValues(typeof(AttributeTermsEnum))) {
                RandomAllShowAttribute.Add((AttributeTermsEnum) attributeTermsEnum);
            }
            this.Save();
            LogTools.LogGreen($"success");
        }
#endif

#endregion


    }

    [Serializable]
    public class ForgingProbability {
        [LabelText("锻造等级")] public int level;
        [LabelText("概率")] public int probability;

    }

}