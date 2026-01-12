using System.Collections.Generic;
using Enemy;
using Enums;
using QFramework;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace XiaoBei.TalentTree {

    [CreateAssetMenu(fileName = "NewFile", menuName = "游戏配置/天赋树配置/创建基础天赋树节点", order = 0)]
    public class TalentItemConfig : ScriptableObject {

        public string talentId;

        [Header("名称")]
        public string talentName;

        [Header("描述")]
        [TextArea(3,5)]
        public string talentDesc;

        [Header("图标")]
        public Sprite talentIcon;

        [Header("最大可以学习的等级")]
        public int maxLevel = 1;


        [Header("每一级的附加属性 计算公式 = Level * 每一项数值")]
        [LabelText("附加属性")]
        public List<AdditionalAttributeStruct> basicAttributes = new();


        [Header("特殊属性")]
        public List<SpecialAttributeTermsEnum> specialAttributeTermsEnums = new();


    }

}