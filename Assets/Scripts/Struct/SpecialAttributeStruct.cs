using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei;
using Random = UnityEngine.Random;

namespace XiaoBei {

    /// <summary>
    ///     装备附加属性
    /// </summary>
    [Serializable]
    public struct SpecialAttributeStruct {

        [LabelText("特殊词条id")]
        public SpecialAttributeTermsEnum valueEnum;

        [LabelText("占位符属性")]
        public List<SpecialAttributeParameter> specialAttributeParameters;
    }



    [Serializable]
    public struct SpecialAttributeParameter {
        [LabelText("值")]
        public int value;

        [LabelText("是否是百分比")]
        public bool percentage;

    }


}