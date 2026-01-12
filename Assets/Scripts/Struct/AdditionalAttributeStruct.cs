using System;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei;
using Random = UnityEngine.Random;

namespace XiaoBei {

    /// <summary>
    ///     装备附加属性
    /// </summary>
    [Serializable]
    public struct AdditionalAttributeStruct {


        /// <summary>
        ///     附加属性的类型
        /// </summary>
        public AttributeTermsEnum valueEnum;

        /// <summary>
        ///     值
        /// </summary>
        public int value;

        /// <summary>
        ///     是百分比 如果为true 则value为百分比值
        /// </summary>
        public bool isPercentage;


        // public AdditionalAttribute(InventoryItemLevelTypeEnum levelTypeEnum, int affixCount) {
        //     int minValue = affixCount * 10;
        //     int maxValue = affixCount * 20;
        //
        //     int attributesCount = Enum.GetValues(typeof(InventoryItemLevelTypeEnum)).Length;
        //     attributesEnum = (AttributeTermsEnum)Random.Range(0, attributesCount);
        //     value = Random.Range(minValue, maxValue);
        //     isPercentage = false;
        // }
    }

}